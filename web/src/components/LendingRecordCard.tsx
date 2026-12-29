import { useRecord } from '../api/hooks'
import ErrorMessage from './ErrorMessage'

export default function LendingRecordCard({ memberId, name }: { memberId: string; name: string }) {
  const record = useRecord(memberId)

  if (record.isPending) return <p className="muted">Loading {name}’s record…</p>
  if (record.isError) return <ErrorMessage error={record.error} />

  const r = record.data
  return (
    <dl className="card record">
      <div><dt>Borrowed</dt><dd>{r.borrowed}</dd></div>
      <div><dt>On time</dt><dd>{r.returnedOnTime}</dd></div>
      <div><dt>Late</dt><dd>{r.returnedLate}</dd></div>
      <div>
        <dt>Overdue now</dt>
        <dd className={r.currentlyOverdue > 0 ? 'overdue' : undefined}>{r.currentlyOverdue}</dd>
      </div>
    </dl>
  )
}
