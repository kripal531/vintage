import { useLocation } from 'react-router-dom'
import { SITE_URL, assetUrl } from '../api/client'

interface SeoProps {
  title?: string
  description?: string
  image?: string | null
  type?: 'website' | 'article'
  noIndex?: boolean
  jsonLd?: object
}

const DEFAULT_TITLE = 'Navneet Singh | Personally Guided Journeys in India, Nepal, Bhutan & Ladakh'
const DEFAULT_DESC =
  'Personally guided, small-group and private journeys across India, Nepal, Bhutan and Ladakh with local guide Navneet Singh.'

/** Page-specific <title>, meta description, canonical and Open Graph tags (hoisted to <head> by React 19). */
export function Seo({ title, description, image, type = 'website', noIndex, jsonLd }: SeoProps) {
  const { pathname } = useLocation()
  const fullTitle = title ? `${title} | Navneet Singh` : DEFAULT_TITLE
  const desc = description ?? DEFAULT_DESC
  const url = SITE_URL + pathname
  const img = assetUrl(image)
  return (
    <>
      <title>{fullTitle}</title>
      <meta name="description" content={desc} />
      <link rel="canonical" href={url} />
      {noIndex && <meta name="robots" content="noindex, nofollow" />}
      <meta property="og:site_name" content="Navneet Singh" />
      <meta property="og:title" content={fullTitle} />
      <meta property="og:description" content={desc} />
      <meta property="og:type" content={type} />
      <meta property="og:url" content={url} />
      {img && <meta property="og:image" content={img} />}
      <meta name="twitter:card" content={img ? 'summary_large_image' : 'summary'} />
      {jsonLd && <script type="application/ld+json">{JSON.stringify(jsonLd)}</script>}
    </>
  )
}
