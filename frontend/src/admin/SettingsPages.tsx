import { useEffect, useState, type FormEvent } from 'react'
import { ApiError, api } from '../api/client'
import type { Category, SiteSetting } from '../api/types'
import { ErrorState, LoadingState } from '../components/States'
import { useApi } from '../hooks/useApi'
import { AdminHeader, useToast } from './AdminLayout'

export function SettingsPage() {
  const toast = useToast()
  const { data, error, loading, reload } = useApi(() => api.get<SiteSetting[]>('/api/admin/settings'), [])
  const [values, setValues] = useState<Record<string, string>>({})
  const [saving, setSaving] = useState(false)
  useEffect(() => {
    if (data) setValues(Object.fromEntries(data.map((s) => [s.key, s.value ?? ''])))
  }, [data])

  if (loading) return <LoadingState />
  if (error || !data) return <ErrorState error={error} onRetry={reload} />

  const groups = [...new Set(data.map((s) => s.group))]
  async function save(e: FormEvent) {
    e.preventDefault()
    setSaving(true)
    try {
      await api.put('/api/admin/settings', Object.entries(values).map(([key, value]) => ({ key, value })))
      toast('Settings saved')
    } catch (err) {
      toast((err as ApiError).message, 'error')
    } finally {
      setSaving(false)
    }
  }

  return (
    <>
      <AdminHeader title="Website settings" />
      <div className="callout">
        Only enter details Navneet has confirmed. Empty fields are hidden on the public site - nothing is shown as a placeholder to visitors.
      </div>
      <form onSubmit={save}>
        {groups.map((g) => (
          <fieldset key={g} className="panel" style={{ marginBottom: '1.25rem' }}>
            <legend>{g}</legend>
            <div className="form-grid">
              {data.filter((s) => s.group === g).map((s) => (
                <div key={s.key} className={`field${(values[s.key]?.length ?? 0) > 60 ? ' full' : ''}`}>
                  <label htmlFor={`s-${s.key}`}>{s.label}</label>
                  {(values[s.key]?.length ?? 0) > 60 ? (
                    <textarea id={`s-${s.key}`} rows={2} maxLength={2000} value={values[s.key] ?? ''} onChange={(e) => setValues((v) => ({ ...v, [s.key]: e.target.value }))} />
                  ) : (
                    <input id={`s-${s.key}`} type="text" maxLength={2000} value={values[s.key] ?? ''} onChange={(e) => setValues((v) => ({ ...v, [s.key]: e.target.value }))} />
                  )}
                </div>
              ))}
            </div>
          </fieldset>
        ))}
        <button className="btn btn-primary" disabled={saving}>{saving ? 'Saving…' : 'Save settings'}</button>
      </form>
    </>
  )
}

function CategoryManager({ kind, title }: { kind: 'tours' | 'blog'; title: string }) {
  const toast = useToast()
  const { data, error, loading, reload } = useApi(() => api.get<Category[]>(`/api/admin/categories/${kind}`), [kind])
  const [name, setName] = useState('')
  const [editing, setEditing] = useState<{ id: number; name: string } | null>(null)

  async function add(e: FormEvent) {
    e.preventDefault()
    try {
      await api.post(`/api/admin/categories/${kind}`, { name, sortOrder: data?.length ?? 0 })
      setName('')
      toast('Category added')
      reload()
    } catch (err) {
      toast((err as ApiError).message, 'error')
    }
  }
  async function rename(c: Category) {
    if (!editing) return
    try {
      await api.put(`/api/admin/categories/${kind}/${c.id}`, { name: editing.name, slug: c.slug, description: c.description, sortOrder: c.sortOrder })
      setEditing(null)
      toast('Category updated')
      reload()
    } catch (err) {
      toast((err as ApiError).message, 'error')
    }
  }
  async function remove(c: Category) {
    if (!confirm(`Delete "${c.name}"? Items using it will become uncategorised.`)) return
    await api.del(`/api/admin/categories/${kind}/${c.id}`)
    toast('Category deleted')
    reload()
  }

  return (
    <div className="panel">
      <h2>{title}</h2>
      {loading ? <LoadingState /> : error ? <ErrorState error={error} onRetry={reload} /> : (
        <div className="table-wrap" style={{ marginBottom: '1rem' }}>
          <table className="data">
            <thead><tr><th>Name</th><th>Slug</th><th>Items</th><th><span className="sr-only">Actions</span></th></tr></thead>
            <tbody>
              {data?.map((c) => (
                <tr key={c.id}>
                  <td>
                    {editing?.id === c.id ? (
                      <input aria-label="Category name" type="text" value={editing.name} onChange={(e) => setEditing({ id: c.id, name: e.target.value })} />
                    ) : c.name}
                  </td>
                  <td>{c.slug}</td>
                  <td>{c.itemCount}</td>
                  <td className="btn-row">
                    {editing?.id === c.id ? (
                      <>
                        <button className="btn btn-primary btn-sm" onClick={() => rename(c)}>Save</button>
                        <button className="btn btn-outline btn-sm" onClick={() => setEditing(null)}>Cancel</button>
                      </>
                    ) : (
                      <>
                        <button className="btn btn-outline btn-sm" onClick={() => setEditing({ id: c.id, name: c.name })}>Rename</button>
                        <button className="btn btn-danger btn-sm" onClick={() => remove(c)}>Delete</button>
                      </>
                    )}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      <form className="toolbar" onSubmit={add}>
        <div className="field">
          <label htmlFor={`new-${kind}`}>New category</label>
          <input id={`new-${kind}`} type="text" maxLength={80} required value={name} onChange={(e) => setName(e.target.value)} />
        </div>
        <button className="btn btn-primary btn-sm">Add</button>
      </form>
    </div>
  )
}

export function CategoriesPage() {
  return (
    <>
      <AdminHeader title="Categories" />
      <CategoryManager kind="tours" title="Tour experience types" />
      <CategoryManager kind="blog" title="Blog categories" />
    </>
  )
}
