import { useEffect, useRef } from 'react'
import { NavLink, Outlet, useLocation } from 'react-router'
import { useMe } from '../api/hooks'
import { useAuth } from '../auth/AuthContext'
import styles from './Layout.module.css'

export default function Layout() {
  const { signOut } = useAuth()
  const me = useMe()
  const { pathname } = useLocation()
  const mainRef = useRef<HTMLElement>(null)
  const lastPath = useRef(pathname)

  // After a link is followed, move focus to the new page so a screen reader starts reading it.
  // Comparing paths (not "is this the first render") keeps it right under StrictMode's double effects.
  useEffect(() => {
    if (lastPath.current === pathname) return
    lastPath.current = pathname
    mainRef.current?.focus()
  }, [pathname])

  return (
    <>
      <a href="#main" className="skip-link">Skip to content</a>
      <header className={styles.header}>
        <nav className={styles.nav} aria-label="Main">
          <NavLink to="/" className={styles.brand}>Shed Share</NavLink>
          <NavLink to="/" end>Groups</NavLink>
          <NavLink to="/bookings">Bookings</NavLink>
        </nav>
        <div className={styles.user}>
          <span>{me.data?.displayName}</span>
          <button className="secondary" onClick={signOut}>Sign out</button>
        </div>
      </header>
      <main id="main" ref={mainRef} tabIndex={-1}>
        <Outlet />
      </main>
    </>
  )
}
