import { useState } from 'react'
import { api } from './api.js'

export default function Auth({ onLogin }) {
  const [signup, setSignup] = useState(false)
  const [error, setError] = useState('')

  async function submit(e) {
    e.preventDefault()
    const data = Object.fromEntries(new FormData(e.target))
    try {
      onLogin(await api(`auth/${signup ? 'register' : 'login'}`, 'POST', data))
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <form onSubmit={submit}>
      <h2>{signup ? 'Sign up' : 'Log in'}</h2>
      {error && <p role="alert">{error}</p>}
      {signup && <label>Name<input name="name" required maxLength={80} /></label>}
      <label>Email<input name="email" type="email" required /></label>
      <label>Password<input name="password" type="password" required minLength={signup ? 8 : undefined} /></label>
      <button>{signup ? 'Sign up' : 'Log in'}</button>
      <button type="button" onClick={() => { setSignup(!signup); setError('') }}>
        {signup ? 'I already have an account' : 'Create an account'}
      </button>
    </form>
  )
}
