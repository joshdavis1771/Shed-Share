import type { ProblemDetails } from './types'

// Empty locally (Vite proxies /api). In Azure it's the App Service URL, set at build time.
const BASE_URL: string = import.meta.env.VITE_API_BASE_URL ?? ''
const TOKENS_KEY = 'shedshare.tokens'

export interface Tokens {
  accessToken: string
  refreshToken: string
}

export class ApiError extends Error {
  readonly status: number
  readonly problem: ProblemDetails | null

  constructor(status: number, problem: ProblemDetails | null) {
    super(problem?.title ?? `Request failed (${status})`)
    this.status = status
    this.problem = problem
  }

  // Validation errors as a flat list of sentences, otherwise the title
  get messages(): string[] {
    const errors = this.problem?.errors
    return errors ? Object.values(errors).flat() : [this.message]
  }
}

// Tokens live in localStorage so a refresh keeps you signed in. Fine for a learning
// project; a production app would weigh that against cookie-based auth.
type Listener = () => void
const listeners = new Set<Listener>()

export const tokenStore = {
  get(): Tokens | null {
    const raw = localStorage.getItem(TOKENS_KEY)
    return raw ? (JSON.parse(raw) as Tokens) : null
  },
  set(tokens: Tokens | null) {
    if (tokens) localStorage.setItem(TOKENS_KEY, JSON.stringify(tokens))
    else localStorage.removeItem(TOKENS_KEY)
    listeners.forEach((listener) => listener())
  },
  subscribe(listener: Listener) {
    listeners.add(listener)
    return () => {
      listeners.delete(listener)
    }
  },
}

interface Options {
  method?: string
  body?: unknown
  auth?: boolean
}

export async function api<T>(path: string, { method = 'GET', body, auth = true }: Options = {}): Promise<T> {
  let response = await send(path, method, body, auth)

  // Access tokens last an hour: swap the refresh token for new ones and try once more
  if (response.status === 401 && auth && (await refreshTokens())) {
    response = await send(path, method, body, auth)
  }

  if (!response.ok) {
    if (response.status === 401 && auth) tokenStore.set(null) // signed out
    throw new ApiError(response.status, await readProblem(response))
  }

  const text = await response.text()
  return (text ? JSON.parse(text) : undefined) as T
}

// The browser sends the file straight to Blob Storage using the short-lived link
export async function uploadToBlob(uploadUrl: string, file: File): Promise<void> {
  const response = await fetch(uploadUrl, {
    method: 'PUT',
    headers: {
      'x-ms-blob-type': 'BlockBlob',
      'Content-Type': file.type || 'application/octet-stream',
    },
    body: file,
  })
  if (!response.ok) throw new Error(`The photo didn't upload (${response.status}).`)
}
function send(path: string, method: string, body: unknown, auth: boolean) {
  const headers: Record<string, string> = {}
  if (body !== undefined) headers['Content-Type'] = 'application/json'

  const token = tokenStore.get()?.accessToken
  if (auth && token) headers.Authorization = `Bearer ${token}`

  return fetch(`${BASE_URL}${path}`, {
    method,
    headers,
    body: body === undefined ? undefined : JSON.stringify(body),
  })
}

let refreshing: Promise<boolean> | null = null

// Several requests can fail at once; they all wait on the same refresh
function refreshTokens(): Promise<boolean> {
  const refreshToken = tokenStore.get()?.refreshToken
  if (!refreshToken) return Promise.resolve(false)

  refreshing ??= (async () => {
    try {
      const response = await fetch(`${BASE_URL}/api/auth/refresh`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ refreshToken }),
      })
      if (!response.ok) return false
      tokenStore.set((await response.json()) as Tokens)
      return true
    } finally {
      refreshing = null
    }
  })()

  return refreshing
}

async function readProblem(response: Response): Promise<ProblemDetails | null> {
  try {
    return (await response.json()) as ProblemDetails
  } catch {
    return null
  }
}
