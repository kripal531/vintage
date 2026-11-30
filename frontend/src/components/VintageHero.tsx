import type { ReactNode } from 'react'
import { ImageFrame } from './ImageFrame'

interface VintageHeroProps {
  eyebrow?: string
  title: ReactNode
  lead?: ReactNode
  actions?: ReactNode
  imageUrl?: string | null
  imageAlt?: string | null
  imageTitle?: string
  stamp?: string
  compact?: boolean
  children?: ReactNode
}

export function VintageHero({ eyebrow, title, lead, actions, imageUrl, imageAlt, imageTitle, stamp, compact, children }: VintageHeroProps) {
  return (
    <section className={`hero${compact ? ' hero--compact' : ''}`}>
      <div className="container hero__inner">
        <div>
          {children}
          {eyebrow && <span className="eyebrow">{eyebrow}</span>}
          <h1 className="hero__title">{title}</h1>
          {lead && <p className="lead">{lead}</p>}
          {actions && <div className="btn-row" style={{ marginTop: '1.75rem' }}>{actions}</div>}
        </div>
        {!compact && (
          <div className="hero__art">
            <ImageFrame src={imageUrl} alt={imageAlt} title={imageTitle} ratio="5 / 4" tilt eager />
            {stamp && <span className="stamp hero__stamp">{stamp}</span>}
          </div>
        )}
      </div>
    </section>
  )
}

export function SectionHeading({ eyebrow, title, children }: { eyebrow?: string; title: string; children?: ReactNode }) {
  return (
    <div className="section-heading">
      {eyebrow && <span className="eyebrow">{eyebrow}</span>}
      <h2>{title}</h2>
      <div className="ornament" aria-hidden="true">✦</div>
      {children}
    </div>
  )
}
