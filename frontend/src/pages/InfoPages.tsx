import { Fragment, useState } from 'react'
import { Link, useParams, useSearchParams } from 'react-router-dom'
import { api } from '../api/client'
import type { BlogPostCard, BlogPostDetail, Category, ContentPage, Faq, GalleryItem, PagedResult, Testimonial } from '../api/types'
import { Breadcrumbs } from '../components/Breadcrumbs'
import { ArticleCard, JournalCard, TestimonialCard } from '../components/Cards'
import { EnquiryForm } from '../components/EnquiryForm'
import { ImageFrame } from '../components/ImageFrame'
import { RichText } from '../components/RichText'
import { Seo } from '../components/Seo'
import { EmptyState, ErrorState, LoadingState } from '../components/States'
import { VintageHero } from '../components/VintageHero'
import { useSite } from '../context/SiteContext'
import { useApi } from '../hooks/useApi'
import { formatDate, whatsAppLink } from '../utils/format'

// ---------------- About ----------------
export function AboutPage() {
  const site = useSite()
  const page = useApi(() => api.get<ContentPage>('/api/pages/about'), [])
  const facts = [
    ['Languages', site.LanguagesSpoken],
    ['Guiding experience', site.GuidingExperience],
    ['Licences & registrations', site.Licences],
  ].filter(([, v]) => !!v) as [string, string][]

  return (
    <>
      <Seo title="About Navneet" description={page.data?.metaDescription ?? 'Meet Navneet Singh, your personal guide and travel host.'} />
      <VintageHero eyebrow="Your guide & host" title="About Navneet Singh" lead="A personal travel host for international guests exploring India and the Himalaya." imageTitle="Navneet Singh" stamp="Local knowledge">
        <Breadcrumbs items={[{ label: 'About Navneet' }]} />
      </VintageHero>
      <section className="section">
        <div className="container detail-layout">
          <div>
            {page.loading ? <LoadingState /> : page.error ? <ErrorState error={page.error} onRetry={page.reload} /> : <RichText text={page.data?.content} />}
          </div>
          <aside className="aside-card">
            <h2 style={{ fontSize: '1.3rem' }}>Travel with confidence</h2>
            {facts.length > 0 ? (
              <dl className="facts">{facts.map(([k, v]) => <Fragment key={k}><dt>{k}</dt><dd>{v}</dd></Fragment>)}</dl>
            ) : (
              <p className="small muted">Languages, experience and licence details will appear here once confirmed by Navneet.</p>
            )}
            <Link to="/plan-your-trip" className="btn btn-primary" style={{ width: '100%' }}>Plan your trip</Link>
          </aside>
        </div>
      </section>
    </>
  )
}

// ---------------- Generic content page (privacy, terms) ----------------
export function ContentPageView({ slug }: { slug: string }) {
  const page = useApi(() => api.get<ContentPage>(`/api/pages/${slug}`), [slug])
  if (page.loading) return <LoadingState />
  if (page.error || !page.data) return <div className="container"><ErrorState error={page.error} onRetry={page.reload} /></div>
  const p = page.data
  return (
    <>
      <Seo title={p.title} description={p.metaDescription ?? undefined} />
      <VintageHero compact title={p.title} lead={`Last updated ${formatDate(p.updatedAt)}`}>
        <Breadcrumbs items={[{ label: p.title }]} />
      </VintageHero>
      <section className="section">
        <div className="narrow"><RichText text={p.content} /></div>
      </section>
    </>
  )
}

// ---------------- Plan your trip ----------------
export function PlanTripPage() {
  return (
    <>
      <Seo title="Plan your trip" description="Tell Navneet Singh about your ideal journey - destinations, dates, interests and budget - and receive a personal reply." />
      <VintageHero compact eyebrow="Custom trip planner" title="Plan your journey" lead="Share as much or as little as you like. Navneet will reply personally with ideas and honest advice. Submitting this form is an enquiry, not a confirmed booking.">
        <Breadcrumbs items={[{ label: 'Plan your trip' }]} />
      </VintageHero>
      <section className="section">
        <div className="narrow">
          <EnquiryForm source="TripPlanner" variant="full" />
        </div>
      </section>
    </>
  )
}

// ---------------- Contact ----------------
export function ContactPage() {
  const site = useSite()
  const hasDirect = site.BusinessEmail || site.BusinessPhone || site.WhatsAppNumber
  return (
    <>
      <Seo title="Contact" description="Contact Navneet Singh about guided journeys in India, Nepal, Bhutan and Ladakh." />
      <VintageHero compact eyebrow="Say namaste" title="Contact Navneet" lead="Questions, ideas or a journey already taking shape - every message is answered personally.">
        <Breadcrumbs items={[{ label: 'Contact' }]} />
      </VintageHero>
      <section className="section">
        <div className="container detail-layout">
          <EnquiryForm source="Contact" variant="contact" />
          <aside className="aside-card">
            <h2 style={{ fontSize: '1.3rem' }}>Direct contact</h2>
            {hasDirect ? (
              <dl className="facts">
                {site.BusinessEmail && <><dt>Email</dt><dd><a href={`mailto:${site.BusinessEmail}`}>{site.BusinessEmail}</a></dd></>}
                {site.BusinessPhone && <><dt>Phone</dt><dd><a href={`tel:${site.BusinessPhone.replace(/\s/g, '')}`}>{site.BusinessPhone}</a></dd></>}
                {site.WhatsAppNumber && <><dt>WhatsApp</dt><dd><a href={whatsAppLink(site.WhatsAppNumber)} target="_blank" rel="noopener noreferrer">Message on WhatsApp</a></dd></>}
                {site.BusinessAddress && <><dt>Address</dt><dd>{site.BusinessAddress}</dd></>}
              </dl>
            ) : (
              <p className="small muted">Please use the form - direct contact details will be added here shortly.</p>
            )}
            <p className="small">Planning a longer journey? The <Link to="/plan-your-trip">trip planner</Link> helps Navneet prepare a more useful first reply.</p>
          </aside>
        </div>
      </section>
    </>
  )
}

// ---------------- FAQ ----------------
export function FaqPage() {
  const { data, error, loading, reload } = useApi(() => api.get<Faq[]>('/api/faqs'), [])
  const groups = new Map<string, Faq[]>()
  data?.forEach((f) => groups.set(f.topic ?? 'General', [...(groups.get(f.topic ?? 'General') ?? []), f]))
  const jsonLd = data?.length
    ? { '@context': 'https://schema.org', '@type': 'FAQPage', mainEntity: data.map((f) => ({ '@type': 'Question', name: f.question, acceptedAnswer: { '@type': 'Answer', text: f.answer } })) }
    : undefined
  return (
    <>
      <Seo title="Frequently asked questions" description="Answers to common questions about planning a guided journey with Navneet Singh." jsonLd={jsonLd} />
      <VintageHero compact eyebrow="Good to know" title="Frequently asked questions">
        <Breadcrumbs items={[{ label: 'FAQ' }]} />
      </VintageHero>
      <section className="section">
        <div className="narrow faq">
          {loading ? <LoadingState /> : error ? <ErrorState error={error} onRetry={reload} /> : groups.size === 0 ? <EmptyState title="No questions published yet" /> :
            [...groups].map(([topic, items]) => (
              <div key={topic} className="content-block">
                <h2>{topic}</h2>
                {items.map((f) => (
                  <details key={f.id}>
                    <summary>{f.question}</summary>
                    <div><RichText text={f.answer} className="" /></div>
                  </details>
                ))}
              </div>
            ))}
          <p>Still wondering about something? <Link to="/contact">Ask Navneet directly</Link>.</p>
        </div>
      </section>
    </>
  )
}

// ---------------- Reviews ----------------
export function ReviewsPage() {
  const { data, error, loading, reload } = useApi(() => api.get<Testimonial[]>('/api/testimonials'), [])
  return (
    <>
      <Seo title="Guest reviews" description="Reviews from travellers who have journeyed with Navneet Singh." />
      <VintageHero compact eyebrow="Guest book" title="Guest reviews" lead="Only genuine reviews from real guests are published here.">
        <Breadcrumbs items={[{ label: 'Reviews' }]} />
      </VintageHero>
      <section className="section">
        <div className="container">
          {loading ? <LoadingState /> : error ? <ErrorState error={error} onRetry={reload} /> : data && data.length ? (
            <div className="grid grid-3">{data.map((t) => <TestimonialCard key={t.id} t={t} />)}</div>
          ) : (
            <EmptyState title="The guest book is just opening">
              <p>Reviews from travellers will appear here once they have been shared and approved.</p>
            </EmptyState>
          )}
        </div>
      </section>
    </>
  )
}

// ---------------- Journal / gallery ----------------
export function JournalPage() {
  const [params, setParams] = useSearchParams()
  const theme = params.get('theme') ?? ''
  const items = useApi(() => api.get<GalleryItem[]>('/api/gallery', { theme }), [theme])
  const themes = useApi(() => api.get<string[]>('/api/gallery/themes'), [])
  return (
    <>
      <Seo title="Travel journal & gallery" description="Photographs and stories from journeys across India, Nepal, Bhutan and Ladakh." />
      <VintageHero compact eyebrow="From the road" title="Travel journal" lead="Photographs, notes and small stories collected along the way.">
        <Breadcrumbs items={[{ label: 'Journal' }]} />
      </VintageHero>
      <section className="section">
        <div className="container">
          {themes.data && themes.data.length > 0 && (
            <div className="filter-bar" role="group" aria-label="Filter by theme">
              <button className="pill" aria-pressed={!theme} onClick={() => setParams({})}>All</button>
              {themes.data.map((t) => (
                <button key={t} className="pill" aria-pressed={theme === t} onClick={() => setParams({ theme: t })}>{t}</button>
              ))}
            </div>
          )}
          {items.loading ? <LoadingState /> : items.error ? <ErrorState error={items.error} onRetry={items.reload} /> : items.data && items.data.length ? (
            <div className="journal-grid">{items.data.map((g) => <JournalCard key={g.id} item={g} />)}</div>
          ) : (
            <div className="split">
              <ImageFrame title="The journal" tilt />
              <EmptyState title="The first pages are being written">
                <p>Approved photographs and stories from Navneet's journeys will be added here soon.</p>
                <Link to="/travel-info" className="btn btn-outline">Read travel notes</Link>
              </EmptyState>
            </div>
          )}
        </div>
      </section>
    </>
  )
}

// ---------------- Travel info / blog ----------------
export function TravelInfoPage() {
  const [params, setParams] = useSearchParams()
  const category = params.get('category') ?? ''
  const search = params.get('q') ?? ''
  const page = Number(params.get('page') ?? '1')
  const [term, setTerm] = useState(search)
  const posts = useApi(() => api.get<PagedResult<BlogPostCard>>('/api/blog', { category, search, page, pageSize: 9 }), [category, search, page])
  const cats = useApi(() => api.get<Category[]>('/api/blog/categories'), [])

  const update = (changes: Record<string, string>) => {
    const next = new URLSearchParams(params)
    for (const [k, v] of Object.entries(changes)) v ? next.set(k, v) : next.delete(k)
    setParams(next)
  }

  return (
    <>
      <Seo title="Travel information" description="Practical articles on culture, etiquette, packing, seasons, permits, transport and responsible travel in India and the Himalaya." />
      <VintageHero compact eyebrow="Field notes" title="Travel information" lead="Practical advice to help you prepare - culture, seasons, packing and travelling responsibly.">
        <Breadcrumbs items={[{ label: 'Travel information' }]} />
      </VintageHero>
      <section className="section">
        <div className="container">
          <form className="filter-bar" role="search" onSubmit={(e) => { e.preventDefault(); update({ q: term, page: '' }) }}>
            <label htmlFor="blog-search" className="sr-only">Search articles</label>
            <input id="blog-search" type="search" placeholder="Search articles…" value={term} onChange={(e) => setTerm(e.target.value)} style={{ maxWidth: 320 }} />
            <button className="btn btn-primary btn-sm" type="submit">Search</button>
          </form>
          <div className="filter-bar" role="group" aria-label="Filter by category">
            <button className="pill" aria-pressed={!category} onClick={() => update({ category: '', page: '' })}>All topics</button>
            {cats.data?.map((c) => (
              <button key={c.id} className="pill" aria-pressed={category === c.slug} onClick={() => update({ category: c.slug, page: '' })}>{c.name}</button>
            ))}
          </div>
          {posts.loading ? <LoadingState /> : posts.error ? <ErrorState error={posts.error} onRetry={posts.reload} /> : posts.data && posts.data.items.length ? (
            <>
              <div className="grid grid-3">{posts.data.items.map((p) => <ArticleCard key={p.id} p={p} />)}</div>
              {posts.data.totalPages > 1 && (
                <nav className="pagination" aria-label="Pagination">
                  <button className="btn btn-outline btn-sm" disabled={page <= 1} onClick={() => update({ page: String(page - 1) })}>Previous</button>
                  <span>Page {page} of {posts.data.totalPages}</span>
                  <button className="btn btn-outline btn-sm" disabled={page >= posts.data.totalPages} onClick={() => update({ page: String(page + 1) })}>Next</button>
                </nav>
              )}
            </>
          ) : <EmptyState title="No articles found" />}
        </div>
      </section>
    </>
  )
}

export function ArticlePage() {
  const { slug = '' } = useParams()
  const { data: p, error, loading, reload } = useApi(() => api.get<BlogPostDetail>(`/api/blog/${slug}`), [slug])
  if (loading) return <LoadingState />
  if (error || !p) return <div className="container"><ErrorState error={error} onRetry={reload} /></div>
  const jsonLd = {
    '@context': 'https://schema.org', '@type': 'Article', headline: p.title, description: p.excerpt,
    author: { '@type': 'Person', name: p.authorName }, datePublished: p.publishedAt, dateModified: p.updatedAt,
  }
  return (
    <>
      <Seo title={p.title} description={p.metaDescription ?? p.excerpt} image={p.coverImageUrl} type="article" jsonLd={jsonLd} />
      <VintageHero compact eyebrow={p.categoryName ?? 'Travel notes'} title={p.title} lead={p.excerpt}>
        <Breadcrumbs items={[{ label: 'Travel information', to: '/travel-info' }, { label: p.title }]} />
      </VintageHero>
      <article className="section">
        <div className="narrow">
          <p className="small muted">
            By {p.authorName}
            {p.publishedAt && <> · <time dateTime={p.publishedAt}>{formatDate(p.publishedAt)}</time></>}
          </p>
          {p.coverImageUrl && <ImageFrame src={p.coverImageUrl} alt={p.coverImageAlt} ratio="16 / 9" eager />}
          <RichText text={p.content} />
          <hr style={{ border: 0, borderTop: '1px solid var(--sand-deep)', margin: '2.5rem 0' }} />
          <p>Have a question about this? <Link to="/contact">Ask Navneet</Link> or <Link to="/plan-your-trip">start planning your trip</Link>.</p>
        </div>
      </article>
    </>
  )
}

export function NotFoundPage() {
  return (
    <>
      <Seo title="Page not found" noIndex />
      <section className="section">
        <div className="narrow" style={{ textAlign: 'center' }}>
          <span className="stamp">Off the map</span>
          <h1 style={{ marginTop: '1.5rem' }}>This path isn't on our map</h1>
          <p className="lead" style={{ margin: '0 auto 2rem' }}>The page you were looking for may have moved.</p>
          <Link to="/" className="btn btn-primary">Return home</Link>
        </div>
      </section>
    </>
  )
}
