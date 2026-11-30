import { useState, type FormEvent } from 'react'
import { Link, Navigate, useLocation, useNavigate, useSearchParams } from 'react-router-dom'
import { ApiError, api } from '../api/client'
import { BrandMark } from '../components/Layout'
import { Seo } from '../components/Seo'
import { useAuth } from '../context/AuthContext'
import { AdminHeader, useToast } from './AdminLayout'
import './admin.css'

export function LoginPage() {
  const { user, login } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [error, setError] = useState<string>()
  const [busy, setBusy] = useState(false)
  const [forgot, setForgot] = useState(false)
  const [sent, setSent] = useState(false)

  if (user) return <Navigate to="/admin" replace />

  async function submit(e: FormEvent) {
    e.preventDefault()
    setBusy(true)
    setError(undefined)
    try {
      if (forgot) {
        await api.post('/api/auth/forgot-password', { email })
        setSent(true)
      } else {
        await login(email, password)
        navigate((location.state as { from?: string } | null)?.from ?? '/admin', { replace: true })
      }
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Sign-in failed.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="login-wrap">
      <Seo title="Admin sign in" noIndex />
      <main className="login-card" id="main">
        <div className="brand" style={{ marginBottom: '1.5rem' }}>
          <BrandMark />
          <span>
            <span className="brand__name">Navneet Singh</span>
            <span className="brand__tag">Admin</span>
          </span>
        </div>
        <h1 style={{ fontSize: '1.6rem' }}>{forgot ? 'Reset password' : 'Sign in'}</h1>
        {sent ? (
          <p className="form-alert form-alert--success" role="status">
            If an account exists for that email, a reset link has been sent. (Email delivery must be configured on the server.)
          </p>
        ) : (
          <form className="form" onSubmit={submit}>
            {error && <div className="form-alert form-alert--error" role="alert">{error}</div>}
            <div className="field">
              <label htmlFor="email">Email</label>
              <input id="email" type="email" autoComplete="username" required value={email} onChange={(e) => setEmail(e.target.value)} />
            </div>
            {!forgot && (
              <div className="field">
                <label htmlFor="password">Password</label>
                <input id="password" type="password" autoComplete="current-password" required value={password} onChange={(e) => setPassword(e.target.value)} />
              </div>
            )}
            <button className="btn btn-primary" disabled={busy}>{busy ? 'Please wait…' : forgot ? 'Send reset link' : 'Sign in'}</button>
          </form>
        )}
        <p className="small" style={{ marginTop: '1rem' }}>
          <button className="btn-link" onClick={() => { setForgot((f) => !f); setSent(false); setError(undefined) }}>
            {forgot ? 'Back to sign in' : 'Forgot your password?'}
          </button>
          {' · '}
          <Link to="/">Back to website</Link>
        </p>
      </main>
    </div>
  )
}

export function ResetPasswordPage() {
  const [params] = useSearchParams()
  const [password, setPassword] = useState('')
  const [msg, setMsg] = useState<{ ok: boolean; text: string }>()
  async function submit(e: FormEvent) {
    e.preventDefault()
    try {
      await api.post('/api/auth/reset-password', { email: params.get('email'), token: params.get('token'), newPassword: password })
      setMsg({ ok: true, text: 'Your password has been reset. You can now sign in.' })
    } catch (err) {
      const e2 = err as ApiError
      setMsg({ ok: false, text: e2.field?.('password') ?? e2.message })
    }
  }
  return (
    <div className="login-wrap">
      <Seo title="Reset password" noIndex />
      <main className="login-card" id="main">
        <h1 style={{ fontSize: '1.6rem' }}>Choose a new password</h1>
        {msg && <div className={`form-alert form-alert--${msg.ok ? 'success' : 'error'}`} role="alert">{msg.text}</div>}
        {!msg?.ok && (
          <form className="form" onSubmit={submit}>
            <div className="field">
              <label htmlFor="np">New password</label>
              <input id="np" type="password" autoComplete="new-password" minLength={10} required value={password} onChange={(e) => setPassword(e.target.value)} />
              <span className="hint">At least 10 characters with upper case, a number and a symbol.</span>
            </div>
            <button className="btn btn-primary">Reset password</button>
          </form>
        )}
        <p className="small" style={{ marginTop: '1rem' }}><Link to="/admin/login">Go to sign in</Link></p>
      </main>
    </div>
  )
}

export function AccountPage() {
  const toast = useToast()
  const { logout } = useAuth()
  const [current, setCurrent] = useState('')
  const [next, setNext] = useState('')
  const [error, setError] = useState<string>()
  async function submit(e: FormEvent) {
    e.preventDefault()
    setError(undefined)
    try {
      await api.post('/api/auth/change-password', { currentPassword: current, newPassword: next })
      toast('Password changed. Please sign in again.')
      await logout()
    } catch (err) {
      const e2 = err as ApiError
      setError(e2.field?.('password') ?? e2.message)
    }
  }
  return (
    <>
      <AdminHeader title="My account" />
      <div className="panel" style={{ maxWidth: 520 }}>
        <h2>Change password</h2>
        <form className="form" onSubmit={submit}>
          {error && <div className="form-alert form-alert--error" role="alert">{error}</div>}
          <div className="field">
            <label htmlFor="cp">Current password</label>
            <input id="cp" type="password" autoComplete="current-password" required value={current} onChange={(e) => setCurrent(e.target.value)} />
          </div>
          <div className="field">
            <label htmlFor="np2">New password</label>
            <input id="np2" type="password" autoComplete="new-password" minLength={10} required value={next} onChange={(e) => setNext(e.target.value)} />
            <span className="hint">At least 10 characters with upper case, a number and a symbol. You will be signed out everywhere.</span>
          </div>
          <button className="btn btn-primary">Update password</button>
        </form>
      </div>
    </>
  )
}
