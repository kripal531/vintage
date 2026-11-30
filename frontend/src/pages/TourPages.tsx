import { Link, useParams, useSearchParams } from 'react-router-dom'
import { api } from '../api/client'
import type { Category, DestinationCard as Dest, TourCard as Tour, TourDetail } from '../api/types'
import { availabilityLabel } from '../api/types'
import { Breadcrumbs } from '../components/Breadcrumbs'
import { JournalCard, TourCard } from '../components/Cards'
import { EnquiryForm } from '../components/EnquiryForm'
import { RichText } from '../components/RichText'
import { Seo } from '../components/Seo'
import { EmptyState, ErrorState, LoadingState } from '../components/States'
import { VintageHero } from '../components/VintageHero'
import { useApi } from '../hooks/useApi'
import { formatPrice } from '../utils/format'

export function ToursPage() {
  const [params, setParams] = useSearchParams()
  const category = params.get('category') ?? ''
  const destination = params.get('destination') ?? ''
  const tours = useApi(() => api.get<Tour[]>('/api/tours', { category, destination }), [category, destination])
  const cats = useApi(() => api.get<Category[]>('/api/tours/categories'), [])
  const dests = useApi(() => api.get<Dest[]>('/api/destinations'), [])

  const setFilter = (key: string, value: string) => {
    const next = new URLSearchParams(params)
    if (value) next.set(key, value)
    else next.delete(key)
    setParams(next, { replace: true })
  }

  return (
    <>
      <Seo title="Journeys & experiences" description="Private, cultural, heritage, spiritual, nature and adventure journeys across India, Nepal, Bhutan and Ladakh - all personally guided." />
      <VintageHero compact eyebrow="Journeys & experiences" title="Find your journey" lead="Every itinerary here is a starting point. Tell Navneet what interests you and it can be shaped around your dates and pace.">
        <Breadcrumbs items={[{ label: 'Journeys' }]} />
      </VintageHero>
      <section className="section">
        <div className="container">
          <div className="filter-bar" role="group" aria-label="Filter by experience">
            <button className="pill" aria-pressed={!category} onClick={() => setFilter('category', '')}>All experiences</button>
            {cats.data?.map((c) => (
              <button key={c.id} className="pill" aria-pressed={category === c.slug} onClick={() => setFilter('category', c.slug)}>
                {c.name}
              </button>
            ))}
          </div>
          <div className="filter-bar">
            <label htmlFor="dest-filter" className="small" style={{ fontWeight: 600 }}>Destination</label>
            <select id="dest-filter" style={{ maxWidth: 260 }} value={destination} onChange={(e) => setFilter('destination', e.target.value)}>
              <option value="">All destinations</option>
              {dests.data?.map((d) => <option key={d.id} value={d.slug}>{d.name}</option>)}
            </select>
          </div>
          {tours.loading ? <LoadingState /> : tours.error ? <ErrorState error={tours.error} onRetry={tours.reload} /> :
            tours.data && tours.data.length ? (
              <div className="grid grid-3">{tours.data.map((t) => <TourCard key={t.id} t={t} />)}</div>
            ) : (
              <EmptyState title="No journeys match these filters yet">
                <p>Navneet designs custom trips too - <Link to="/plan-your-trip">tell him what you have in mind</Link>.</p>
              </EmptyState>
            )}
        </div>
      </section>
    </>
  )
}

export function TourDetailPage() {
  const { slug = '' } = useParams()
  const { data: t, error, loading, reload } = useApi(() => api.get<TourDetail>(`/api/tours/${slug}`), [slug])
  if (loading) return <LoadingState />
  if (error || !t) return <div className="container"><ErrorState error={error} onRetry={reload} /></div>

  const crumbs = [{ label: 'Journeys', to: '/tours' }, { label: t.title }]
  const jsonLd = {
    '@context': 'https://schema.org',
    '@type': 'TouristTrip',
    name: t.title,
    description: t.summary,
    ...(t.itinerary.length ? { itinerary: { '@type': 'ItemList', itemListElement: t.itinerary.map((d) => ({ '@type': 'ListItem', position: d.dayNumber, name: d.title })) } } : {}),
  }

  return (
    <>
      <Seo title={t.title} description={t.summary} image={t.heroImageUrl} jsonLd={jsonLd} />
      <VintageHero
        eyebrow={[t.categoryName, `${t.durationDays} days`].filter(Boolean).join(' · ')}
        title={t.title}
        lead={t.summary}
        imageUrl={t.heroImageUrl}
        imageAlt={t.heroImageAlt}
        imageTitle={t.destinationName ?? t.title}
        stamp={availabilityLabel[t.availability]}
        actions={<a href="#enquire" className="btn btn-accent">Send an enquiry</a>}
      >
        <Breadcrumbs items={crumbs} />
      </VintageHero>

      <section className="section">
        <div className="container detail-layout">
          <div>
            {t.description && <div className="content-block"><RichText text={t.description} /></div>}
            {t.highlights.length > 0 && (
              <div className="content-block">
                <h2>Highlights</h2>
                <ul className="bullet-list">{t.highlights.map((h) => <li key={h}>{h}</li>)}</ul>
              </div>
            )}
            {t.itinerary.length > 0 && (
              <div className="content-block">
                <h2>Day by day</h2>
                <ol className="itinerary">
                  {t.itinerary.map((d) => (
                    <li key={d.dayNumber}>
                      <span className="itinerary__day" aria-hidden="true">{d.dayNumber}</span>
                      <h3><span className="sr-only">Day {d.dayNumber}: </span>{d.title}</h3>
                      {d.description && <p style={{ margin: 0 }}>{d.description}</p>}
                      {(d.overnight || d.meals) && (
                        <p className="small muted" style={{ margin: '0.3rem 0 0' }}>
                          {[d.overnight && `Overnight: ${d.overnight}`, d.meals && `Meals: ${d.meals}`].filter(Boolean).join(' · ')}
                        </p>
                      )}
                    </li>
                  ))}
                </ol>
                {t.itinerary.length < t.durationDays && (
                  <p className="small muted">The full day-by-day plan is shared when we plan your journey together.</p>
                )}
              </div>
            )}
            {(t.included.length > 0 || t.excluded.length > 0) && (
              <div className="content-block split" style={{ alignItems: 'start' }}>
                {t.included.length > 0 && (
                  <div>
                    <h2>Included</h2>
                    <ul className="check-list">{t.included.map((i) => <li key={i}>{i}</li>)}</ul>
                  </div>
                )}
                {t.excluded.length > 0 && (
                  <div>
                    <h2>Not included</h2>
                    <ul className="cross-list">{t.excluded.map((i) => <li key={i}>{i}</li>)}</ul>
                  </div>
                )}
              </div>
            )}
            {t.accommodationNotes && (
              <div className="content-block">
                <h2>Accommodation</h2>
                <RichText text={t.accommodationNotes} />
              </div>
            )}
            {t.gallery.length > 0 && (
              <div className="content-block">
                <h2>Gallery</h2>
                <div className="journal-grid">{t.gallery.map((g) => <JournalCard key={g.id} item={g} />)}</div>
              </div>
            )}
            <div className="callout" role="note">
              <strong>Before you travel:</strong> visas, permits, border rules, transport and local conditions can change and must
              be verified before each trip. We cannot guarantee permit approval, weather or wildlife sightings.
            </div>
          </div>

          <aside className="aside-card" aria-label="Journey details">
            <h2 style={{ fontSize: '1.3rem' }}>Journey details</h2>
            <dl className="facts">
              <dt>Duration</dt><dd>{t.durationDays} days</dd>
              {t.route && <><dt>Route</dt><dd>{t.route}</dd></>}
              <dt>Activity</dt><dd>{t.activityLevel}</dd>
              {t.destinationName && (
                <>
                  <dt>Destination</dt>
                  <dd>{t.destinationSlug ? <Link to={`/destinations/${t.destinationSlug}`}>{t.destinationName}</Link> : t.destinationName}</dd>
                </>
              )}
              <dt>Price</dt><dd>{formatPrice(t.priceFrom, t.priceCurrency)}</dd>
              <dt>Availability</dt><dd>{availabilityLabel[t.availability]}</dd>
            </dl>
            {t.priceNote && <p className="small muted">{t.priceNote}</p>}
            <a href="#enquire" className="btn btn-primary" style={{ width: '100%' }}>Plan this trip</a>
          </aside>
        </div>
      </section>

      <section className="section section--sand" id="enquire">
        <div className="narrow">
          <EnquiryForm source="Tour" tourId={t.id} contextLabel={t.title} heading="Enquire about this journey" />
        </div>
      </section>
    </>
  )
}
