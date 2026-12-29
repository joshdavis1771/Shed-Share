import { useRecord } from '../api/hooks'
import ErrorMessage from './ErrorMessage'

export default function LendingRecordCard({ memberId, name }: { memberId: string; name: string }) {
  const record = useRecord(memberId)

  if (record.isPending) return <p className="muted">Loading {name}’s record…</p>
  if (record.isError) return <ErrorMessage error={record.error} />

  const r = record.data
  return (
    <dl className="card" style={{ display: 'grid', gridTemplateColumns: 'repeat(4, auto)', gap: '0.25rem 1.5rem', margin: 0 }}>
      <dt>Borrowed</dt>
      <dt>On time</dt>
      <dt>Late</dt>
      <dt>Overdue now</dt>
      <dd style={{ margin: 0 }}>{r.borrowed}</dd>
      <dd style={{ margin: 0 }}>{r.returnedOnTime}</dd>
      <dd style={{ margin: 0 }}>{r.returnedLate}</dd>
      <dd style={{ margin: 0, color: r.currentlyOverdue ? 'var(--red)' : undefined }}>{r.currentlyOverdue}</dd>
    </dl>
  )
}
