export async function api(path, method = 'GET', body) {
  const token = localStorage.getItem('token')
  const res = await fetch(`/api/${path}`, {
    method,
    headers: { 'Content-Type': 'application/json', ...(token && { Authorization: `Bearer ${token}` }) },
    body: body && JSON.stringify(body),
  })
  if (res.status === 401 && token) {
    localStorage.clear()
    window.location.assign('/')
  }
  if (!res.ok) {
    const problem = await res.json().catch(() => ({}))
    throw new Error(Object.values(problem.errors ?? {}).flat()[0] ?? problem.title ?? 'Request failed. Is the API running?')
  }
  return res.status === 204 ? null : res.json()
}

export const STATUSES = { Todo: 'Pending', InProgress: 'In progress', Done: 'Completed' }
export const PRIORITIES = ['Low', 'Medium', 'High']
