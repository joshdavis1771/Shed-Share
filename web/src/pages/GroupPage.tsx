import { useState } from 'react'
import { Link, useParams } from 'react-router'
import { useGroup, useItems, useMe, useMembers, useSetTrusted, type ItemFilters } from '../api/hooks'
import AddItemForm from '../components/AddItemForm'
import ErrorMessage from '../components/ErrorMessage'
import { usePageTitle } from '../utils/usePageTitle'
export default function GroupPage() {
  const groupId = Number(useParams().groupId)
  const [filters, setFilters] = useState<ItemFilters>({})
  const group = useGroup(groupId)
  usePageTitle(group.data?.name)
  const allItems = useItems(groupId)
  const items = useItems(groupId, filters)
  const members = useMembers(groupId)
  const me = useMe()
  const setTrusted = useSetTrusted(groupId)

  if (group.isPending) return <p>Loading…</p>
  if (group.isError) return <ErrorMessage error={group.error} />

  const categories = [...new Set((allItems.data ?? []).map((i) => i.category))].sort()
  const names = new Map((members.data ?? []).map((m) => [m.userId, m.displayName]))
  const isAdmin = members.data?.some((m) => m.userId === me.data?.id && m.role === 'Admin') ?? false

  return (
    <>
      <h1>{group.data.name}</h1>
      <p className="muted">
        Invite people with the code <strong className="code">{group.data.inviteCode}</strong>
      </p>

      <section aria-labelledby="items-heading">
        <h2 id="items-heading">Items</h2>
        <form className="filters" onSubmit={(e) => e.preventDefault()}>
          <label>
            Category
            <select value={filters.category ?? ''} onChange={(e) => setFilters({ ...filters, category: e.target.value || undefined })}>
              <option value="">All</option>
              {categories.map((c) => <option key={c}>{c}</option>)}
            </select>
          </label>
          <label>
            Free from
            <input type="date" value={filters.freeFrom ?? ''} onChange={(e) => setFilters({ ...filters, freeFrom: e.target.value || undefined })} />
          </label>
          <label>
            Back by
            <input type="date" value={filters.freeTo ?? ''} onChange={(e) => setFilters({ ...filters, freeTo: e.target.value || undefined })} />
          </label>
        </form>

        <ErrorMessage error={items.error} />
        <ul className="cards" aria-busy={items.isFetching}>
          {items.data?.map((item) => (
            <li key={item.id} className="card">
              <Link to={`/items/${item.id}`}><strong>{item.name}</strong></Link>
              <span className="muted small">
                {item.category} · up to {item.maxDays} {item.maxDays === 1 ? 'day' : 'days'} · {names.get(item.ownerId) ?? 'A member'}
              </span>
            </li>
          ))}
        </ul>
        {items.data?.length === 0 && <p className="muted">Nothing matches those filters.</p>}
      </section>

      <details>
        <summary>Add something you're happy to lend</summary>
        <AddItemForm groupId={groupId} categories={categories} />
      </details>

      <section aria-labelledby="members-heading">
        <h2 id="members-heading">Members</h2>
        <ul>
          {members.data?.map((m) => (
            <li key={m.userId}>
              {m.displayName}
              {m.role === 'Admin' && <span className="muted"> (admin)</span>}
              {isAdmin && m.userId !== me.data?.id && (
                <>
                  {' '}
                  <label className="inline small">
                    <input
                      type="checkbox"
                      checked={m.trustedByDefault}
                      onChange={(e) => setTrusted.mutate({ userId: m.userId, trusted: e.target.checked })}
                    />
                    trusted<span className="visually-hidden"> ({m.displayName})</span>
                  </label>
                </>
              )}
            </li>
          ))}
        </ul>
      </section>
    </>
  )
}
