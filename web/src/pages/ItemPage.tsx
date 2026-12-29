import { useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router'
import {
  useAvailability, useClaimOffer, useItem, useItemBookings, useJoinWaitlist, useLeaveWaitlist,
  useMe, usePhotos, useRequestBooking, useToggleBlockedDay, useUploadItemPhoto, useWaitlist,
} from '../api/hooks'
import type { BookingDetail, Item, Photo, WaitlistEntry } from '../api/types'
import AvailabilityCalendar from '../components/AvailabilityCalendar'
import BookingTable from '../components/BookingTable'
import { nextSelection, rangeState, type Selection } from '../components/calendarRules'
import ErrorMessage from '../components/ErrorMessage'
import { addDays, formatDay, todayLocal } from '../utils/dates'
import { usePageTitle } from '../utils/usePageTitle'

export default function ItemPage() {
  const itemId = Number(useParams().itemId)
  const today = todayLocal()
  const item = useItem(itemId)
  usePageTitle(item.data?.name)
  const me = useMe()
  const photos = usePhotos(itemId)
  const availability = useAvailability(itemId, today, addDays(today, 59))
  const waitlist = useWaitlist(itemId)
  const isOwner = !!item.data && item.data.ownerId === me.data?.id
  const itemBookings = useItemBookings(itemId, isOwner)
  const toggleBlocked = useToggleBlockedDay(itemId)
  const requestBooking = useRequestBooking(itemId)
  const joinWaitlist = useJoinWaitlist(itemId)
  const navigate = useNavigate()
  const [selection, setSelection] = useState<Selection>({ start: null, end: null })

  if (item.isPending) return <p>Loading…</p>
  if (item.isError) return <ErrorMessage error={item.error} />

  const days = availability.data?.days ?? []
  const dates = selection.start && selection.end ? { startDate: selection.start, endDate: selection.end } : null
  const state = dates ? rangeState(days, dates.startDate, dates.endDate) : null
  const myEntry = waitlist.data?.find((e) => e.userId === me.data?.id)

  function onDayClick(day: string, dayState: string) {
    if (isOwner) {
      if (dayState !== 'Booked') toggleBlocked.mutate({ day, blocked: dayState === 'Blocked' })
      return
    }
    requestBooking.reset()
    joinWaitlist.reset()
    setSelection(nextSelection(selection, day, item.data!.maxDays))
  }

  return (
    <>
      <p><Link to={`/groups/${item.data.groupId}`}>← Back to the group</Link></p>
      <h1>{item.data.name}</h1>
      <p className="muted">
        {item.data.category} · up to {item.data.maxDays} {item.data.maxDays === 1 ? 'day' : 'days'} at a time
      </p>
      {item.data.notes && <p style={{ whiteSpace: 'pre-line' }}>{item.data.notes}</p>}

      <PhotoGallery item={item.data} photos={photos.data ?? []} />
      {isOwner && <PhotoUploader itemId={itemId} />}

      <section aria-labelledby="dates-heading">
        <h2 id="dates-heading">{isOwner ? 'Your calendar' : 'Pick your days'}</h2>
        <p className="muted">
          {isOwner
            ? 'Click a free day to block it out, or a blocked day to free it again.'
            : 'Click the day you’ll pick it up, then the day you’ll bring it back.'}
        </p>
        <ErrorMessage error={availability.error ?? toggleBlocked.error} />
        <AvailabilityCalendar days={days} today={today} selection={selection} onDayClick={onDayClick} />

        {!isOwner && dates && (
          <div aria-live="polite">
            <p>
              <strong>{formatDay(dates.startDate)}</strong> to <strong>{formatDay(dates.endDate)}</strong>
            </p>

            {state === 'Free' && (
              <button
                disabled={requestBooking.isPending}
                onClick={() => requestBooking.mutate(dates, { onSuccess: (b) => navigate(`/bookings/${b.id}`) })}
              >
                Request these days
              </button>
            )}

            {state === 'Booked' && !myEntry && (
              <>
                <p>Some of those days are taken. Join the waiting list and you’ll be offered them if they free up.</p>
                <button className="secondary" disabled={joinWaitlist.isPending} onClick={() => joinWaitlist.mutate(dates)}>
                  Join the waiting list
                </button>
              </>
            )}

            {state === 'Blocked' && <p>The owner needs it on one of those days.</p>}

            <ErrorMessage error={requestBooking.error ?? joinWaitlist.error} />
          </div>
        )}
      </section>

      {myEntry && <WaitlistStatus itemId={itemId} entry={myEntry} queue={waitlist.data ?? []} />}
      {isOwner && <ItemBookings bookings={itemBookings.data ?? []} />}
    </>
  )
}

function PhotoGallery({ item, photos }: { item: Item; photos: Photo[] }) {
  if (photos.length === 0) return null
  return (
    <div className="photos">
      {photos.map((photo, i) => (
        <img key={photo.id} src={photo.url} alt={`${item.name}, photo ${i + 1} of ${photos.length}`} />
      ))}
    </div>
  )
}

function PhotoUploader({ itemId }: { itemId: number }) {
  const upload = useUploadItemPhoto(itemId)
  return (
    <div className="stack" style={{ marginTop: '1rem' }}>
      <label>
        Add a photo
        <input
          type="file"
          accept="image/jpeg,image/png,image/webp,image/heic"
          disabled={upload.isPending}
          onChange={(e) => {
            const file = e.target.files?.[0]
            if (file) upload.mutate(file)
            e.target.value = ''
          }}
        />
      </label>
      {upload.isPending && <p className="muted">Uploading…</p>}
      <ErrorMessage error={upload.error} />
    </div>
  )
}

function WaitlistStatus({ itemId, entry, queue }: { itemId: number; entry: WaitlistEntry; queue: WaitlistEntry[] }) {
  const claim = useClaimOffer(itemId)
  const leave = useLeaveWaitlist(itemId)
  const navigate = useNavigate()
  const place = queue.filter((e) => e.position < entry.position).length + 1

  return (
    <section aria-labelledby="waitlist-heading" className="card" style={{ marginTop: '1.5rem' }}>
      <h2 id="waitlist-heading">You’re on the waiting list</h2>
      <p>
        For {formatDay(entry.startDate)} to {formatDay(entry.endDate)}. You’re number {place} in the queue.
      </p>

      {entry.hasLiveOffer && entry.offerExpiresAt && (
        <p role="status">
          <strong>Those days are free now.</strong> They’re held for you until{' '}
          {new Date(entry.offerExpiresAt).toLocaleString('en-NZ', { weekday: 'short', hour: 'numeric', minute: '2-digit' })}.
        </p>
      )}

      <div className="actions">
        {entry.hasLiveOffer && (
          <button disabled={claim.isPending} onClick={() => claim.mutate(undefined, { onSuccess: (b) => navigate(`/bookings/${b.id}`) })}>
            Claim it
          </button>
        )}
        <button className="secondary" disabled={leave.isPending} onClick={() => leave.mutate()}>
          Leave the waiting list
        </button>
      </div>
      <ErrorMessage error={claim.error ?? leave.error} />
    </section>
  )
}

function ItemBookings({ bookings }: { bookings: BookingDetail[] }) {
  return (
    <section aria-labelledby="item-bookings-heading">
      <h2 id="item-bookings-heading">Bookings for this item</h2>
      {bookings.length === 0 ? (
        <p className="muted">No bookings yet.</p>
      ) : (
        <BookingTable bookings={bookings} show="borrower" />
      )}
    </section>
  )
}
