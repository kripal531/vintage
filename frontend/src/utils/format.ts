export function formatPrice(amount: number | null | undefined, currency: string | null | undefined): string {
  if (amount == null) return 'Price on request'
  try {
    return 'From ' + new Intl.NumberFormat('en', { style: 'currency', currency: currency || 'USD', maximumFractionDigits: 0 }).format(amount)
  } catch {
    return `From ${amount} ${currency ?? ''}`.trim()
  }
}

export function formatDate(iso: string | null | undefined, withTime = false): string {
  if (!iso) return ''
  const d = new Date(iso.length === 10 ? iso + 'T00:00:00' : iso)
  return new Intl.DateTimeFormat('en-GB', {
    day: 'numeric',
    month: 'short',
    year: 'numeric',
    ...(withTime ? { hour: '2-digit', minute: '2-digit' } : {}),
  }).format(d)
}

/** Digits only, suitable for https://wa.me/<number> links. */
export const whatsAppLink = (num: string) => `https://wa.me/${num.replace(/\D/g, '')}`

export const humanize = (s: string) => s.replace(/([a-z])([A-Z])/g, '$1 $2')
