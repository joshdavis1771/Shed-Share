import { useState, type FormEvent } from 'react'
import { useAddItem } from '../api/hooks'
import type { NewItem } from '../api/types'
import ErrorMessage from './ErrorMessage'

const empty: NewItem = { name: '', category: '', notes: '', maxDays: 3, autoApprove: false }

export default function AddItemForm({ groupId, categories }: { groupId: number; categories: string[] }) {
  const addItem = useAddItem(groupId)
  const [form, setForm] = useState<NewItem>(empty)

  function onSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    addItem.mutate({ ...form, notes: form.notes || null }, { onSuccess: () => setForm(empty) })
  }

  return (
    <form onSubmit={onSubmit} className="stack">
      <label>
        What is it?
        <input required maxLength={100} value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} />
      </label>
      <label>
        Category
        <input required maxLength={50} list="known-categories" value={form.category} onChange={(e) => setForm({ ...form, category: e.target.value })} />
        <datalist id="known-categories">
          {categories.map((c) => <option key={c} value={c} />)}
        </datalist>
      </label>
      <label>
        How to use it, or any rules
        <textarea maxLength={2000} value={form.notes ?? ''} onChange={(e) => setForm({ ...form, notes: e.target.value })} />
      </label>
      <label>
        Longest loan (days)
        <input type="number" min={1} max={30} required value={form.maxDays} onChange={(e) => setForm({ ...form, maxDays: Number(e.target.value) })} />
      </label>
      <label className="inline">
        <input type="checkbox" checked={form.autoApprove} onChange={(e) => setForm({ ...form, autoApprove: e.target.checked })} />
        Approve trusted members automatically
      </label>
      <ErrorMessage error={addItem.error} />
      <button disabled={addItem.isPending}>Add item</button>
    </form>
  )
}
