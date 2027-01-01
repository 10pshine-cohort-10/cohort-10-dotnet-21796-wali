import { useEffect, useState } from 'react'
import { useNavigate, useParams } from 'react-router-dom'
import { api, PRIORITIES, STATUSES } from './api.js'

const EMPTY = { title: '', description: '', category: 'General', status: 'Todo', priority: 'Medium', dueDate: '', assignedToId: '' }

export default function TaskForm({ user }) {
  const { id } = useParams()
  const navigate = useNavigate()
  const [form, setForm] = useState(id ? null : EMPTY)
  const [users, setUsers] = useState([])
  const [error, setError] = useState('')

  useEffect(() => {
    if (id) api(`tasks/${id}`).then(setForm).catch((e) => setError(e.message))
    else setForm(EMPTY)
    if (user.role === 'Admin') api('users').then(setUsers).catch((e) => setError(e.message))
  }, [id, user.role])

  if (!form) return <p role="status">{error || 'Loading…'}</p>
  const field = (key) => ({ value: form[key] ?? '', onChange: (e) => setForm({ ...form, [key]: e.target.value }) })

  async function submit(e) {
    e.preventDefault()
    const body = { ...form, dueDate: form.dueDate || null, assignedToId: Number(form.assignedToId) || null }
    try {
      await api(id ? `tasks/${id}` : 'tasks', id ? 'PUT' : 'POST', body)
      navigate('/tasks')
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <form onSubmit={submit}>
      {error && <p role="alert">{error}</p>}
      <label>Title<input required maxLength={100} {...field('title')} /></label>
      <label>Description<textarea maxLength={1000} {...field('description')} /></label>
      <label>Category<input required maxLength={50} {...field('category')} /></label>
      <label>Status<select {...field('status')}>{Object.entries(STATUSES).map(([v, l]) => <option key={v} value={v}>{l}</option>)}</select></label>
      <label>Priority<select {...field('priority')}>{PRIORITIES.map((p) => <option key={p}>{p}</option>)}</select></label>
      <label>Due date<input type="date" {...field('dueDate')} /></label>
      {user.role === 'Admin' && (
        <label>Assign to<select {...field('assignedToId')}>
          <option value="">{id ? 'Keep current' : 'Me'}</option>
          {users.map((u) => <option key={u.id} value={u.id}>{u.name} ({u.email})</option>)}
        </select></label>
      )}
      <button>Save task</button>
    </form>
  )
}
