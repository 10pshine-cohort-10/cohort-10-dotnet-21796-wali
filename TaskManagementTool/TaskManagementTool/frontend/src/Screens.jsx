import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api, PRIORITIES, STATUSES } from './api.js'

function useApi(path) {
  const [state, setState] = useState({})
  useEffect(() => {
    let current = true
    api(path)
      .then((data) => current && setState({ data }))
      .catch((e) => current && setState({ error: e.message }))
    return () => { current = false }
  }, [path])
  return state
}

const Message = ({ error }) => <p role={error ? 'alert' : 'status'}>{error ?? 'Loading…'}</p>

export function Dashboard() {
  const { data, error } = useApi('tasks/stats')
  if (!data) return <Message error={error} />
  return (
    <section className="stats">
      <div><strong>{data.completed}</strong>Completed</div>
      <div><strong>{data.inProgress}</strong>In progress</div>
      <div><strong>{data.pending}</strong>Pending</div>
    </section>
  )
}

export function TaskList() {
  const [filters, setFilters] = useState({ search: '', status: '', priority: '', category: '' })
  const { data, error } = useApi(`tasks?${new URLSearchParams(filters)}`)
  const set = (key) => (e) => setFilters({ ...filters, [key]: e.target.value })
  return (
    <section>
      <p><Link to="/tasks/new">New task</Link></p>
      <div className="filters">
        <input aria-label="Search" placeholder="Search by title" value={filters.search} onChange={set('search')} />
        <input aria-label="Category" placeholder="Category" value={filters.category} onChange={set('category')} />
        <select aria-label="Status" value={filters.status} onChange={set('status')}>
          <option value="">All statuses</option>
          {Object.entries(STATUSES).map(([v, l]) => <option key={v} value={v}>{l}</option>)}
        </select>
        <select aria-label="Priority" value={filters.priority} onChange={set('priority')}>
          <option value="">All priorities</option>
          {PRIORITIES.map((p) => <option key={p}>{p}</option>)}
        </select>
      </div>
      {!data && <Message error={error} />}
      {data?.length === 0 && <p>No tasks found.</p>}
      <ul>
        {data?.map((t) => (
          <li key={t.id} className={t.priority}>
            <Link to={`/tasks/${t.id}`}>{t.title}</Link>
            <small>{STATUSES[t.status]}, {t.category}{t.dueDate && `, due ${t.dueDate}`}</small>
          </li>
        ))}
      </ul>
    </section>
  )
}

export function TaskDetail({ user }) {
  const { id } = useParams()
  const { data: t, error } = useApi(`tasks/${id}`)
  const [failure, setFailure] = useState('')
  const navigate = useNavigate()
  if (!t) return <Message error={error} />

  async function remove() {
    if (!window.confirm('Delete this task?')) return
    try {
      await api(`tasks/${id}`, 'DELETE')
      navigate('/tasks')
    } catch (e) {
      setFailure(e.message)
    }
  }

  return (
    <article>
      <h2>{t.title}</h2>
      <p>{t.description}</p>
      <p>Status: {STATUSES[t.status]}<br />Priority: {t.priority}<br />Category: {t.category}<br />Due: {t.dueDate ?? 'Not set'}</p>
      {failure && <p role="alert">{failure}</p>}
      <Link to={`/tasks/${id}/edit`}>Edit</Link>{' '}
      {(user.role === 'Admin' || user.id === t.createdById) && <button onClick={remove}>Delete</button>}
    </article>
  )
}

export function Profile({ onLogout }) {
  const { data, error } = useApi('users/me')
  return (
    <section>
      {data ? <p>Name: {data.name}<br />Email: {data.email}<br />Role: {data.role}</p> : <Message error={error} />}
      <button onClick={onLogout}>Log out</button>
    </section>
  )
}
