import { Link } from 'react-router-dom'
import type { BlogPostCard, DestinationCard as Dest, GalleryItem, Testimonial, TourCard as Tour } from '../api/types'
import { availabilityLabel } from '../api/types'
import { ImageFrame } from './ImageFrame'
import { formatDate, formatPrice } from '../utils/format'

export function DestinationCard({ d }: { d: Dest }) {
  return (
    <article className="card">
      <div className="card__media">
        <ImageFrame src={d.heroImageUrl} alt={d.heroImageAlt} title={d.name} />
      </div>
      <div className="card__body">
        <span className="eyebrow" style={{ marginBottom: 0 }}>
          {d.region ?? d.country}
        </span>
        <h3 className="card__title">
          <Link to={`/destinations/${d.slug}`}>{d.name}</Link>
        </h3>
        {d.tagline && <p className="muted" style={{ fontStyle: 'italic', margin: 0 }}>{d.tagline}</p>}
        <p style={{ margin: 0 }}>{d.summary}</p>
        <div className="card__footer">
          <span>{d.suggestedDuration ? `Suggested: ${d.suggestedDuration}` : ''}</span>
          <span aria-hidden="true">Explore →</span>
        </div>
      </div>
    </article>
  )
}

export function TourCard({ t }: { t: Tour }) {
  return (
    <article className="card">
      {t.categoryName && <span className="stamp stamp--forest">{t.categoryName}</span>}
      <div className="card__media">
        <ImageFrame src={t.heroImageUrl} alt={t.heroImageAlt} title={t.destinationName ?? t.title} />
      </div>
      <div className="card__body">
        <div className="card__meta">
          <span>{t.durationDays} days</span>
          <span>Activity: {t.activityLevel}</span>
          {t.destinationName && <span>{t.destinationName}</span>}
        </div>
        <h3 className="card__title">
          <Link to={`/tours/${t.slug}`}>{t.title}</Link>
        </h3>
        {t.route && <p className="muted small" style={{ margin: 0 }}>{t.route}</p>}
        <p style={{ margin: 0 }}>{t.summary}</p>
        <div className="card__footer">
          <span>{formatPrice(t.priceFrom, t.priceCurrency)}</span>
          <span className="tag">{availabilityLabel[t.availability]}</span>
        </div>
      </div>
    </article>
  )
}

export function TestimonialCard({ t }: { t: Testimonial }) {
  return (
    <figure className="testimonial" style={{ margin: 0 }}>
      {t.rating && (
        <div aria-label={`Rated ${t.rating} out of 5`} style={{ color: 'var(--brass)', letterSpacing: '0.15em' }}>
          {'★'.repeat(t.rating)}
          <span style={{ opacity: 0.3 }}>{'★'.repeat(5 - t.rating)}</span>
        </div>
      )}
      <blockquote>{t.content}</blockquote>
      <footer>
        <strong>{t.guestName}</strong>
        {t.guestCountry && <>, {t.guestCountry}</>}
        {(t.tripName || t.travelDate) && (
          <div className="small">{[t.tripName, t.travelDate].filter(Boolean).join(' · ')}</div>
        )}
      </footer>
    </figure>
  )
}

export function JournalCard({ item }: { item: GalleryItem }) {
  return (
    <article className="journal-card">
      <ImageFrame src={item.imageUrl} alt={item.altText} title={item.title ?? undefined} ratio="auto" />
      {item.title && <h3>{item.title}</h3>}
      {item.caption && <p className="muted">{item.caption}</p>}
      {item.story && <p>{item.story}</p>}
      <p className="small muted">
        {[item.theme, item.destinationName].filter(Boolean).join(' · ')}
        {item.tourSlug && (
          <>
            {' · '}
            <Link to={`/tours/${item.tourSlug}`}>{item.tourTitle}</Link>
          </>
        )}
      </p>
    </article>
  )
}

export function ArticleCard({ p }: { p: BlogPostCard }) {
  return (
    <article className="card">
      <div className="card__media">
        <ImageFrame src={p.coverImageUrl} alt={p.coverImageAlt} title={p.categoryName ?? 'Travel notes'} ratio="16 / 9" />
      </div>
      <div className="card__body">
        <div className="card__meta">
          {p.categoryName && <span>{p.categoryName}</span>}
          {p.publishedAt && <time dateTime={p.publishedAt}>{formatDate(p.publishedAt)}</time>}
        </div>
        <h3 className="card__title">
          <Link to={`/travel-info/${p.slug}`}>{p.title}</Link>
        </h3>
        <p style={{ margin: 0 }}>{p.excerpt}</p>
      </div>
    </article>
  )
}
