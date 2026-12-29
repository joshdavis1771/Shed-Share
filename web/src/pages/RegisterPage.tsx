import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { useAuth } from '../auth/AuthContext'
import ErrorMessage from '../components/ErrorMessage'
import { usePageTitle } from '../utils/usePageTitle'

export default function RegisterPage() {
  usePageTitle('Join')
  const { register } = useAuth()
  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<unknown>(null)
  const [busy, setBusy] = useState(false)

  async function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setBusy(true)
    setError(null)
    try {
      await register(email, password, displayName)
    } catch (err) {
      setError(err)
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="narrow">
      <h1>Join Shed Share</h1>
      <form onSubmit={onSubmit} className="stack">
        <label>
          Your name
          <input required maxLength={100} autoComplete="name" value={displayName} onChange={(e) => setDisplayName(e.target.value)} />
        </label>
        <label>
          Email
          <input type="email" required autoComplete="email" value={email} onChange={(e) => setEmail(e.target.value)} />
        </label>
        <label>
          Password
          <input type="password" required minLength={8} autoComplete="new-password" value={password} onChange={(e) => setPassword(e.target.value)} />
          <span className="muted small">At least 8 characters, with upper and lower case, a number and a symbol.</span>
        </label>
        <ErrorMessage error={error} />
        <button disabled={busy}>Create account</button>
      </form>
      <p>Already have one? <Link to="/">Sign in</Link></p>
    </main>
  )
}
