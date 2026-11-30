// Centralised API client: base URL from env, JSON handling, auth header and normalised errors.

export const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/$/, '')
export const SITE_URL = (import.meta.env.VITE_SITE_URL ?? window.location.origin).replace(/\/$/, '')

const TOKEN_KEY = 'ns_admin_token'

export const tokenStore = {
  get: () => sessionStorage.getItem(TOKEN_KEY),
  set: (t: string) => sessionStorage.setItem(TOKEN_KEY, t),
  clear: () => sessionStorage.removeItem(TOKEN_KEY),
}

export class ApiError extends Error {
  status: number
  fieldErrors: Record<string, string[]>

  constructor(status: number, message: string, fieldErrors: Record<string, string[]> = {}) {
    super(message)
    this.status = status
    this.fieldErrors = fieldErrors
  }

  /** First error for a field, matching camelCase or PascalCase keys from the server. */
  field(name: string): string | undefined {
    const key = Object.keys(this.fieldErrors).find((k) => k.toLowerCase() === name.toLowerCase())
    return key ? this.fieldErrors[key]?.[0] : undefined
  }
}

let onUnauthorized: (() => void) | null = null
export const setUnauthorizedHandler = (fn: () => void) => {
  onUnauthorized = fn
}

type Query = Record<string, string | number | boolean | null | undefined>

function buildUrl(path: string, query?: Query) {
  const url = new URL(API_BASE_URL + path, window.location.origin)
  if (query)
    for (const [k, v] of Object.entries(query))
      if (v !== undefined && v !== null && v !== '') url.searchParams.set(k, String(v))
  return url.toString()
}

async function request<T>(method: string, path: string, body?: unknown, query?: Query): Promise<T> {
  const headers: Record<string, string> = { Accept: 'application/json' }
  const token = tokenStore.get()
  if (token) headers.Authorization = `Bearer ${token}`
  const isForm = body instanceof FormData
  if (body !== undefined && !isForm) headers['Content-Type'] = 'application/json'

  let res: Response
  try {
    res = await fetch(buildUrl(path, query), {
      method,
      headers,
      body: body === undefined ? undefined : isForm ? body : JSON.stringify(body),
    })
  } catch {
    throw new ApiError(0, 'We could not reach the server. Please check your connection and try again.')
  }

  if (res.status === 204 || res.status === 202) return undefined as T
  const data = res.headers.get('content-type')?.includes('json') ? await res.json().catch(() => null) : null

  if (!res.ok) {
    if (res.status === 401 && token) onUnauthorized?.()
    const message =
      data?.title ??
      (res.status === 429
        ? 'Too many requests - please wait a few minutes and try again.'
        : res.status === 404
          ? 'Not found.'
          : 'Something went wrong. Please try again.')
    throw new ApiError(res.status, message, data?.errors ?? {})
  }
  return data as T
}

export const api = {
  get: <T>(path: string, query?: Query) => request<T>('GET', path, undefined, query),
  post: <T>(path: string, body?: unknown) => request<T>('POST', path, body),
  put: <T>(path: string, body?: unknown) => request<T>('PUT', path, body),
  del: (path: string) => request<void>('DELETE', path),
}

/** Uploaded images are stored as API-relative paths (/uploads/...); external URLs are used as-is. */
export function assetUrl(url: string | null | undefined): string | null {
  if (!url) return null
  return url.startsWith('/') ? API_BASE_URL + url : url
}
