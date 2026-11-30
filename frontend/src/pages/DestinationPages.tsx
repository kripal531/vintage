import { Link, useParams } from 'react-router-dom'
import { api } from '../api/client'
import type { DestinationCard as Dest, DestinationDetail } from '../api/types'
import { Breadcrumbs } from '../components/Breadcrumbs'
import { DestinationCard, JournalCard, TourCard } from '../components/Cards'
import { EnquiryForm } from '../components/EnquiryForm'
import { RichText } from '../components/RichText'
import { Seo } from '../components/Seo'
import { EmptyState, ErrorState, LoadingState } from '../components/States'
import { VintageHero } from '../components/VintageHero'
import { useApi } from '../hooks/useApi'

export function DestinationsPage() {
  const { data, error, loading, reload } = useApi(() => api.get<Dest[]>('/api/destinations'), [])
  return (
    <>
      <Seo title="Destinations" description="Explore India, Nepal, Bhutan, Ladakh and more - destinations for personally guided journeys with Navneet Singh." />
      <VintageHero compact eyebrow="The atlas" title="Destinations" lead="From desert forts to Himalayan monasteries - choose a region to discover its seasons, culture and sample journeys.">
        <Breadcrumbs items={[{ label: 'Destinations' }]} />
      </VintageHero>
      <section className="section">
        <div className="container">
          {loading ? <LoadingState /> : error ? <ErrorState error={error} onRetry={reload} /> :
            data && data.length ? <div className="grid grid-3">{data.map((d) => <DestinationCard key={d.id} d={d} />)}</div> :
            <EmptyState title="Destinations are being prepared" />}
        </div>
      </section>
    </>
  )
}

export function DestinationDetailPage() {
  const { slug = '' } = useParams()
  const { data: d, error, loading, reload } = useApi(() => api.get<DestinationDetail>(`/api/destinations/${slug}`), [slug])

  if (loading) return <LoadingState />
  if (error || !d) return <div className="container"><ErrorState error={error} onRetry={reload} /></div>

  return (
    <>
      <Seo title={`${d.name} - travel guide`} description={d.summary} image={d.heroImageUrl} />
      <VintageHero
        eyebrow={d.region ?? d.country}
        title={d.name}
        lead={d.tagline ?? d.summary}
        imageUrl={d.heroImageUrl}
        imageAlt={d.heroImageAlt}
        imageTitle={d.name}
        stamp={d.country}
        actions={<a href="#enquire" className="btn btn-accent">Plan this trip</a>}
      >
        <Breadcrumbs items={[{ label: 'Destinations', to: '/destinations' }, { label: d.name }]} />
      </VintageHero>

      <section className="section">
        <div className="container detail-layout">
          <div>
            {d.needsVerification && (
              <div className="callout callout--warning" role="note">
                <strong>Good to know:</strong> practical details on this page (seasons, permits, entry rules) are general guidance.
                Border rules, permits, transport and local conditions can change and must be verified before each trip.
              </div>
            )}
            <div className="content-block">
              <h2>Overview</h2>
              <p className="lead">{d.summary}</p>
              <RichText text={d.overview} />
            </div>
            {d.highlights.length > 0 && (
              <div className="content-block">
                <h2>Highlights</h2>
                <ul className="bullet-list">{d.highlights.map((h) => <li key={h}>{h}</li>)}</ul>
              </div>
            )}
            {d.bestTimeToVisit && (
              <div className="content-block">
                <h2>Best time to visit</h2>
                <RichText text={d.bestTimeToVisit} />
              </div>
            )}
            {d.culture && (
              <div className="content-block">
                <h2>Culture & etiquette</h2>
                <RichText text={d.culture} />
              </div>
            )}
            {d.travelNotes && (
              <div className="content-block">
                <h2>Travel notes</h2>
                <RichText text={d.travelNotes} />
              </div>
            )}
            {d.gallery.length > 0 && (
              <div className="content-block">
                <h2>Gallery</h2>
                <div className="journal-grid">{d.gallery.map((g) => <JournalCard key={g.id} item={g} />)}</div>
              </div>
            )}
            {d.faqs.length > 0 && (
              <div className="content-block faq">
                <h2>Questions about {d.name}</h2>
                {d.faqs.map((f) => (
                  <details key={f.id}>
                    <summary>{f.question}</summary>
                    <div><RichText text={f.answer} className="" /></div>
                  </details>
                ))}
              </div>
            )}
          </div>
          <aside className="aside-card" aria-label={`${d.name} at a glance`}>
            <h2 style={{ fontSize: '1.3rem' }}>At a glance</h2>
            <dl className="facts">
              <dt>Country</dt><dd>{d.country}</dd>
              {d.region && <><dt>Region</dt><dd>{d.region}</dd></>}
              {d.suggestedDuration && <><dt>Suggested</dt><dd>{d.suggestedDuration}</dd></>}
              <dt>Journeys</dt><dd>{d.tours.length || 'Custom only'}</dd>
            </dl>
            <a href="#enquire" className="btn btn-primary" style={{ width: '100%' }}>Send an enquiry</a>
          </aside>
        </div>
      </section>

      {d.tours.length > 0 && (
        <section className="section section--sand">
          <div className="container">
            <h2>Journeys in {d.name}</h2>
            <div className="grid grid-3">{d.tours.map((t) => <TourCard key={t.id} t={t} />)}</div>
          </div>
        </section>
      )}

      <section className="section" id="enquire">
        <div className="narrow">
          <EnquiryForm source="Destination" destinationId={d.id} contextLabel={d.name} heading={`Plan a journey to ${d.name}`} />
          <p className="small muted" style={{ marginTop: '1rem' }}>
            Looking for several countries? Try the <Link to="/plan-your-trip">custom trip planner</Link>.
          </p>
        </div>
      </section>
    </>
  )
}
