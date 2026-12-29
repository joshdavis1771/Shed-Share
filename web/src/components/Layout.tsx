import { NavLink, Outlet } from 'react-router'
import { useMe } from '../api/hooks'
import { useAuth } from '../auth/AuthContext'
import styles from './Layout.module.css'

export default function Layout() {
  const { signOut } = useAuth()
  const me = useMe()

  return (
    <>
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
      <main>
        <Outlet />
      </main>
    </>
  )
}
