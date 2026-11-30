import { assetUrl } from '../api/client'

/** Original line-art mountain range used for illustrated placeholders. */
export function Mountains({ className = 'mountains' }: { className?: string }) {
  return (
    <svg className={className} viewBox="0 0 400 160" preserveAspectRatio="none" aria-hidden="true">
      <path d="M0 160 L0 95 L55 45 L90 80 L140 20 L190 85 L230 55 L290 110 L330 70 L400 115 L400 160 Z" fill="#7d6a45" opacity=".55" />
      <path d="M140 20 L158 44 L148 42 L140 52 L131 41 L122 45 Z" fill="#f4ecdd" opacity=".85" />
      <path d="M55 45 L68 57 L58 56 L50 62 Z" fill="#f4ecdd" opacity=".7" />
      <path d="M0 160 L0 125 L60 95 L120 125 L180 90 L250 130 L310 100 L400 135 L400 160 Z" fill="#4f5d44" opacity=".85" />
      <path d="M0 160 L0 145 L80 128 L160 150 L240 132 L320 148 L400 138 L400 160 Z" fill="#2f4a3a" />
    </svg>
  )
}

interface ImageFrameProps {
  src?: string | null
  alt?: string | null
  title?: string
  ratio?: string
  tilt?: boolean
  caption?: string | null
  eager?: boolean
  sizes?: string
}

/**
 * Archival photo frame. When no approved photograph exists yet, renders an illustrated postcard
 * placeholder rather than a stock or misleading image.
 */
export function ImageFrame({ src, alt, title, ratio = '4 / 3', tilt, caption, eager, sizes }: ImageFrameProps) {
  const url = assetUrl(src)
  return (
    <figure className={`photo-frame${tilt ? ' photo-frame--tilt' : ''}`} style={{ margin: 0, ['--ratio' as string]: ratio }}>
      {url ? (
        <img
          src={url}
          alt={alt ?? ''}
          loading={eager ? 'eager' : 'lazy'}
          decoding="async"
          sizes={sizes}
          fetchPriority={eager ? 'high' : undefined}
        />
      ) : (
        <div className="placeholder-art" role="img" aria-label={`Illustrated placeholder for ${title ?? 'this journey'} - photograph to be supplied`}>
          {title && <span className="placeholder-art__title">{title}</span>}
          <Mountains />
          <span className="placeholder-art__label">Photograph to be supplied</span>
        </div>
      )}
      {caption && <figcaption>{caption}</figcaption>}
    </figure>
  )
}
