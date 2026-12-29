import { useState, type FormEvent } from 'react'
import { Link, useParams } from 'react-router'
import { useBooking, useBookingAction, useConfirmHandover, useExtendBooking, useHandovers, useMe } from '../api/hooks'
import type { BookingDetail, Handover, HandoverKind } from '../api/types'
import ErrorMessage from '../components/ErrorMessage'
import LendingRecordCard from '../components/LendingRecordCard'
import { statusLabel } from '../components/statusLabel'
import { addDays, formatDay } from '../utils/dates'
import { usePageTitle } from '../utils/usePageTitle'

export default function BookingPage() {
  const bookingId = Number(useParams().bookingId)
  const booking = useBooking(bookingId)
  usePageTitle(booking.data ? `Booking: ${booking.data.itemName}` : undefined)
  const handovers = useHandovers(bookingId)
  const me = useMe()
  const action = useBookingAction(bookingId, booking.data?.itemId)

  if (booking.isPending) return <p>Loading…</p>
  if (booking.isError) return <ErrorMessage error={booking.error} />

  const b = booking.data
  const isOwner = b.ownerId === me.data?.id
  const isBorrower = b.borrowerId === me.data?.id
  const canCancel = (b.status === 'Requested' || b.status === 'Approved') && (isOwner || isBorrower)
  const handoverKind: HandoverKind | null =
    b.status === 'Approved' ? 'PickUp' : b.status === 'PickedUp' || b.status === 'Overdue' ? 'Return' : null

  return (
    <>
      <p><Link to={`/items/${b.itemId}`}>← {b.itemName}</Link></p>
      <h1>{b.itemName}</h1>
      <p>
        <span className={`badge badge-${b.status}`}>{statusLabel(b.status)}</span>{' '}
        {isBorrower ? 'You' : b.borrowerName}, {formatDay(b.startDate)} to {formatDay(b.endDate)}
      </p>

      {isOwner && b.status === 'Requested' && (
        <section aria-labelledby="decide-heading">
          <h2 id="decide-heading">{b.borrowerName}’s lending record</h2>
          <LendingRecordCard memberId={b.borrowerId} name={b.borrowerName} />
          <div className="actions">
            <button disabled={action.isPending} onClick={() => action.mutate('approve')}>Approve</button>
            <button className="secondary" disabled={action.isPending} onClick={() => action.mutate('decline')}>Decline</button>
          </div>
        </section>
      )}

      {handoverKind && (isOwner || isBorrower) && (
        <HandoverForm booking={b} kind={handoverKind} isOwner={isOwner} existing={handovers.data?.find((h) => h.kind === handoverKind)} />
      )}

      {isBorrower && (b.status === 'Approved' || b.status === 'PickedUp') && <ExtendForm booking={b} />}

      {canCancel && (
        <div className="actions">
          <button className="danger" disabled={action.isPending} onClick={() => action.mutate('cancel')}>Cancel this booking</button>
        </div>
      )}
      <ErrorMessage error={action.error} />

      <HandoverHistory handovers={handovers.data ?? []} />
    </>
  )
}

function HandoverForm({ booking, kind, isOwner, existing }: {
  booking: BookingDetail
  kind: HandoverKind
  isOwner: boolean
  existing?: Handover
}) {
  const confirm = useConfirmHandover(booking.id, booking.itemId)
  const [note, setNote] = useState('')
  const [photo, setPhoto] = useState<File | null>(null)
  const iConfirmed = existing && (isOwner ? existing.ownerConfirmed : existing.borrowerConfirmed)
  const label = kind === 'PickUp' ? 'pick-up' : 'return'

  function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    confirm.mutate({ kind, note, photo }, { onSuccess: () => { setNote(''); setPhoto(null) } })
  }

  if (iConfirmed) {
    return <p role="status">You’ve confirmed the {label}. Waiting for {isOwner ? booking.borrowerName : 'the owner'} to confirm too.</p>
  }

  return (
    <form onSubmit={onSubmit} className="card stack" style={{ marginTop: '1.5rem' }}>
      <h2>Confirm the {label}</h2>
      <p className="muted small">You both confirm. Add a note or photo of its condition if it helps.</p>
      <label>
        Note (optional)
        <textarea maxLength={1000} value={note} onChange={(e) => setNote(e.target.value)} />
      </label>
      <label>
        Photo (optional)
        <input type="file" accept="image/jpeg,image/png,image/webp,image/heic" onChange={(e) => setPhoto(e.target.files?.[0] ?? null)} />
      </label>
      <ErrorMessage error={confirm.error} />
      <button disabled={confirm.isPending}>Confirm {label}</button>
    </form>
  )
}

function ExtendForm({ booking }: { booking: BookingDetail }) {
  const extend = useExtendBooking(booking.id, booking.itemId)
  const [newEnd, setNewEnd] = useState(addDays(booking.endDate, 1))

  function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    extend.mutate(newEnd)
  }

  return (
    <details>
      <summary>Need it for longer?</summary>
      <form onSubmit={onSubmit} className="stack">
        <label>
          New return day
          <input type="date" min={addDays(booking.endDate, 1)} required value={newEnd} onChange={(e) => setNewEnd(e.target.value)} />
        </label>
        <ErrorMessage error={extend.error} />
        <button disabled={extend.isPending}>Ask for more days</button>
      </form>
    </details>
  )
}

function HandoverHistory({ handovers }: { handovers: Handover[] }) {
  if (handovers.length === 0) return null

  return (
    <section aria-labelledby="history-heading">
      <h2 id="history-heading">Hand-overs</h2>
      <ul className="cards">
        {handovers.map((h) => (
          <li key={h.id} className="card">
            <strong>{h.kind === 'PickUp' ? 'Pick-up' : 'Return'}</strong>
            <span className="small">
              Owner {h.ownerConfirmed ? 'confirmed' : 'not yet'} · Borrower {h.borrowerConfirmed ? 'confirmed' : 'not yet'}
            </span>
            {h.note && <p style={{ whiteSpace: 'pre-line', margin: 0 }}>{h.note}</p>}
            {h.photoUrl && <img src={h.photoUrl} alt={`Condition at ${h.kind === 'PickUp' ? 'pick-up' : 'return'}`} style={{ maxWidth: '100%', borderRadius: 6 }} />}
          </li>
        ))}
      </ul>
    </section>
  )
}
