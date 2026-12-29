import { Link } from 'react-router'
import type { BookingDetail } from '../api/types'
import { formatDay } from '../utils/dates'
import { statusLabel } from './statusLabel'

export default function BookingTable({ bookings, show }: { bookings: BookingDetail[]; show: 'item' | 'borrower' }) {
  return (
    <table>
      <thead>
        <tr>
          <th scope="col">{show === 'item' ? 'Item' : 'Borrower'}</th>
          <th scope="col">Days</th>
          <th scope="col">Status</th>
        </tr>
      </thead>
      <tbody>
        {bookings.map((b) => (
          <tr key={b.id}>
            <td>
              <Link to={`/bookings/${b.id}`}>{show === 'item' ? b.itemName : b.borrowerName}</Link>
            </td>
            <td>{formatDay(b.startDate)} – {formatDay(b.endDate)}</td>
            <td><span className={`badge badge-${b.status}`}>{statusLabel(b.status)}</span></td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
