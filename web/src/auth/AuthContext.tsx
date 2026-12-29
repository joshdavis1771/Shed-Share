import { createContext, use, useSyncExternalStore, type ReactNode } from 'react'
import { useQueryClient } from '@tanstack/react-query'
import { api, tokenStore, type Tokens } from '../api/client'

interface AuthValue {
  isSignedIn: boolean
  signIn: (email: string, password: string) => Promise<void>
  register: (email: string, password: string, displayName: string) => Promise<void>
  signOut: () => void
}

const AuthContext = createContext<AuthValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient()
  const isSignedIn = useSyncExternalStore(tokenStore.subscribe, () => tokenStore.get() !== null)

  async function signIn(email: string, password: string) {
    const tokens = await api<Tokens>('/api/auth/login', { method: 'POST', body: { email, password }, auth: false })
    tokenStore.set(tokens)
  }

  async function register(email: string, password: string, displayName: string) {
    await api('/api/auth/register', { method: 'POST', body: { email, password }, auth: false })
    await signIn(email, password)
    await api('/api/me', { method: 'PUT', body: { displayName } })
    // Signing in already loaded /api/me, before the name was saved
    await queryClient.invalidateQueries({ queryKey: ['me'] })
  }

  function signOut() {
    tokenStore.set(null)
    queryClient.clear() // forget the last person's data
  }

  return <AuthContext value={{ isSignedIn, signIn, register, signOut }}>{children}</AuthContext>
}

export function useAuth(): AuthValue {
  const value = use(AuthContext)
  if (!value) throw new Error('useAuth must be used inside AuthProvider')
  return value
}
