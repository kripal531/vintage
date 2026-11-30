import { useEffect, useId, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { Link } from 'react-router-dom'
import { ApiError, api } from '../api/client'
import type { DestinationCard, EnquiryConfirmation, EnquiryCreate, EnquirySource } from '../api/types'
import { useSite } from '../context/SiteContext'

const INTERESTS = ['Culture', 'Heritage', 'Nature', 'Wildlife', 'Spiritual', 'Adventure', 'Trekking', 'Food', 'Photography', 'Festivals']
const BUDGETS = ['Not sure yet', 'Under US$1,500 per person', 'US$1,500 - 3,000 per person', 'US$3,000 - 5,000 per person', 'Over US$5,000 per person']
const STAYS = ['Advise me', 'Comfortable guesthouses', 'Heritage hotels', 'Boutique / luxury', 'Homestays', 'A mix']

interface EnquiryFormProps {
  source: EnquirySource
  variant?: 'full' | 'contact'
  destinationId?: number
  tourId?: number
  contextLabel?: string
  heading?: string
}

type Errors = Record<string, string>

export function EnquiryForm({ source, variant = 'full', destinationId, tourId, contextLabel, heading }: EnquiryFormProps) {
  const site = useSite()
  const formId = useId()
  const alertRef = useRef<HTMLDivElement>(null)
  const [destinations, setDestinations] = useState<DestinationCard[]>([])
  const [selectedDest, setSelectedDest] = useState<string[]>([])
  const [form, setForm] = useState<EnquiryCreate>({
    name: '', email: '', country: '', phone: '', phoneIsWhatsApp: false,
    preferredDestinations: '', preferredStartDate: '', preferredEndDate: '', flexibleDates: true,
    travellers: 2, durationDays: null, interests: [], budgetRange: '', accommodationPreference: '',
    message: '', consentGiven: false, source, website: '',
  })
  const [errors, setErrors] = useState<Errors>({})
  const [submitting, setSubmitting] = useState(false)
  const [serverError, setServerError] = useState<string>()
  const [done, setDone] = useState<EnquiryConfirmation>()

  const showDestinationPicker = variant === 'full' && !destinationId && !tourId
  useEffect(() => {
    if (showDestinationPicker) api.get<DestinationCard[]>('/api/destinations').then(setDestinations).catch(() => {})
  }, [showDestinationPicker])

  const set = <K extends keyof EnquiryCreate>(k: K, v: EnquiryCreate[K]) => setForm((f) => ({ ...f, [k]: v }))
  const toggle = (list: string[], v: string) => (list.includes(v) ? list.filter((x) => x !== v) : [...list, v])

  function validate(): Errors {
    const e: Errors = {}
    if (form.name.trim().length < 2) e.name = 'Please tell us your name.'
    if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email.trim())) e.email = 'Please enter a valid email address.'
    if (!form.country.trim()) e.country = 'Please tell us which country you are travelling from.'
    if (form.phone && !/^[0-9+()\-\s.]*$/.test(form.phone)) e.phone = 'Phone may contain digits, spaces and + ( ) - only.'
    if (variant === 'full') {
      if (!form.travellers || form.travellers < 1 || form.travellers > 100) e.travellers = 'Number of travellers must be between 1 and 100.'
      if (form.preferredStartDate && form.preferredEndDate && form.preferredEndDate < form.preferredStartDate)
        e.preferredEndDate = 'The end date must be on or after the start date.'
    } else if (!form.message?.trim()) e.message = 'Please write a short message.'
    if (!form.consentGiven) e.consentGiven = 'Please confirm you agree so that we can reply to you.'
    return e
  }

  async function submit(ev: FormEvent) {
    ev.preventDefault()
    setServerError(undefined)
    const e = validate()
    setErrors(e)
    if (Object.keys(e).length) {
      const first = document.getElementById(`${formId}-${Object.keys(e)[0]}`)
      first?.focus()
      return
    }
    setSubmitting(true)
    try {
      const payload: EnquiryCreate = {
        ...form,
        destinationId: destinationId ?? null,
        tourId: tourId ?? null,
        preferredDestinations: [...selectedDest, form.preferredDestinations?.trim()].filter(Boolean).join(', ') || undefined,
        preferredStartDate: form.preferredStartDate || null,
        preferredEndDate: form.preferredEndDate || null,
        durationDays: form.durationDays || null,
        phone: form.phone || undefined,
      }
      setDone(await api.post<EnquiryConfirmation>('/api/enquiries', payload))
    } catch (err) {
      if (err instanceof ApiError) {
        const fe: Errors = {}
        for (const k of Object.keys(err.fieldErrors)) fe[k.charAt(0).toLowerCase() + k.slice(1)] = err.fieldErrors[k][0]
        setErrors(fe)
        setServerError(err.message)
      } else setServerError('Something went wrong. Please try again.')
      setTimeout(() => alertRef.current?.focus(), 0)
    } finally {
      setSubmitting(false)
    }
  }

  if (done)
    return (
      <div className="confirmation" role="status" aria-live="polite" tabIndex={-1} ref={(el) => el?.focus()}>
        <span className="stamp stamp--forest">Enquiry received</span>
        <h2>Thank you, {form.name.split(' ')[0]}</h2>
        <p>Your enquiry reference is</p>
        <p className="reference">{done.reference}</p>
        <p className="muted" style={{ maxWidth: '55ch', margin: '1rem auto' }}>{done.message}</p>
        <Link to="/journal" className="btn btn-outline">Browse the travel journal</Link>
      </div>
    )

  const field = (name: string, label: string, control: ReactNode, opts: { required?: boolean; hint?: string; full?: boolean } = {}) => (
    <div className={`field${opts.full ? ' full' : ''}`}>
      <label htmlFor={`${formId}-${name}`}>
        {label} {opts.required && <span className="req" aria-hidden="true">*</span>}
      </label>
      {control}
      {opts.hint && <span className="hint" id={`${formId}-${name}-hint`}>{opts.hint}</span>}
      {errors[name] && <span className="error" id={`${formId}-${name}-err`}>{errors[name]}</span>}
    </div>
  )
  const aria = (name: string, hint?: boolean) => ({
    id: `${formId}-${name}`,
    'aria-invalid': errors[name] ? true : undefined,
    'aria-describedby': [errors[name] && `${formId}-${name}-err`, hint && `${formId}-${name}-hint`].filter(Boolean).join(' ') || undefined,
  })

  return (
    <form className="form" onSubmit={submit} noValidate aria-label={heading ?? 'Enquiry form'}>
      {heading && <h2 style={{ marginBottom: 0 }}>{heading}</h2>}
      {contextLabel && <p className="muted" style={{ margin: 0 }}>Enquiring about: <strong>{contextLabel}</strong></p>}

      {serverError && (
        <div className="form-alert form-alert--error" role="alert" tabIndex={-1} ref={alertRef}>{serverError}</div>
      )}

      <fieldset>
        <legend>About you</legend>
        <div className="form-grid">
          {field('name', 'Full name', <input type="text" autoComplete="name" maxLength={120} required value={form.name} onChange={(e) => set('name', e.target.value)} {...aria('name')} />, { required: true })}
          {field('email', 'Email', <input type="email" autoComplete="email" maxLength={254} required value={form.email} onChange={(e) => set('email', e.target.value)} {...aria('email')} />, { required: true })}
          {field('country', 'Country of residence', <input type="text" autoComplete="country-name" maxLength={80} required value={form.country} onChange={(e) => set('country', e.target.value)} {...aria('country')} />, { required: true })}
          {field('phone', 'Phone / WhatsApp (optional)', <input type="tel" autoComplete="tel" maxLength={40} value={form.phone} onChange={(e) => set('phone', e.target.value)} {...aria('phone', true)} />, { hint: 'Include your country code, e.g. +44' })}
          {form.phone && (
            <label className="checkbox full">
              <input type="checkbox" checked={form.phoneIsWhatsApp} onChange={(e) => set('phoneIsWhatsApp', e.target.checked)} />
              This number uses WhatsApp
            </label>
          )}
        </div>
      </fieldset>

      {variant === 'full' && (
        <fieldset>
          <legend>Your journey</legend>
          <div className="form-grid">
            {showDestinationPicker && (
              <div className="field full">
                <span className="label" id={`${formId}-dest-label`}>Destinations you are interested in</span>
                <div className="chip-group" role="group" aria-labelledby={`${formId}-dest-label`}>
                  {destinations.map((d) => (
                    <label key={d.id}>
                      <input type="checkbox" checked={selectedDest.includes(d.name)} onChange={() => setSelectedDest((s) => toggle(s, d.name))} />
                      {d.name}
                    </label>
                  ))}
                </div>
                <input type="text" aria-label="Other destinations" placeholder="Anywhere else? (optional)" maxLength={150} value={form.preferredDestinations} onChange={(e) => set('preferredDestinations', e.target.value)} />
              </div>
            )}
            {field('preferredStartDate', 'Approximate start date', <input type="date" value={form.preferredStartDate ?? ''} onChange={(e) => set('preferredStartDate', e.target.value)} {...aria('preferredStartDate')} />)}
            {field('preferredEndDate', 'Approximate end date', <input type="date" min={form.preferredStartDate ?? undefined} value={form.preferredEndDate ?? ''} onChange={(e) => set('preferredEndDate', e.target.value)} {...aria('preferredEndDate')} />)}
            <label className="checkbox full">
              <input type="checkbox" checked={form.flexibleDates} onChange={(e) => set('flexibleDates', e.target.checked)} />
              My dates are flexible
            </label>
            {field('travellers', 'Number of travellers', <input type="number" min={1} max={100} required value={form.travellers} onChange={(e) => set('travellers', Number(e.target.value))} {...aria('travellers')} />, { required: true })}
            {field('durationDays', 'Trip length (days)', <input type="number" min={1} max={365} value={form.durationDays ?? ''} onChange={(e) => set('durationDays', e.target.value ? Number(e.target.value) : null)} {...aria('durationDays')} />)}
            <div className="field full">
              <span className="label" id={`${formId}-int-label`}>Interests</span>
              <div className="chip-group" role="group" aria-labelledby={`${formId}-int-label`}>
                {INTERESTS.map((i) => (
                  <label key={i}>
                    <input type="checkbox" checked={form.interests.includes(i)} onChange={() => set('interests', toggle(form.interests, i))} />
                    {i}
                  </label>
                ))}
              </div>
            </div>
            {field('budgetRange', 'Approximate budget', (
              <select value={form.budgetRange} onChange={(e) => set('budgetRange', e.target.value)} {...aria('budgetRange', true)}>
                <option value="">Choose…</option>
                {BUDGETS.map((b) => <option key={b}>{b}</option>)}
              </select>
            ), { hint: 'Excluding international flights. Helps us suggest the right style of trip.' })}
            {field('accommodationPreference', 'Accommodation preference', (
              <select value={form.accommodationPreference} onChange={(e) => set('accommodationPreference', e.target.value)} {...aria('accommodationPreference')}>
                <option value="">Choose…</option>
                {STAYS.map((s) => <option key={s}>{s}</option>)}
              </select>
            ))}
          </div>
        </fieldset>
      )}

      {field('message', variant === 'full' ? 'Special requests or questions' : 'Your message', (
        <textarea maxLength={5000} rows={5} value={form.message} onChange={(e) => set('message', e.target.value)} {...aria('message')}
          placeholder={variant === 'full' ? 'Anything that would help - mobility needs, dietary requirements, special occasions…' : ''} />
      ), { required: variant === 'contact' })}

      {/* Honeypot for bots - hidden from people and assistive technology */}
      <div className="honeypot" aria-hidden="true">
        <label>Website<input type="text" tabIndex={-1} autoComplete="off" value={form.website} onChange={(e) => set('website', e.target.value)} /></label>
      </div>

      <div className="callout">
        <strong>Please note:</strong> this is an enquiry, not a booking. Nothing is reserved and no payment is taken.
        {site.ResponseTime ? ` ${site.ResponseTime}` : ''}
      </div>

      <div className="field">
        <label className="checkbox">
          <input type="checkbox" checked={form.consentGiven} onChange={(e) => set('consentGiven', e.target.checked)} {...aria('consentGiven')} />
          <span>
            I agree that my details will be stored and used to reply to this enquiry, as described in the{' '}
            <Link to="/privacy" target="_blank">privacy policy</Link>. <span className="req" aria-hidden="true">*</span>
          </span>
        </label>
        {errors.consentGiven && <span className="error" id={`${formId}-consentGiven-err`}>{errors.consentGiven}</span>}
      </div>

      <div>
        <button className="btn btn-primary" type="submit" disabled={submitting}>
          {submitting ? 'Sending…' : variant === 'full' ? 'Send my trip enquiry' : 'Send message'}
        </button>
      </div>
    </form>
  )
}
