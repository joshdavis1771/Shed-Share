import { useMyBookings, useMyLending } from '../api/hooks'
import BookingTable from '../components/BookingTable'
import ErrorMessage from '../components/ErrorMessage'
import { usePageTitle } from '../utils/usePageTitle'

export default function MyBookingsPage() {
  usePageTitle('Bookings')
  const borrowing = useMyBookings()
  const lending = useMyLending()
  const waiting = lending.data?.filter((b) => b.status === 'Requested').length ?? 0

  return (
    <>
      <h1>Bookings</h1>

      <section aria-labelledby="lending-heading">
        <h2 id="lending-heading">
          Requests for your things {waiting > 0 && <span className="badge badge-Requested">{waiting} waiting</span>}
        </h2>
        <ErrorMessage error={lending.error} />
        {lending.data?.length === 0 && <p className="muted">Nobody has asked to borrow anything yet.</p>}
        {lending.data && lending.data.length > 0 && <BookingTable bookings={lending.data} show="borrower" />}
      </section>

      <section aria-labelledby="borrowing-heading">
        <h2 id="borrowing-heading">Things you’re borrowing</h2>
        <ErrorMessage error={borrowing.error} />
        {borrowing.data?.length === 0 && <p className="muted">You haven’t booked anything yet.</p>}
        {borrowing.data && borrowing.data.length > 0 && <BookingTable bookings={borrowing.data} show="item" />}
      </section>
    </>
  )
}
