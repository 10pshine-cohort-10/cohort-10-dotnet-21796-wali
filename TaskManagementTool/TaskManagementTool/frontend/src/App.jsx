import { useState } from 'react'
import { NavLink, Navigate, Route, Routes, useNavigate } from 'react-router-dom'
import Auth from './Auth.jsx'
import { Dashboard, Profile, TaskDetail, TaskList } from './Screens.jsx'
import TaskForm from './TaskForm.jsx'

export default function App() {
  const [user, setUser] = useState(() => JSON.parse(localStorage.getItem('user')))
  const navigate = useNavigate()

  function login({ token, user }) {
    localStorage.setItem('token', token)
    localStorage.setItem('user', JSON.stringify(user))
    setUser(user)
    navigate('/')
  }
  function logout() {
    localStorage.clear()
    setUser(null)
    navigate('/')
  }

  if (!user) return <main><h1>Task Management Tool</h1><Auth onLogin={login} /></main>
  return (
    <main>
      <header>
        <h1>Task Management Tool</h1>
        <nav>
          <NavLink to="/">Dashboard</NavLink>
          <NavLink to="/tasks">Tasks</NavLink>
          <NavLink to="/profile">Profile</NavLink>
        </nav>
      </header>
      <Routes>
        <Route path="/" element={<Dashboard />} />
        <Route path="/tasks" element={<TaskList />} />
        <Route path="/tasks/new" element={<TaskForm user={user} />} />
        <Route path="/tasks/:id" element={<TaskDetail user={user} />} />
        <Route path="/tasks/:id/edit" element={<TaskForm user={user} />} />
        <Route path="/profile" element={<Profile onLogout={logout} />} />
        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
    </main>
  )
}
