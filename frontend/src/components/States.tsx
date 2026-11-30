import type { ReactNode } from 'react'
import type { ApiError } from '../api/client'

export function LoadingState({ label = 'Loading…' }: { label?: string }) {
  return (
    <div className="state" role="status" aria-live="polite">
      <div className="spinner" aria-hidden="true" />
      <p>{label}</p>
    </div>
  )
}

export function ErrorState({ error, onRetry }: { error?: ApiError | Error; onRetry?: () => void }) {
  const notFound = (error as ApiError | undefined)?.status === 404
  return (
    <div className="state" role="alert">
      <span className="stamp" style={{ marginBottom: '1rem' }}>
        {notFound ? 'Not found' : 'Detour ahead'}
      </span>
      <h2>{notFound ? 'We could not find that page' : 'Something went wrong'}</h2>
      <p>{notFound ? 'It may have moved, or is not published yet.' : error?.message}</p>
      {onRetry && !notFound && (
        <button className="btn btn-outline" onClick={onRetry}>
          Try again
        </button>
      )}
    </div>
  )
}

export function EmptyState({ title, children }: { title: string; children?: ReactNode }) {
  return (
    <div className="state">
      <h3>{title}</h3>
      {children}
    </div>
  )
}
