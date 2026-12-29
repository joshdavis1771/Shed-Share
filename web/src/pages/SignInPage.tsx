import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { ApiError } from '../api/client'
import { useAuth } from '../auth/AuthContext'
import ErrorMessage from '../components/ErrorMessage'
import { usePageTitle } from '../utils/usePageTitle'

export default function SignInPage() {
  usePageTitle('Sign in')
  const { signIn } = useAuth()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<unknown>(null)
  const [busy, setBusy] = useState(false)

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    try {
      await signIn(email, password)
    } catch (err) {
      setError(err instanceof ApiError && err.status === 401 ? new Error('That email and password don’t match.') : err)
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="narrow">
      <h1>Shed Share</h1>
      <p className="muted">Borrow it, use it, bring it back.</p>

      <form onSubmit={onSubmit} className="stack">
        <label>
          Email
          <input type="email" autoComplete="email" required value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>
        <label>
          Password
          <input type="password" autoComplete="current-password" required value={password} onChange={(e) => setPassword(e.target.value)} />
        </label>
        <ErrorMessage error={error} />
        <button disabled={busy}>Sign in</button>
      </form>

      <p>New here? <Link to="/register">Create an account</Link></p>
      <p className="muted small">Demo account: aroha@shedshare.test / ShedShare-demo1</p>
    </main>
  )
}
