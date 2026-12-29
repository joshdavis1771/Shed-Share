import { Navigate, Route, Routes } from 'react-router'
import { useAuth } from './auth/AuthContext'
import Layout from './components/Layout'
import BookingPage from './pages/BookingPage'
import GroupPage from './pages/GroupPage'
import GroupsPage from './pages/GroupsPage'
import ItemPage from './pages/ItemPage'
import MyBookingsPage from './pages/MyBookingsPage'
import RegisterPage from './pages/RegisterPage'
import SignInPage from './pages/SignInPage'

export default function App() {
  const { isSignedIn } = useAuth()

  if (!isSignedIn) {
    return (
      <Routes>
        <Route path="/register" element={<RegisterPage />} />
        <Route path="*" element={<SignInPage />} />
      </Routes>
    )
  }

  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<GroupsPage />} />
        <Route path="groups/:groupId" element={<GroupPage />} />
        <Route path="items/:itemId" element={<ItemPage />} />
        <Route path="bookings" element={<MyBookingsPage />} />
        <Route path="bookings/:bookingId" element={<BookingPage />} />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Route>
    </Routes>
  )
}
