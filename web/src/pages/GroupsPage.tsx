import { useState, type FormEvent } from 'react'
import { Link } from 'react-router'
import { useCreateGroup, useGroups, useJoinGroup } from '../api/hooks'
import ErrorMessage from '../components/ErrorMessage'
import { usePageTitle } from '../utils/usePageTitle'

export default function GroupsPage() {
  usePageTitle('Your groups')
  const groups = useGroups()
  const createGroup = useCreateGroup()
  const joinGroup = useJoinGroup()
  const [name, setName] = useState('')
  const [code, setCode] = useState('')

  function onCreate(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    createGroup.mutate(name, { onSuccess: () => setName('') })
  }

  function onJoin(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    joinGroup.mutate(code, { onSuccess: () => setCode('') })
  }

  return (
    <>
      <h1>Your groups</h1>

      {groups.isPending && <p>Loading…</p>}
      <ErrorMessage error={groups.error} />
      {groups.data?.length === 0 && <p className="muted">You're not in a group yet. Make one or join with a code.</p>}

      <ul className="cards">
        {groups.data?.map((group) => (
          <li key={group.id} className="card">
            <Link to={`/groups/${group.id}`}><strong>{group.name}</strong></Link>
            <span className="muted small">Invite code <span className="code">{group.inviteCode}</span></span>
          </li>
        ))}
      </ul>

      <div className="cards">
        <form onSubmit={onCreate} className="card stack">
          <h2>Start a group</h2>
          <label>
            Name
            <input required maxLength={100} value={name} placeholder="Rata Street" onChange={(e) => setName(e.target.value)} />
          </label>
          <ErrorMessage error={createGroup.error} />
          <button disabled={createGroup.isPending}>Create group</button>
        </form>

        <form onSubmit={onJoin} className="card stack">
          <h2>Join a group</h2>
          <label>
            Invite code
            <input required maxLength={8} className="code" value={code} onChange={(e) => setCode(e.target.value)} />
          </label>
          <ErrorMessage error={joinGroup.error} />
          <button disabled={joinGroup.isPending}>Join</button>
        </form>
      </div>
    </>
  )
}
