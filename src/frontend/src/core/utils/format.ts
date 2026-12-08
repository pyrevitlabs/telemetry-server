import { format, parseISO } from 'date-fns'

export function formatNumber(value: number | null | undefined): string {
  if (value == null || Number.isNaN(value)) {
    return '—'
  }
  return new Intl.NumberFormat(undefined, { maximumFractionDigits: 1 }).format(value)
}

export function formatPercent(value: number | null | undefined, digits = 1): string {
  if (value == null || Number.isNaN(value)) {
    return '—'
  }
  return `${value.toFixed(digits)}%`
}

export function formatChangePercent(value: number | null | undefined): string {
  if (value == null || Number.isNaN(value) || !Number.isFinite(value)) {
    return '—'
  }
  const sign = value > 0 ? '+' : ''
  return `${sign}${value.toFixed(1)}%`
}

export function calculateChangePercent(current: number, previous: number): number | null {
  if (previous === 0) {
    return current === 0 ? 0 : null
  }
  return ((current - previous) / previous) * 100
}

export function formatDateUtc(value: string | Date | null | undefined, pattern = 'dd MMM'): string {
  if (!value) {
    return '—'
  }
  const date = typeof value === 'string' ? parseISO(value) : value
  return format(date, pattern)
}

export function formatDateTimeUtc(value: string | Date | null | undefined): string {
  return formatDateUtc(value, 'dd MMM yyyy HH:mm')
}

export function successRate(successCount: number, errorCount: number): number {
  const total = successCount + errorCount
  return total <= 0 ? 0 : (successCount * 100) / total
}
