import { useEffect, useRef, useState, type FormEvent } from 'react'
import { Link, useNavigate, useParams, useSearchParams } from 'react-router-dom'
import { ApiError, api } from '../api/client'
import type { ItineraryDay, Lookup, PagedResult } from '../api/types'
import { ErrorState, LoadingState } from '../components/States'
import { useApi } from '../hooks/useApi'
import { AdminHeader, useToast } from './AdminLayout'
import { ImageThumb, resources, type FieldDef, type ResourceDef } from './resources'

type Row = Record<string, unknown>

// ======================= List =======================
export function ResourceListPage({ resourceKey }: { resourceKey: string }) {
  const def = resources[resourceKey]
  const navigate = useNavigate()
  const [params, setParams] = useSearchParams()
  const page = Number(params.get('page') ?? 1)
  const search = params.get('search') ?? ''
  const status = params.get('status') ?? ''
  const [term, setTerm] = useState(search)

  const { data, error, loading, reload } = useApi(async () => {
    if (def.paged) return api.get<PagedResult<Row>>(def.endpoint, { page, search, status, pageSize: 25 })
    const items = await api.get<Row[]>(def.endpoint)
    return { items, page: 1, pageSize: items.length, totalCount: items.length, totalPages: 1 } as PagedResult<Row>
  }, [def.endpoint, page, search, status])

  const update = (k: string, v: string) => {
    const n = new URLSearchParams(params)
    v ? n.set(k, v) : n.delete(k)
    if (k !== 'page') n.delete('page')
    setParams(n)
  }

  return (
    <>
      <AdminHeader title={def.title}>
        {def.canCreate && <Link to={`/admin/${def.key}/new`} className="btn btn-primary btn-sm">Add {def.singular}</Link>}
      </AdminHeader>
      {def.paged && (
        <div className="toolbar">
          <form className="field" onSubmit={(e) => { e.preventDefault(); update('search', term) }}>
            <label htmlFor="r-search">Search</label>
            <input id="r-search" type="search" value={term} onChange={(e) => setTerm(e.target.value)} />
          </form>
          {def.hasStatus && (
            <div className="field">
              <label htmlFor="r-status">Status</label>
              <select id="r-status" value={status} onChange={(e) => update('status', e.target.value)}>
                <option value="">All</option><option>Draft</option><option>Published</option>
              </select>
            </div>
          )}
        </div>
      )}
      {loading ? <LoadingState /> : error || !data ? <ErrorState error={error} onRetry={reload} /> : (
        <>
          <div className="table-wrap">
            <table className="data">
              <thead><tr>{def.columns.map((c) => <th key={c.label}>{c.label}</th>)}<th><span className="sr-only">Actions</span></th></tr></thead>
              <tbody>
                {data.items.map((r) => (
                  <tr key={String(r.id)} onClick={() => navigate(`/admin/${def.key}/${r.id}`)} style={{ cursor: 'pointer' }}>
                    {def.columns.map((c) => <td key={c.label}>{c.render(r)}</td>)}
                    <td><Link to={`/admin/${def.key}/${r.id}`} onClick={(e) => e.stopPropagation()}>Edit</Link></td>
                  </tr>
                ))}
                {data.items.length === 0 && <tr><td colSpan={def.columns.length + 1} className="muted">Nothing here yet.</td></tr>}
              </tbody>
            </table>
          </div>
          {def.paged && data.totalPages > 1 && (
            <div className="pagination">
              <button className="btn btn-outline btn-sm" disabled={page <= 1} onClick={() => update('page', String(page - 1))}>Previous</button>
              <span className="small">Page {page} of {data.totalPages}</span>
              <button className="btn btn-outline btn-sm" disabled={page >= data.totalPages} onClick={() => update('page', String(page + 1))}>Next</button>
            </div>
          )}
        </>
      )}
    </>
  )
}

// ======================= Editor =======================
export function ResourceEditPage({ resourceKey }: { resourceKey: string }) {
  const def = resources[resourceKey]
  const { id } = useParams()
  const isNew = id === 'new'
  const navigate = useNavigate()
  const toast = useToast()
  const [form, setForm] = useState<Row>()
  const [errors, setErrors] = useState<Record<string, string>>({})
  const [formError, setFormError] = useState<string>()
  const [saving, setSaving] = useState(false)
  const alertRef = useRef<HTMLDivElement>(null)

  const loaded = useApi<Row>(() => (isNew ? Promise.resolve({ ...def.defaults }) : api.get<Row>(`${def.endpoint}/${id}`)), [def.endpoint, id])
  useEffect(() => {
    if (loaded.data) setForm(loaded.data)
  }, [loaded.data])

  if (loaded.loading || (!form && !loaded.error)) return <LoadingState />
  if (loaded.error || !form) return <ErrorState error={loaded.error} onRetry={loaded.reload} />

  const set = (name: string, value: unknown) => setForm((f) => ({ ...f, [name]: value }))

  async function save(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    setErrors({})
    setFormError(undefined)
    try {
      const saved = isNew ? await api.post<Row>(def.endpoint, form) : await api.put<Row>(`${def.endpoint}/${id}`, form)
      toast(`${def.singular[0].toUpperCase()}${def.singular.slice(1)} saved`)
      if (isNew) navigate(`/admin/${def.key}/${saved.id}`, { replace: true })
      else setForm(saved)
    } catch (err) {
      const ae = err instanceof ApiError ? err : new ApiError(0, 'Save failed.')
      const fe: Record<string, string> = {}
      for (const [k, v] of Object.entries(ae.fieldErrors)) fe[k.charAt(0).toLowerCase() + k.slice(1).replace(/^\$\./, '')] = v[0]
      setErrors(fe)
      setFormError(ae.message)
      setTimeout(() => alertRef.current?.focus(), 0)
    } finally {
      setSaving(false)
    }
  }

  async function remove() {
    if (!confirm(`Delete this ${def.singular}? This cannot be undone.`)) return
    try {
      await api.del(`${def.endpoint}/${id}`)
      toast(`${def.singular} deleted`)
      navigate(`/admin/${def.key}`)
    } catch (err) {
      toast((err as ApiError).message, 'error')
    }
  }

  const publicUrl = !isNew && def.publicUrl ? def.publicUrl(form) : null
  let lastSection: string | undefined

  return (
    <>
      <AdminHeader title={isNew ? `New ${def.singular}` : `Edit ${def.singular}`}>
        <Link to={`/admin/${def.key}`} className="btn btn-outline btn-sm">Back</Link>
        {publicUrl && <a href={publicUrl} target="_blank" rel="noopener noreferrer" className="btn btn-outline btn-sm">View on site</a>}
        {!isNew && def.canDelete && <button type="button" className="btn btn-danger btn-sm" onClick={remove}>Delete</button>}
      </AdminHeader>
      <form className="panel form" onSubmit={save} noValidate>
        {formError && <div className="form-alert form-alert--error" role="alert" tabIndex={-1} ref={alertRef}>{formError}</div>}
        <div className="form-grid">
          {def.fields.map((f) => {
            const heading = f.section && f.section !== lastSection ? f.section : null
            if (f.section) lastSection = f.section
            return [
              heading && <h2 key={`s-${heading}`} className="full" style={{ fontSize: '1.15rem', margin: '1rem 0 0', borderBottom: '1px solid var(--sand-deep)', paddingBottom: '0.3rem' }}>{heading}</h2>,
              <FieldInput key={f.name} f={f} value={form[f.name]} error={errors[f.name]} onChange={(v) => set(f.name, v)} />,
            ]
          })}
        </div>
        <div className="btn-row">
          <button className="btn btn-primary" disabled={saving}>{saving ? 'Saving…' : 'Save'}</button>
          {!isNew && typeof form.updatedAt === 'string' && <span className="small muted" style={{ alignSelf: 'center' }}>Last updated {new Date(form.updatedAt).toLocaleString()}</span>}
        </div>
      </form>
    </>
  )
}

// ======================= Field renderer =======================
function FieldInput({ f, value, error, onChange }: { f: FieldDef; value: unknown; error?: string; onChange: (v: unknown) => void }) {
  const id = `f-${f.name}`
  const describedBy = [error && `${id}-err`, f.help && `${id}-hint`].filter(Boolean).join(' ') || undefined
  const common = { id, 'aria-invalid': error ? true : undefined, 'aria-describedby': describedBy }

  let control
  switch (f.type) {
    case 'checkbox':
      return (
        <div className={`field${f.full ? ' full' : ''}`}>
          <label className="checkbox">
            <input type="checkbox" checked={!!value} onChange={(e) => onChange(e.target.checked)} {...common} /> {f.label}
          </label>
          {error && <span className="error" id={`${id}-err`}>{error}</span>}
        </div>
      )
    case 'textarea':
      control = <textarea rows={3} maxLength={f.maxLength} value={(value as string) ?? ''} onChange={(e) => onChange(e.target.value)} {...common} />
      break
    case 'longtext':
      control = <textarea rows={10} value={(value as string) ?? ''} onChange={(e) => onChange(e.target.value)} {...common} />
      break
    case 'number':
      control = <input type="number" value={value == null ? '' : String(value)} onChange={(e) => onChange(e.target.value === '' ? null : Number(e.target.value))} {...common} />
      break
    case 'select':
      control = (
        <select value={String(value ?? '')} onChange={(e) => onChange(e.target.value)} {...common}>
          {f.options?.map((o) => <option key={o.value} value={o.value}>{o.label}</option>)}
        </select>
      )
      break
    case 'lookup':
      control = <LookupSelect endpoint={f.lookup!} value={value as number | null} onChange={onChange} common={common} />
      break
    case 'lines':
      control = (
        <textarea rows={5} value={((value as string[]) ?? []).join('\n')} {...common}
          onChange={(e) => onChange(e.target.value.split('\n'))} />
      )
      break
    case 'image':
      control = <ImageInput value={value as string | null} onChange={onChange} common={common} />
      break
    case 'itinerary':
      control = <ItineraryEditor value={(value as ItineraryDay[]) ?? []} onChange={onChange} />
      break
    default:
      control = <input type="text" maxLength={f.maxLength} value={(value as string) ?? ''} onChange={(e) => onChange(e.target.value)} {...common} />
  }
  return (
    <div className={`field${f.full ? ' full' : ''}`}>
      <label htmlFor={id}>{f.label} {f.required && <span className="req" aria-hidden="true">*</span>}</label>
      {control}
      {f.help && <span className="hint" id={`${id}-hint`}>{f.help}</span>}
      {error && <span className="error" id={`${id}-err`}>{error}</span>}
    </div>
  )
}

type Common = { id: string; 'aria-invalid'?: boolean; 'aria-describedby'?: string }

function LookupSelect({ endpoint, value, onChange, common }: { endpoint: string; value: number | null; onChange: (v: unknown) => void; common: Common }) {
  const { data } = useApi(() => api.get<(Lookup & { name: string })[]>(endpoint), [endpoint])
  return (
    <select value={value ?? ''} onChange={(e) => onChange(e.target.value ? Number(e.target.value) : null)} {...common}>
      <option value="">- None -</option>
      {data?.map((o) => <option key={o.id} value={o.id}>{o.name}</option>)}
    </select>
  )
}

function ImageInput({ value, onChange, common }: { value: string | null; onChange: (v: unknown) => void; common: Common }) {
  const toast = useToast()
  const [busy, setBusy] = useState(false)
  async function upload(file: File) {
    if (file.size > 5 * 1024 * 1024) return toast('Images must be 5 MB or smaller.', 'error')
    const fd = new FormData()
    fd.append('file', file)
    setBusy(true)
    try {
      const res = await api.post<{ url: string }>('/api/admin/uploads', fd)
      onChange(res.url)
      toast('Image uploaded - remember to save')
    } catch (err) {
      const ae = err as ApiError
      toast(ae.field?.('file') ?? ae.message, 'error')
    } finally {
      setBusy(false)
    }
  }
  return (
    <div style={{ display: 'flex', gap: '1rem', alignItems: 'center', flexWrap: 'wrap' }}>
      <ImageThumb url={value} />
      <div style={{ flex: 1, minWidth: 220, display: 'grid', gap: '0.5rem' }}>
        <input type="text" placeholder="/uploads/... or https://..." value={value ?? ''} onChange={(e) => onChange(e.target.value)} {...common} />
        <label className="btn btn-outline btn-sm" style={{ justifySelf: 'start' }}>
          {busy ? 'Uploading…' : 'Upload JPG / PNG / WebP'}
          <input type="file" accept="image/jpeg,image/png,image/webp" className="sr-only" disabled={busy}
            onChange={(e) => { const f = e.target.files?.[0]; if (f) upload(f); e.target.value = '' }} />
        </label>
        <span className="hint">Use only photos you own or are licensed to use. Max 5 MB.</span>
      </div>
    </div>
  )
}

function ItineraryEditor({ value, onChange }: { value: ItineraryDay[]; onChange: (v: unknown) => void }) {
  const update = (i: number, patch: Partial<ItineraryDay>) => onChange(value.map((d, j) => (j === i ? { ...d, ...patch } : d)))
  const add = () => onChange([...value, { dayNumber: (value.at(-1)?.dayNumber ?? 0) + 1, title: '', description: '', overnight: '', meals: '' }])
  const remove = (i: number) => onChange(value.filter((_, j) => j !== i))
  return (
    <div className="itinerary-editor">
      {value.map((d, i) => (
        <div key={i} className="itinerary-row">
          <div className="field">
            <label htmlFor={`day-${i}`}>Day</label>
            <input id={`day-${i}`} type="number" min={1} value={d.dayNumber} onChange={(e) => update(i, { dayNumber: Number(e.target.value) })} />
          </div>
          <div className="field">
            <label htmlFor={`title-${i}`}>Title</label>
            <input id={`title-${i}`} type="text" maxLength={160} value={d.title} onChange={(e) => update(i, { title: e.target.value })} />
          </div>
          <div className="field full">
            <label htmlFor={`desc-${i}`}>Description</label>
            <textarea id={`desc-${i}`} rows={2} value={d.description ?? ''} onChange={(e) => update(i, { description: e.target.value })} />
          </div>
          <div className="field">
            <label htmlFor={`on-${i}`}>Overnight</label>
            <input id={`on-${i}`} type="text" maxLength={120} value={d.overnight ?? ''} onChange={(e) => update(i, { overnight: e.target.value })} />
          </div>
          <div className="field">
            <label htmlFor={`meals-${i}`}>Meals</label>
            <input id={`meals-${i}`} type="text" maxLength={120} value={d.meals ?? ''} onChange={(e) => update(i, { meals: e.target.value })} />
          </div>
          <div className="full"><button type="button" className="btn btn-danger btn-sm" onClick={() => remove(i)}>Remove day {d.dayNumber}</button></div>
        </div>
      ))}
      <div><button type="button" className="btn btn-outline btn-sm" onClick={add}>Add day</button></div>
    </div>
  )
}

export type { ResourceDef }
