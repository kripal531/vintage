import { Fragment, useState, type FormEvent, type ReactNode } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError, api } from '../api/client'
import type { Dashboard, EnquiryDetail, EnquiryListItem, EnquiryNote, EnquiryStatus, PagedResult } from '../api/types'
import { enquiryStatuses } from '../api/types'
import { ErrorState, LoadingState } from '../components/States'
import { useAuth } from '../context/AuthContext'
import { useApi } from '../hooks/useApi'
import { formatDate, humanize, whatsAppLink } from '../utils/format'
import { AdminHeader, useToast } from './AdminLayout'

const statusBadge: Record<EnquiryStatus, string> = {
  New: 'badge--red', Contacted: 'badge--amber', Planning: 'badge--blue', Quoted: 'badge--blue', Won: 'badge--green', Closed: '',
}
export const StatusBadge = ({ s }: { s: EnquiryStatus }) => <span className={`badge ${statusBadge[s]}`}>{s}</span>

function EnquiryTable({ rows }: { rows: EnquiryListItem[] }) {
  const navigate = useNavigate()
  return (
    <div className="table-wrap">
      <table className="data">
        <thead>
          <tr><th>Reference</th><th>Received</th><th>Name</th><th>Country</th><th>Interest</th><th>Travellers</th><th>Status</th><th>Follow-up</th></tr>
        </thead>
        <tbody>
          {rows.map((e) => (
            <tr key={e.id} onClick={() => navigate(`/admin/enquiries/${e.id}`)} style={{ cursor: 'pointer' }}>
              <td><Link to={`/admin/enquiries/${e.id}`} onClick={(ev) => ev.stopPropagation()}>{e.reference}</Link></td>
              <td>{formatDate(e.createdAt, true)}</td>
              <td>{e.name}<div className="small muted">{e.email}</div></td>
              <td>{e.country}</td>
              <td>{e.tourTitle ?? e.destinationName ?? e.preferredDestinations ?? '-'}<div className="small muted">{humanize(e.source)}</div></td>
              <td>{e.travellers}</td>
              <td><StatusBadge s={e.status} /></td>
              <td>{e.followUpDate ? formatDate(e.followUpDate) : '-'}</td>
            </tr>
          ))}
          {rows.length === 0 && <tr><td colSpan={8} className="muted">No enquiries match.</td></tr>}
        </tbody>
      </table>
    </div>
  )
}

export function DashboardPage() {
  const { isAdmin } = useAuth()
  const { data, error, loading, reload } = useApi(() => api.get<Dashboard>('/api/admin/dashboard'), [])
  if (loading) return <LoadingState />
  if (error || !data) return <ErrorState error={error} onRetry={reload} />
  const stats: [string, number, boolean?][] = [
    ['New enquiries', data.enquiriesByStatus.New, data.enquiriesByStatus.New > 0],
    ['Enquiries (last 7 days)', data.enquiriesLast7Days],
    ['Follow-ups due', data.followUpsDue, data.followUpsDue > 0],
    ['Published destinations', data.publishedDestinations],
    ['Published tours', data.publishedTours],
    ['Draft tours', data.draftTours],
    ['Published articles', data.publishedPosts],
    ['Reviews awaiting review', data.testimonialsAwaitingReview, data.testimonialsAwaitingReview > 0],
  ]
  return (
    <>
      <AdminHeader title="Dashboard" />
      <div className="stat-grid">
        {stats.map(([label, value, alert]) => (
          <div key={label} className={`stat${alert ? ' stat--alert' : ''}`}>
            <div className="stat__value">{value}</div>
            <div className="stat__label">{label}</div>
          </div>
        ))}
      </div>
      {(data.pagesNeedingReview > 0 || data.destinationsNeedingVerification > 0) && (
        <div className="callout callout--warning">
          <strong>Before launch:</strong>{' '}
          {data.pagesNeedingReview > 0 && <><Link to="/admin/pages">{data.pagesNeedingReview} page(s)</Link> need owner review. </>}
          {data.destinationsNeedingVerification > 0 && <><Link to="/admin/destinations">{data.destinationsNeedingVerification} destination(s)</Link> have practical details flagged for verification. </>}
          Also add real contact details in <Link to="/admin/settings">Settings</Link> and replace demo content.
        </div>
      )}
      {isAdmin && (
        <div className="panel">
          <div className="admin__header" style={{ marginBottom: '0.8rem' }}>
            <h2 style={{ margin: 0 }}>Recent enquiries</h2>
            <Link to="/admin/enquiries">View all</Link>
          </div>
          <EnquiryTable rows={data.recentEnquiries} />
        </div>
      )}
    </>
  )
}

export function EnquiriesPage() {
  const [params, setParams] = useSearchParams()
  const status = params.get('status') ?? ''
  const from = params.get('from') ?? ''
  const to = params.get('to') ?? ''
  const search = params.get('search') ?? ''
  const page = Number(params.get('page') ?? 1)
  const [term, setTerm] = useState(search)
  const { data, error, loading, reload } = useApi(
    () => api.get<PagedResult<EnquiryListItem>>('/api/admin/enquiries', { status, from, to, search, page, pageSize: 20 }),
    [status, from, to, search, page],
  )
  const update = (k: string, v: string) => {
    const n = new URLSearchParams(params)
    v ? n.set(k, v) : n.delete(k)
    if (k !== 'page') n.delete('page')
    setParams(n)
  }

  return (
    <>
      <AdminHeader title="Enquiries" />
      <div className="toolbar">
        <div className="field">
          <label htmlFor="f-status">Status</label>
          <select id="f-status" value={status} onChange={(e) => update('status', e.target.value)}>
            <option value="">All</option>
            {enquiryStatuses.map((s) => <option key={s}>{s}</option>)}
          </select>
        </div>
        <div className="field"><label htmlFor="f-from">From</label><input id="f-from" type="date" value={from} onChange={(e) => update('from', e.target.value)} /></div>
        <div className="field"><label htmlFor="f-to">To</label><input id="f-to" type="date" value={to} onChange={(e) => update('to', e.target.value)} /></div>
        <form className="field" onSubmit={(e) => { e.preventDefault(); update('search', term) }}>
          <label htmlFor="f-search">Search</label>
          <input id="f-search" type="search" placeholder="Name, email, ref…" value={term} onChange={(e) => setTerm(e.target.value)} />
        </form>
      </div>
      {loading ? <LoadingState /> : error || !data ? <ErrorState error={error} onRetry={reload} /> : (
        <>
          <EnquiryTable rows={data.items} />
          <div className="pagination">
            <button className="btn btn-outline btn-sm" disabled={page <= 1} onClick={() => update('page', String(page - 1))}>Previous</button>
            <span className="small">Page {data.page} of {Math.max(1, data.totalPages)} · {data.totalCount} total</span>
            <button className="btn btn-outline btn-sm" disabled={page >= data.totalPages} onClick={() => update('page', String(page + 1))}>Next</button>
          </div>
        </>
      )}
    </>
  )
}

export function EnquiryDetailPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const toast = useToast()
  const { data: e, error, loading, reload, setData } = useApi(() => api.get<EnquiryDetail>(`/api/admin/enquiries/${id}`), [id])
  const [note, setNote] = useState('')
  const [saving, setSaving] = useState(false)

  if (loading) return <LoadingState />
  if (error || !e) return <ErrorState error={error} onRetry={reload} />

  async function update(changes: Partial<Pick<EnquiryDetail, 'status' | 'followUpDate'>>) {
    try {
      const next = await api.put<EnquiryDetail>(`/api/admin/enquiries/${id}`, {
        status: changes.status ?? e!.status,
        followUpDate: 'followUpDate' in changes ? changes.followUpDate || null : e!.followUpDate,
      })
      setData(next)
      toast('Enquiry updated')
    } catch (err) {
      toast((err as ApiError).message, 'error')
    }
  }

  async function addNote(ev: FormEvent) {
    ev.preventDefault()
    if (!note.trim()) return
    setSaving(true)
    try {
      const n = await api.post<EnquiryNote>(`/api/admin/enquiries/${id}/notes`, { content: note })
      setData({ ...e!, notes: [n, ...e!.notes] })
      setNote('')
      toast('Note added')
    } catch (err) {
      toast((err as ApiError).message, 'error')
    } finally {
      setSaving(false)
    }
  }

  async function remove() {
    if (!confirm(`Permanently delete enquiry ${e!.reference} and its notes? Use this for data-deletion requests.`)) return
    await api.del(`/api/admin/enquiries/${id}`)
    toast('Enquiry deleted')
    navigate('/admin/enquiries')
  }

  const rows: [string, ReactNode][] = [
    ['Email', <a href={`mailto:${e.email}?subject=${encodeURIComponent(`Your enquiry ${e.reference}`)}`}>{e.email}</a>],
    ['Country', e.country],
    ['Phone', e.phone ? <>{e.phone} {e.phoneIsWhatsApp && <a href={whatsAppLink(e.phone)} target="_blank" rel="noopener noreferrer">(WhatsApp)</a>}</> : '-'],
    ['Source', humanize(e.source)],
    ['Tour', e.tourTitle ?? '-'],
    ['Destination', e.destinationName ?? '-'],
    ['Preferred destinations', e.preferredDestinations ?? '-'],
    ['Dates', `${e.preferredStartDate ? formatDate(e.preferredStartDate) : '?'} → ${e.preferredEndDate ? formatDate(e.preferredEndDate) : '?'}${e.flexibleDates ? ' (flexible)' : ''}`],
    ['Travellers', e.travellers],
    ['Duration', e.durationDays ? `${e.durationDays} days` : '-'],
    ['Interests', e.interests.length ? e.interests.join(', ') : '-'],
    ['Budget', e.budgetRange ?? '-'],
    ['Accommodation', e.accommodationPreference ?? '-'],
    ['Consent', e.consentGiven ? `Given ${formatDate(e.consentAt, true)}` : 'No'],
    ['Received', formatDate(e.createdAt, true)],
  ]

  return (
    <>
      <AdminHeader title={`Enquiry ${e.reference}`}>
        <Link to="/admin/enquiries" className="btn btn-outline btn-sm">Back to list</Link>
        <button className="btn btn-danger btn-sm" onClick={remove}>Delete</button>
      </AdminHeader>
      <div className="detail-layout" style={{ gridTemplateColumns: 'minmax(0,1fr) 320px' }}>
        <div>
          <div className="panel">
            <h2>{e.name}</h2>
            <dl className="facts">{rows.map(([k, v]) => <Fragment key={k}><dt>{k}</dt><dd>{v}</dd></Fragment>)}</dl>
            <h3 style={{ fontSize: '1.05rem' }}>Message</h3>
            <p style={{ whiteSpace: 'pre-wrap' }}>{e.message ?? <span className="muted">No message.</span>}</p>
          </div>
          <div className="panel">
            <h2>Internal notes</h2>
            <form className="form" onSubmit={addNote}>
              <label htmlFor="note" className="sr-only">New note</label>
              <textarea id="note" rows={3} maxLength={4000} placeholder="Add a private note (not visible to the guest)…" value={note} onChange={(ev) => setNote(ev.target.value)} />
              <div><button className="btn btn-primary btn-sm" disabled={saving || !note.trim()}>Add note</button></div>
            </form>
            <ul className="notes-list" style={{ marginTop: '1rem' }}>
              {e.notes.map((n) => (
                <li key={n.id}>{n.content}<div className="small muted">{n.authorEmail} · {formatDate(n.createdAt, true)}</div></li>
              ))}
              {e.notes.length === 0 && <li className="muted">No notes yet.</li>}
            </ul>
          </div>
        </div>
        <div className="panel" style={{ alignSelf: 'start' }}>
          <h2>Follow-up</h2>
          <div className="form">
            <div className="field">
              <label htmlFor="st">Status</label>
              <select id="st" value={e.status} onChange={(ev) => update({ status: ev.target.value as EnquiryStatus })}>
                {enquiryStatuses.map((s) => <option key={s}>{s}</option>)}
              </select>
            </div>
            <div className="field">
              <label htmlFor="fu">Follow-up date</label>
              <input id="fu" type="date" value={e.followUpDate ?? ''} onChange={(ev) => update({ followUpDate: ev.target.value })} />
            </div>
            <p className="small muted">Last updated {formatDate(e.updatedAt, true)}</p>
          </div>
        </div>
      </div>
    </>
  )
}
