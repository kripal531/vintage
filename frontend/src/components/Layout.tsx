import { useEffect, useState } from 'react'
import { Link, NavLink, Outlet, useLocation } from 'react-router-dom'
import { useSite } from '../context/SiteContext'
import { whatsAppLink } from '../utils/format'

const navItems = [
  { to: '/destinations', label: 'Destinations' },
  { to: '/tours', label: 'Journeys' },
  { to: '/about', label: 'About Navneet' },
  { to: '/journal', label: 'Journal' },
  { to: '/reviews', label: 'Reviews' },
  { to: '/travel-info', label: 'Travel Info' },
  { to: '/contact', label: 'Contact' },
]

export function BrandMark() {
  return (
    <svg className="brand__mark" viewBox="0 0 64 64" aria-hidden="true">
      <circle cx="32" cy="32" r="30" fill="#2f4a3a" />
      <circle cx="32" cy="32" r="26" fill="none" stroke="#c9a96b" strokeWidth="1.5" strokeDasharray="3 2" />
      <path d="M12 44 L24 26 L31 35 L38 22 L52 44 Z" fill="#f4ecdd" />
      <text x="32" y="56" textAnchor="middle" fontFamily="Georgia, serif" fontSize="8" fill="#c9a96b">NS</text>
    </svg>
  )
}

export function Header() {
  const [open, setOpen] = useState(false)
  const { pathname } = useLocation()
  const site = useSite()
  useEffect(() => {
    setOpen(false)
  }, [pathname])

  return (
    <>
      {site.SiteNotice && <div className="notice-bar" role="note">{site.SiteNotice}</div>}
      <header className="site-header">
        <div className="container site-header__inner">
          <Link to="/" className="brand" aria-label="Navneet Singh - home">
            <BrandMark />
            <span>
              <span className="brand__name">Navneet Singh</span>
              <span className="brand__tag">Guided journeys · India & the Himalaya</span>
            </span>
          </Link>
          <button
            className="nav-toggle"
            aria-expanded={open}
            aria-controls="main-nav"
            onClick={() => setOpen((o) => !o)}
          >
            {open ? 'Close' : 'Menu'}
          </button>
          <nav id="main-nav" className={`main-nav${open ? ' open' : ''}`} aria-label="Main">
            <ul>
              {navItems.map((n) => (
                <li key={n.to}>
                  <NavLink to={n.to}>{n.label}</NavLink>
                </li>
              ))}
              <li>
                <Link to="/plan-your-trip" className="btn btn-accent btn-sm">
                  Plan your trip
                </Link>
              </li>
            </ul>
          </nav>
        </div>
      </header>
    </>
  )
}

export function Footer() {
  const site = useSite()
  const socials = [
    ['Instagram', site.InstagramUrl],
    ['Facebook', site.FacebookUrl],
    ['YouTube', site.YouTubeUrl],
    ['TripAdvisor', site.TripAdvisorUrl],
  ].filter(([, url]) => !!url) as [string, string][]

  return (
    <footer className="site-footer">
      <div className="container">
        <div className="footer-grid">
          <div>
            <h2>Navneet Singh</h2>
            <p>{site.Tagline ?? 'Personally guided journeys across India, Nepal, Bhutan and Ladakh.'}</p>
            <p className="small" style={{ opacity: 0.85 }}>
              Border rules, permits, transport and local travel conditions can change and must be verified before each trip.
            </p>
          </div>
          <div>
            <h2>Explore</h2>
            <ul className="footer-list">
              <li><Link to="/destinations">Destinations</Link></li>
              <li><Link to="/tours">Journeys & experiences</Link></li>
              <li><Link to="/plan-your-trip">Plan a custom trip</Link></li>
              <li><Link to="/journal">Travel journal</Link></li>
            </ul>
          </div>
          <div>
            <h2>Information</h2>
            <ul className="footer-list">
              <li><Link to="/travel-info">Travel information</Link></li>
              <li><Link to="/faq">FAQ</Link></li>
              <li><Link to="/privacy">Privacy policy</Link></li>
              <li><Link to="/terms">Terms & enquiries</Link></li>
            </ul>
          </div>
          <div>
            <h2>Get in touch</h2>
            <ul className="footer-list">
              {site.BusinessEmail && <li><a href={`mailto:${site.BusinessEmail}`}>{site.BusinessEmail}</a></li>}
              {site.BusinessPhone && <li><a href={`tel:${site.BusinessPhone.replace(/\s/g, '')}`}>{site.BusinessPhone}</a></li>}
              {site.WhatsAppNumber && (
                <li><a href={whatsAppLink(site.WhatsAppNumber)} target="_blank" rel="noopener noreferrer">WhatsApp</a></li>
              )}
              <li><Link to="/contact">Send a message</Link></li>
              {socials.map(([name, url]) => (
                <li key={name}><a href={url} target="_blank" rel="noopener noreferrer">{name}</a></li>
              ))}
            </ul>
          </div>
        </div>
        <div className="footer-bottom">
          <span>© {new Date().getFullYear()} Navneet Singh. All rights reserved.</span>
          <span>An enquiry is not a booking - every journey is confirmed personally in writing.</span>
        </div>
      </div>
    </footer>
  )
}

export function PublicLayout() {
  const { pathname } = useLocation()
  // Block body on purpose: newer browsers return a Promise from scrollTo, which React must not receive.
  useEffect(() => {
    window.scrollTo(0, 0)
  }, [pathname])
  return (
    <div className="app-shell">
      <a href="#main" className="skip-link">Skip to content</a>
      <Header />
      <main id="main" tabIndex={-1}>
        <Outlet />
      </main>
      <Footer />
    </div>
  )
}
