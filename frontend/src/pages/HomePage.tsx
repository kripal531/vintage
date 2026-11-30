import { Link } from 'react-router-dom'
import { api } from '../api/client'
import type { DestinationCard as Dest, Testimonial, TourCard as Tour } from '../api/types'
import { DestinationCard, TestimonialCard, TourCard } from '../components/Cards'
import { EnquiryForm } from '../components/EnquiryForm'
import { Seo } from '../components/Seo'
import { ErrorState, LoadingState } from '../components/States'
import { SectionHeading, VintageHero } from '../components/VintageHero'
import { useSite } from '../context/SiteContext'
import { useApi } from '../hooks/useApi'

const philosophy = [
  { title: 'Planned personally', text: 'Every route is shaped around your interests, pace and comfort - not a fixed catalogue.' },
  { title: 'Travelled together', text: 'Navneet guides and hosts in person, so you always have someone who knows the way.' },
  { title: 'Respectful by design', text: 'Small groups, local homes and guides, and care for sacred places and fragile landscapes.' },
  { title: 'Honest advice', text: 'Clear guidance on seasons, altitude and permits - and no promises we cannot keep.' },
]

const experiences = [
  { title: 'Heritage & palaces', text: 'Forts, havelis and Mughal monuments, explained by someone who loves their stories.' },
  { title: 'Monasteries & mountains', text: 'Quiet mornings in Himalayan gompas and walks beneath snow peaks.' },
  { title: 'Villages & homestays', text: 'Share tea, meals and conversation with the families who live here.' },
  { title: 'Custom journeys', text: 'Anniversaries, photography trips, family travel - designed from scratch.' },
]

export default function HomePage() {
  const site = useSite()
  const destinations = useApi(() => api.get<Dest[]>('/api/destinations', { featured: true }), [])
  const tours = useApi(() => api.get<Tour[]>('/api/tours', { featured: true }), [])
  const reviews = useApi(() => api.get<Testimonial[]>('/api/testimonials'), [])

  const jsonLd = {
    '@context': 'https://schema.org',
    '@type': 'TravelAgency',
    name: site.BusinessName ?? 'Navneet Singh',
    description: 'Personally guided journeys across India, Nepal, Bhutan and Ladakh.',
    areaServed: ['India', 'Nepal', 'Bhutan'],
    ...(site.BusinessEmail ? { email: site.BusinessEmail } : {}),
    ...(site.BusinessPhone ? { telephone: site.BusinessPhone } : {}),
  }

  return (
    <>
      <Seo jsonLd={jsonLd} />
      <VintageHero
        eyebrow="India · Nepal · Bhutan · Ladakh"
        title={site.HeroHeadline ?? <>Journeys written in the <em>margins of old maps</em></>}
        lead={site.HeroSubheadline ?? 'Travel the Himalaya and the Indian subcontinent with Navneet Singh - a local guide who plans every route personally and travels it with you.'}
        imageTitle="The Himalaya"
        stamp="Personally guided"
        actions={
          <>
            <Link to="/tours" className="btn btn-primary">Explore journeys</Link>
            <Link to="/plan-your-trip" className="btn btn-outline">Plan your trip</Link>
          </>
        }
      />

      <section className="section">
        <div className="container split">
          <div>
            <span className="eyebrow">Your host</span>
            <h2>Namaste - I'm Navneet</h2>
            <p className="lead">
              I welcome travellers from around the world and guide them, personally, through the places I know and love:
              the palace cities of India, the temples of Kathmandu, the valleys of Bhutan and the high desert of Ladakh.
            </p>
            <p>From your first message to your journey home, you will plan and travel with the same person.</p>
            <Link to="/about" className="btn btn-outline">Read Navneet's story</Link>
          </div>
          <div className="philosophy-list">
            {philosophy.map((p) => (
              <div key={p.title} className="philosophy-item">
                <h3>{p.title}</h3>
                <p className="muted" style={{ margin: 0 }}>{p.text}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      <section className="section section--sand" aria-labelledby="dest-heading">
        <div className="container">
          <SectionHeading eyebrow="Where we travel" title="Featured destinations">
            <p id="dest-heading">Four remarkable regions, each with its own seasons, cultures and rhythms.</p>
          </SectionHeading>
          {destinations.loading ? <LoadingState /> : destinations.error ? <ErrorState error={destinations.error} onRetry={destinations.reload} /> : (
            <div className="grid grid-4">
              {destinations.data?.map((d) => <DestinationCard key={d.id} d={d} />)}
            </div>
          )}
          <p style={{ textAlign: 'center', marginTop: '2rem' }}>
            <Link to="/destinations" className="btn btn-outline">All destinations</Link>
          </p>
        </div>
      </section>

      <section className="section">
        <div className="container">
          <SectionHeading eyebrow="Signature experiences" title="Ways to travel with Navneet" />
          <div className="philosophy-list">
            {experiences.map((e) => (
              <div key={e.title} className="philosophy-item">
                <h3>{e.title}</h3>
                <p className="muted">{e.text}</p>
              </div>
            ))}
          </div>
        </div>
      </section>

      <section className="section section--sand">
        <div className="container">
          <SectionHeading eyebrow="Sample journeys" title="Journeys to begin with">
            <p>Starting points for conversation - every itinerary can be adjusted to suit you.</p>
          </SectionHeading>
          {tours.loading ? <LoadingState /> : tours.error ? <ErrorState error={tours.error} onRetry={tours.reload} /> : (
            <div className="grid grid-3">
              {tours.data?.slice(0, 6).map((t) => <TourCard key={t.id} t={t} />)}
            </div>
          )}
          <p style={{ textAlign: 'center', marginTop: '2rem' }}>
            <Link to="/tours" className="btn btn-primary">See all journeys</Link>
          </p>
        </div>
      </section>

      {reviews.data && reviews.data.length > 0 && (
        <section className="section">
          <div className="container">
            <SectionHeading eyebrow="From our guests" title="Travellers' words" />
            <div className="grid grid-3">
              {reviews.data.slice(0, 3).map((t) => <TestimonialCard key={t.id} t={t} />)}
            </div>
            <p style={{ textAlign: 'center', marginTop: '2rem' }}>
              <Link to="/reviews">Read all reviews</Link>
            </p>
          </div>
        </section>
      )}

      <section className="section section--forest" id="contact">
        <div className="container split" style={{ alignItems: 'start' }}>
          <div>
            <span className="eyebrow">Start a conversation</span>
            <h2>Tell me about the journey you have in mind</h2>
            <p>Share a few details and I will reply personally with ideas, seasons to consider and honest advice.</p>
            <p className="small" style={{ opacity: 0.85 }}>
              Prefer more detail? Use the <Link to="/plan-your-trip" style={{ color: '#f1e5c8' }}>full trip planner</Link>.
            </p>
          </div>
          <div style={{ background: 'var(--ivory)', color: 'var(--ink)', padding: 'clamp(1.25rem, 3vw, 2rem)' }}>
            <EnquiryForm source="Contact" variant="contact" />
          </div>
        </div>
      </section>
    </>
  )
}
