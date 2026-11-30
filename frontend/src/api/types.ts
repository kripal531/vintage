// Types mirroring the ASP.NET Core API DTOs (enums are serialised as strings).

export type PublishStatus = 'Draft' | 'Published'
export type ActivityLevel = 'Easy' | 'Moderate' | 'Challenging' | 'Strenuous'
export type AvailabilityStatus = 'OnRequest' | 'Available' | 'Limited' | 'Seasonal' | 'Unavailable'
export type EnquiryStatus = 'New' | 'Contacted' | 'Planning' | 'Quoted' | 'Won' | 'Closed'
export type EnquirySource = 'Contact' | 'TripPlanner' | 'Tour' | 'Destination'

export const enquiryStatuses: EnquiryStatus[] = ['New', 'Contacted', 'Planning', 'Quoted', 'Won', 'Closed']
export const activityLevels: ActivityLevel[] = ['Easy', 'Moderate', 'Challenging', 'Strenuous']
export const availabilityStatuses: AvailabilityStatus[] = ['OnRequest', 'Available', 'Limited', 'Seasonal', 'Unavailable']

export const availabilityLabel: Record<AvailabilityStatus, string> = {
  OnRequest: 'Dates on request',
  Available: 'Available',
  Limited: 'Limited availability',
  Seasonal: 'Seasonal',
  Unavailable: 'Currently unavailable',
}

export interface PagedResult<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}

export interface GalleryItem {
  id: number
  title: string | null
  imageUrl: string
  altText: string
  caption: string | null
  story: string | null
  theme: string | null
  destinationId: number | null
  destinationName: string | null
  destinationSlug: string | null
  tourId: number | null
  tourTitle: string | null
  tourSlug: string | null
  isPublished: boolean
  sortOrder: number
}

export interface Faq {
  id: number
  question: string
  answer: string
  topic: string | null
  destinationId: number | null
  destinationName: string | null
  isPublished: boolean
  sortOrder: number
}

export interface DestinationCard {
  id: number
  name: string
  slug: string
  country: string
  region: string | null
  tagline: string | null
  summary: string
  suggestedDuration: string | null
  heroImageUrl: string | null
  heroImageAlt: string | null
  isFeatured: boolean
  tourCount: number
}

export interface DestinationDetail {
  id: number
  name: string
  slug: string
  country: string
  region: string | null
  tagline: string | null
  summary: string
  overview: string | null
  bestTimeToVisit: string | null
  highlights: string[]
  culture: string | null
  suggestedDuration: string | null
  travelNotes: string | null
  needsVerification: boolean
  verificationNotes: string | null
  heroImageUrl: string | null
  heroImageAlt: string | null
  isFeatured: boolean
  sortOrder: number
  status: PublishStatus
  createdAt: string
  updatedAt: string
  gallery: GalleryItem[]
  faqs: Faq[]
  tours: TourCard[]
}

export interface TourCard {
  id: number
  title: string
  slug: string
  summary: string
  durationDays: number
  route: string | null
  activityLevel: ActivityLevel
  priceFrom: number | null
  priceCurrency: string | null
  availability: AvailabilityStatus
  heroImageUrl: string | null
  heroImageAlt: string | null
  isFeatured: boolean
  destinationName: string | null
  destinationSlug: string | null
  categoryName: string | null
  categorySlug: string | null
}

export interface ItineraryDay {
  dayNumber: number
  title: string
  description: string | null
  overnight: string | null
  meals: string | null
}

export interface TourDetail {
  id: number
  title: string
  slug: string
  summary: string
  description: string | null
  durationDays: number
  route: string | null
  highlights: string[]
  included: string[]
  excluded: string[]
  accommodationNotes: string | null
  activityLevel: ActivityLevel
  priceFrom: number | null
  priceCurrency: string | null
  priceNote: string | null
  availability: AvailabilityStatus
  heroImageUrl: string | null
  heroImageAlt: string | null
  isFeatured: boolean
  sortOrder: number
  status: PublishStatus
  destinationId: number | null
  destinationName: string | null
  destinationSlug: string | null
  categoryId: number | null
  categoryName: string | null
  categorySlug: string | null
  itinerary: ItineraryDay[]
  gallery: GalleryItem[]
}

export interface Category {
  id: number
  name: string
  slug: string
  description: string | null
  sortOrder: number
  itemCount: number
}

export interface Testimonial {
  id: number
  guestName: string
  guestCountry: string | null
  tripName: string | null
  travelDate: string | null
  content: string
  rating: number | null
  isVerified: boolean
  isPublished: boolean
  sortOrder: number
  updatedAt: string
}

export interface BlogPostCard {
  id: number
  title: string
  slug: string
  excerpt: string
  coverImageUrl: string | null
  coverImageAlt: string | null
  authorName: string
  categoryName: string | null
  categorySlug: string | null
  publishedAt: string | null
}

export interface BlogPostDetail extends BlogPostCard {
  content: string
  metaDescription: string | null
  categoryId: number | null
  status: PublishStatus
  createdAt: string
  updatedAt: string
}

export interface ContentPage {
  id: number
  slug: string
  title: string
  content: string
  metaDescription: string | null
  needsOwnerReview: boolean
  updatedAt: string
}

export interface EnquiryCreate {
  name: string
  email: string
  country: string
  phone?: string
  phoneIsWhatsApp: boolean
  destinationId?: number | null
  tourId?: number | null
  preferredDestinations?: string
  preferredStartDate?: string | null
  preferredEndDate?: string | null
  flexibleDates: boolean
  travellers: number
  durationDays?: number | null
  interests: string[]
  budgetRange?: string
  accommodationPreference?: string
  message?: string
  consentGiven: boolean
  source: EnquirySource
  website?: string
}

export interface EnquiryConfirmation {
  reference: string
  receivedAt: string
  message: string
}

export interface EnquiryListItem {
  id: number
  reference: string
  name: string
  email: string
  country: string
  destinationName: string | null
  tourTitle: string | null
  preferredDestinations: string | null
  preferredStartDate: string | null
  travellers: number
  source: EnquirySource
  status: EnquiryStatus
  followUpDate: string | null
  createdAt: string
}

export interface EnquiryNote {
  id: number
  content: string
  authorEmail: string
  createdAt: string
}

export interface EnquiryDetail {
  id: number
  reference: string
  name: string
  email: string
  country: string
  phone: string | null
  phoneIsWhatsApp: boolean
  destinationName: string | null
  tourTitle: string | null
  preferredDestinations: string | null
  preferredStartDate: string | null
  preferredEndDate: string | null
  flexibleDates: boolean
  travellers: number
  durationDays: number | null
  interests: string[]
  budgetRange: string | null
  accommodationPreference: string | null
  message: string | null
  consentGiven: boolean
  consentAt: string
  source: EnquirySource
  status: EnquiryStatus
  followUpDate: string | null
  createdAt: string
  updatedAt: string
  notes: EnquiryNote[]
}

export interface Dashboard {
  enquiriesByStatus: Record<EnquiryStatus, number>
  enquiriesLast7Days: number
  followUpsDue: number
  publishedDestinations: number
  draftDestinations: number
  publishedTours: number
  draftTours: number
  publishedPosts: number
  testimonialsAwaitingReview: number
  pagesNeedingReview: number
  destinationsNeedingVerification: number
  recentEnquiries: EnquiryListItem[]
}

export interface SiteSetting {
  key: string
  value: string | null
  label: string
  group: string
  isPublic: boolean
  sortOrder: number
}

export interface Lookup {
  id: number
  name: string
}

export interface AuthToken {
  token: string
  expiresAt: string
  email: string
  displayName: string | null
  roles: string[]
}

export type SiteSettings = Record<string, string>
