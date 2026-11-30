import type { ReactNode } from 'react'
import { assetUrl } from '../api/client'
import type { PublishStatus } from '../api/types'
import { activityLevels, availabilityLabel, availabilityStatuses } from '../api/types'
import { formatDate } from '../utils/format'

export type FieldType = 'text' | 'textarea' | 'longtext' | 'number' | 'checkbox' | 'select' | 'lines' | 'image' | 'itinerary' | 'lookup'

export interface FieldDef {
  name: string
  label: string
  type: FieldType
  required?: boolean
  options?: { value: string; label: string }[]
  lookup?: string
  help?: string
  maxLength?: number
  full?: boolean
  section?: string
}

type Row = Record<string, unknown>

export interface ResourceDef {
  key: string
  title: string
  singular: string
  endpoint: string
  paged: boolean
  hasStatus?: boolean
  canDelete?: boolean
  canCreate?: boolean
  columns: { label: string; render: (r: Row) => ReactNode }[]
  fields: FieldDef[]
  defaults: Row
  publicUrl?: (r: Row) => string | null
}

const statusOptions = [
  { value: 'Draft', label: 'Draft (hidden)' },
  { value: 'Published', label: 'Published' },
]

export const StatusPill = ({ s }: { s: unknown }) => (
  <span className={`badge ${(s as PublishStatus) === 'Published' ? 'badge--green' : 'badge--amber'}`}>{String(s)}</span>
)
const yes = (v: unknown, t = 'Yes', f = '-') => (v ? t : f)

const destinationLookup = '/api/admin/destinations/lookup'
const tourLookup = '/api/admin/tours/lookup'

export const resources: Record<string, ResourceDef> = {
  destinations: {
    key: 'destinations', title: 'Destinations', singular: 'destination', endpoint: '/api/admin/destinations',
    paged: true, hasStatus: true, canDelete: true, canCreate: true,
    publicUrl: (r) => (r.status === 'Published' ? `/destinations/${r.slug}` : null),
    columns: [
      { label: 'Name', render: (r) => <strong>{String(r.name)}</strong> },
      { label: 'Country', render: (r) => String(r.country) },
      { label: 'Status', render: (r) => <StatusPill s={r.status} /> },
      { label: 'Featured', render: (r) => yes(r.isFeatured) },
      { label: 'Verify', render: (r) => (r.needsVerification ? <span className="badge badge--red">Needs check</span> : 'OK') },
      { label: 'Updated', render: (r) => formatDate(r.updatedAt as string) },
    ],
    defaults: { status: 'Draft', needsVerification: true, highlights: [], sortOrder: 0, isFeatured: false },
    fields: [
      { section: 'Basics', name: 'name', label: 'Name', type: 'text', required: true, maxLength: 120 },
      { name: 'slug', label: 'URL slug', type: 'text', maxLength: 140, help: 'Leave empty to generate from the name, e.g. "ladakh".' },
      { name: 'country', label: 'Country', type: 'text', required: true, maxLength: 80 },
      { name: 'region', label: 'Region', type: 'text', maxLength: 120 },
      { name: 'tagline', label: 'Tagline', type: 'text', maxLength: 200, full: true },
      { name: 'summary', label: 'Summary (cards & SEO description)', type: 'textarea', required: true, maxLength: 600, full: true },
      { section: 'Content', name: 'overview', label: 'Overview', type: 'longtext', full: true },
      { name: 'highlights', label: 'Highlights (one per line)', type: 'lines', full: true },
      { name: 'bestTimeToVisit', label: 'Best time to visit', type: 'textarea', full: true },
      { name: 'culture', label: 'Culture & etiquette', type: 'longtext', full: true },
      { name: 'suggestedDuration', label: 'Suggested duration', type: 'text', maxLength: 120 },
      { name: 'travelNotes', label: 'Travel notes (visas, permits, altitude…)', type: 'longtext', full: true },
      { section: 'Verification', name: 'needsVerification', label: 'Practical details still need verification (shows a notice to visitors)', type: 'checkbox', full: true },
      { name: 'verificationNotes', label: 'Internal verification notes', type: 'textarea', maxLength: 600, full: true },
      { section: 'Image', name: 'heroImageUrl', label: 'Hero image', type: 'image', full: true },
      { name: 'heroImageAlt', label: 'Hero image alt text', type: 'text', maxLength: 250, full: true, help: 'Describe the photo for screen-reader users.' },
      { section: 'Publishing', name: 'status', label: 'Status', type: 'select', options: statusOptions },
      { name: 'sortOrder', label: 'Sort order', type: 'number' },
      { name: 'isFeatured', label: 'Feature on home page', type: 'checkbox' },
    ],
  },

  tours: {
    key: 'tours', title: 'Tours & experiences', singular: 'tour', endpoint: '/api/admin/tours',
    paged: true, hasStatus: true, canDelete: true, canCreate: true,
    publicUrl: (r) => (r.status === 'Published' ? `/tours/${r.slug}` : null),
    columns: [
      { label: 'Title', render: (r) => <strong>{String(r.title)}</strong> },
      { label: 'Days', render: (r) => String(r.durationDays) },
      { label: 'Destination', render: (r) => String(r.destinationName ?? '-') },
      { label: 'Category', render: (r) => String(r.categoryName ?? '-') },
      { label: 'Status', render: (r) => <StatusPill s={r.status} /> },
      { label: 'Updated', render: (r) => formatDate(r.updatedAt as string) },
    ],
    defaults: {
      status: 'Draft', durationDays: 7, activityLevel: 'Moderate', availability: 'OnRequest',
      highlights: [], included: [], excluded: [], itinerary: [], sortOrder: 0, isFeatured: false,
    },
    fields: [
      { section: 'Basics', name: 'title', label: 'Title', type: 'text', required: true, maxLength: 160, full: true },
      { name: 'slug', label: 'URL slug', type: 'text', maxLength: 180, help: 'Leave empty to generate from the title.' },
      { name: 'durationDays', label: 'Duration (days)', type: 'number', required: true },
      { name: 'destinationId', label: 'Main destination', type: 'lookup', lookup: destinationLookup },
      { name: 'categoryId', label: 'Experience type', type: 'lookup', lookup: '/api/admin/categories/tours' },
      { name: 'route', label: 'Route', type: 'text', maxLength: 300, full: true, help: 'e.g. Delhi - Agra - Jaipur' },
      { name: 'summary', label: 'Summary (cards & SEO description)', type: 'textarea', required: true, maxLength: 600, full: true },
      { name: 'description', label: 'Description', type: 'longtext', full: true },
      { section: 'Details', name: 'highlights', label: 'Highlights (one per line)', type: 'lines', full: true },
      { name: 'included', label: 'Included (one per line)', type: 'lines' },
      { name: 'excluded', label: 'Not included (one per line)', type: 'lines' },
      { name: 'accommodationNotes', label: 'Accommodation notes', type: 'textarea', full: true },
      { name: 'activityLevel', label: 'Activity level', type: 'select', options: activityLevels.map((a) => ({ value: a, label: a })) },
      { name: 'availability', label: 'Availability', type: 'select', options: availabilityStatuses.map((a) => ({ value: a, label: availabilityLabel[a] })) },
      { section: 'Price (optional)', name: 'priceFrom', label: 'Price from', type: 'number', help: 'Leave empty to show "Price on request".' },
      { name: 'priceCurrency', label: 'Currency (ISO code)', type: 'text', maxLength: 3, help: 'e.g. USD, EUR, INR' },
      { name: 'priceNote', label: 'Price note', type: 'text', maxLength: 200, full: true },
      { section: 'Itinerary', name: 'itinerary', label: 'Day-by-day itinerary', type: 'itinerary', full: true },
      { section: 'Image', name: 'heroImageUrl', label: 'Hero image', type: 'image', full: true },
      { name: 'heroImageAlt', label: 'Hero image alt text', type: 'text', maxLength: 250, full: true },
      { section: 'Publishing', name: 'status', label: 'Status', type: 'select', options: statusOptions },
      { name: 'sortOrder', label: 'Sort order', type: 'number' },
      { name: 'isFeatured', label: 'Feature on home page', type: 'checkbox' },
    ],
  },

  blog: {
    key: 'blog', title: 'Blog / travel information', singular: 'article', endpoint: '/api/admin/blog',
    paged: true, hasStatus: true, canDelete: true, canCreate: true,
    publicUrl: (r) => (r.status === 'Published' ? `/travel-info/${r.slug}` : null),
    columns: [
      { label: 'Title', render: (r) => <strong>{String(r.title)}</strong> },
      { label: 'Category', render: (r) => String(r.categoryName ?? '-') },
      { label: 'Status', render: (r) => <StatusPill s={r.status} /> },
      { label: 'Published', render: (r) => formatDate(r.publishedAt as string) || '-' },
      { label: 'Updated', render: (r) => formatDate(r.updatedAt as string) },
    ],
    defaults: { status: 'Draft', authorName: 'Navneet Singh' },
    fields: [
      { name: 'title', label: 'Title', type: 'text', required: true, maxLength: 200, full: true },
      { name: 'slug', label: 'URL slug', type: 'text', maxLength: 220, help: 'Leave empty to generate from the title.' },
      { name: 'categoryId', label: 'Category', type: 'lookup', lookup: '/api/admin/categories/blog' },
      { name: 'excerpt', label: 'Excerpt', type: 'textarea', required: true, maxLength: 600, full: true },
      { name: 'content', label: 'Content', type: 'longtext', required: true, full: true },
      { name: 'metaDescription', label: 'SEO meta description', type: 'text', maxLength: 300, full: true },
      { name: 'coverImageUrl', label: 'Cover image', type: 'image', full: true },
      { name: 'coverImageAlt', label: 'Cover image alt text', type: 'text', maxLength: 250, full: true },
      { name: 'authorName', label: 'Author', type: 'text', maxLength: 120 },
      { name: 'status', label: 'Status', type: 'select', options: statusOptions },
    ],
  },

  faqs: {
    key: 'faqs', title: 'FAQs', singular: 'FAQ', endpoint: '/api/admin/faqs', paged: false, canDelete: true, canCreate: true,
    columns: [
      { label: 'Question', render: (r) => <strong>{String(r.question)}</strong> },
      { label: 'Topic', render: (r) => String(r.topic ?? '-') },
      { label: 'Destination', render: (r) => String(r.destinationName ?? 'General') },
      { label: 'Published', render: (r) => (r.isPublished ? <span className="badge badge--green">Yes</span> : <span className="badge badge--amber">No</span>) },
    ],
    defaults: { isPublished: false, sortOrder: 0 },
    fields: [
      { name: 'question', label: 'Question', type: 'text', required: true, maxLength: 300, full: true },
      { name: 'answer', label: 'Answer', type: 'longtext', required: true, full: true },
      { name: 'topic', label: 'Topic', type: 'text', maxLength: 80, help: 'Groups questions on the FAQ page, e.g. "Planning".' },
      { name: 'destinationId', label: 'Show on destination page', type: 'lookup', lookup: destinationLookup, help: 'Leave empty for the general FAQ page.' },
      { name: 'sortOrder', label: 'Sort order', type: 'number' },
      { name: 'isPublished', label: 'Published', type: 'checkbox' },
    ],
  },

  testimonials: {
    key: 'testimonials', title: 'Guest reviews', singular: 'review', endpoint: '/api/admin/testimonials', paged: false, canDelete: true, canCreate: true,
    columns: [
      { label: 'Guest', render: (r) => <strong>{String(r.guestName)}</strong> },
      { label: 'Trip', render: (r) => String(r.tripName ?? '-') },
      { label: 'Verified', render: (r) => (r.isVerified ? <span className="badge badge--green">Verified</span> : <span className="badge badge--red">Unverified</span>) },
      { label: 'Published', render: (r) => yes(r.isPublished) },
    ],
    defaults: { isVerified: false, isPublished: false, sortOrder: 0 },
    fields: [
      { name: 'guestName', label: 'Guest name (as they agreed to be shown)', type: 'text', required: true, maxLength: 120 },
      { name: 'guestCountry', label: 'Country', type: 'text', maxLength: 80 },
      { name: 'tripName', label: 'Trip', type: 'text', maxLength: 160 },
      { name: 'travelDate', label: 'When they travelled', type: 'text', maxLength: 40, help: 'e.g. "October 2025"' },
      { name: 'content', label: 'Review text', type: 'textarea', required: true, maxLength: 2000, full: true },
      { name: 'rating', label: 'Rating (1-5, optional)', type: 'number' },
      { name: 'sortOrder', label: 'Sort order', type: 'number' },
      { name: 'isVerified', label: 'I confirm this review is genuine and the guest agreed to its publication', type: 'checkbox', full: true },
      { name: 'isPublished', label: 'Published (requires verification)', type: 'checkbox', full: true },
    ],
  },

  gallery: {
    key: 'gallery', title: 'Gallery & travel journal', singular: 'photo', endpoint: '/api/admin/gallery', paged: false, canDelete: true, canCreate: true,
    columns: [
      { label: 'Photo', render: (r) => <ImageThumb url={r.imageUrl as string} alt={r.altText as string} /> },
      { label: 'Title', render: (r) => String(r.title ?? '-') },
      { label: 'Theme', render: (r) => String(r.theme ?? '-') },
      { label: 'Linked to', render: (r) => String(r.tourTitle ?? r.destinationName ?? '-') },
      { label: 'Published', render: (r) => yes(r.isPublished) },
    ],
    defaults: { isPublished: false, sortOrder: 0 },
    fields: [
      { name: 'imageUrl', label: 'Image', type: 'image', required: true, full: true },
      { name: 'altText', label: 'Alt text (describe the photo)', type: 'text', required: true, maxLength: 250, full: true },
      { name: 'title', label: 'Title', type: 'text', maxLength: 160 },
      { name: 'theme', label: 'Theme', type: 'text', maxLength: 80, help: 'e.g. Festivals, Mountains, People' },
      { name: 'caption', label: 'Caption', type: 'text', maxLength: 500, full: true },
      { name: 'story', label: 'Story / journal entry', type: 'longtext', full: true },
      { name: 'destinationId', label: 'Destination', type: 'lookup', lookup: destinationLookup },
      { name: 'tourId', label: 'Tour', type: 'lookup', lookup: tourLookup },
      { name: 'sortOrder', label: 'Sort order', type: 'number' },
      { name: 'isPublished', label: 'Published', type: 'checkbox' },
    ],
  },

  pages: {
    key: 'pages', title: 'Pages & policies', singular: 'page', endpoint: '/api/admin/pages', paged: false, canCreate: true,
    publicUrl: (r) => `/${r.slug}`,
    columns: [
      { label: 'Title', render: (r) => <strong>{String(r.title)}</strong> },
      { label: 'Slug', render: (r) => `/${r.slug}` },
      { label: 'Review', render: (r) => (r.needsOwnerReview ? <span className="badge badge--red">Needs owner review</span> : <span className="badge badge--green">Reviewed</span>) },
      { label: 'Updated', render: (r) => formatDate(r.updatedAt as string) },
    ],
    defaults: { needsOwnerReview: true },
    fields: [
      { name: 'title', label: 'Title', type: 'text', required: true, maxLength: 160, full: true },
      { name: 'slug', label: 'Slug', type: 'text', maxLength: 100, help: 'about, privacy and terms are linked from the site.' },
      { name: 'metaDescription', label: 'SEO meta description', type: 'text', maxLength: 300, full: true },
      { name: 'content', label: 'Content', type: 'longtext', required: true, full: true },
      { name: 'needsOwnerReview', label: 'Still needs owner / legal review', type: 'checkbox', full: true },
    ],
  },
}

export function ImageThumb({ url, alt }: { url?: string | null; alt?: string }) {
  const src = assetUrl(url)
  return src ? <img src={src} alt={alt ?? ''} className="thumb" loading="lazy" /> : <span className="muted small">No image</span>
}
