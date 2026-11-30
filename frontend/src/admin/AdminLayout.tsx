import { createContext, useCallback, useContext, useEffect, useState, type ReactNode } from 'react'
import { Link, NavLink, Navigate, Outlet, useLocation } from 'react-router-dom'
import { BrandMark } from '../components/Layout'
import { Seo } from '../components/Seo'
import { LoadingState } from '../components/States'
import { useAuth } from '../context/AuthContext'
import './admin.css'

// ---------- Toast notifications for success / error feedback ----------
type Toast = { text: string; kind: 'ok' | 'error' } | null
const ToastContext = createContext<(text: string, kind?: 'ok' | 'error') => void>(() => {})
export const useToast = () => useContext(ToastContext)

function ToastHost({ children }: { children: ReactNode }) {
  const [toast, setToast] = useState<Toast>(null)
  const show = useCallback((text: string, kind: 'ok' | 'error' = 'ok') => setToast({ text, kind }), [])
  useEffect(() => {
    if (!toast) return
    const t = setTimeout(() => setToast(null), 4000)
    return () => clearTimeout(t)
  }, [toast])
  return (
    <ToastContext.Provider value={show}>
      {children}
      <div aria-live="polite" role="status">
        {toast && <div className={`toast${toast.kind === 'error' ? ' toast--error' : ''}`}>{toast.text}</div>}
      </div>
    </ToastContext.Provider>
  )
}

const sections: { heading: string; items: { to: string; label: string; adminOnly?: boolean }[] }[] = [
  { heading: 'Overview', items: [{ to: '/admin', label: 'Dashboard' }, { to: '/admin/enquiries', label: 'Enquiries', adminOnly: true }] },
  {
    heading: 'Content',
    items: [
      { to: '/admin/destinations', label: 'Destinations' },
      { to: '/admin/tours', label: 'Tours' },
      { to: '/admin/categories', label: 'Categories' },
      { to: '/admin/gallery', label: 'Gallery & journal' },
      { to: '/admin/blog', label: 'Blog posts' },
      { to: '/admin/faqs', label: 'FAQs' },
      { to: '/admin/testimonials', label: 'Reviews' },
      { to: '/admin/pages', label: 'Pages & policies' },
    ],
  },
  { heading: 'Site', items: [{ to: '/admin/settings', label: 'Settings', adminOnly: true }, { to: '/admin/account', label: 'My account' }] },
]

export function AdminLayout() {
  const { user, checking, logout, isAdmin } = useAuth()
  const location = useLocation()
  const [open, setOpen] = useState(false)
  useEffect(() => {
    setOpen(false)
  }, [location.pathname])

  if (checking) return <LoadingState label="Checking your session…" />
  if (!user) return <Navigate to="/admin/login" replace state={{ from: location.pathname }} />

  return (
    <ToastHost>
      <Seo title="Admin" noIndex />
      <div className="admin-mobile-toggle">
        <strong>Admin</strong>
        <button className="btn btn-outline btn-sm" aria-expanded={open} aria-controls="admin-sidebar" onClick={() => setOpen((o) => !o)}>
          {open ? 'Close' : 'Menu'}
        </button>
      </div>
      <div className="admin">
        <aside id="admin-sidebar" className={`admin__sidebar${open ? ' open' : ''}`}>
          <Link to="/admin" className="brand">
            <BrandMark />
            <span>
              <span className="brand__name" style={{ fontSize: '1.1rem' }}>Navneet Singh</span>
              <span className="brand__tag">Admin</span>
            </span>
          </Link>
          <nav aria-label="Admin">
            {sections.map((s) => (
              <div key={s.heading}>
                <div className="admin__nav-heading">{s.heading}</div>
                <ul className="admin__nav">
                  {s.items.filter((i) => !i.adminOnly || isAdmin).map((i) => (
                    <li key={i.to}><NavLink to={i.to} end={i.to === '/admin'}>{i.label}</NavLink></li>
                  ))}
                </ul>
              </div>
            ))}
          </nav>
          <div className="admin__user">
            <div>Signed in as<br /><strong>{user.email}</strong></div>
            <div className="btn-row">
              <Link to="/" className="btn btn-outline btn-sm" target="_blank">View site</Link>
              <button className="btn btn-outline btn-sm" onClick={() => logout()}>Log out</button>
            </div>
          </div>
        </aside>
        <main className="admin__main" id="main">
          <Outlet />
        </main>
      </div>
    </ToastHost>
  )
}

export function AdminHeader({ title, children }: { title: string; children?: ReactNode }) {
  return (
    <div className="admin__header">
      <h1>{title}</h1>
      {children && <div className="btn-row">{children}</div>}
    </div>
  )
}
