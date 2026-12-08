export type PeriodPreset = '7d' | '30d' | '90d' | 'custom'

export interface DateRangeUtc {
  fromUtc: string
  toUtc: string
}

const millisecondsPerDay = 86_400_000

/** Inclusive UTC calendar-day range ending today (UTC). */
export function presetRange(preset: Exclude<PeriodPreset, 'custom'>, now = new Date()): DateRangeUtc {
  const days = preset === '7d' ? 7 : preset === '30d' ? 30 : 90
  const toUtc = toIsoDate(now)
  const from = Date.parse(toUtc) - (days - 1) * millisecondsPerDay
  return { fromUtc: toIsoDate(new Date(from)), toUtc }
}

export function isValidRange(range: DateRangeUtc): boolean {
  return isIsoDate(range.fromUtc) && isIsoDate(range.toUtc) && range.fromUtc <= range.toUtc
}

function isIsoDate(value: string): boolean {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(value) || value.startsWith('0000-')) return false
  const date = new Date(value)
  return Number.isFinite(date.getTime()) && toIsoDate(date) === value
}

/** Previous period of equal length immediately before the selected range. */
export function previousRange(range: DateRangeUtc): DateRangeUtc | undefined {
  const from = Date.parse(range.fromUtc)
  const to = Date.parse(range.toUtc)
  const previousFrom = from - (to - from + millisecondsPerDay)
  if (previousFrom < Date.parse('0001-01-01')) return undefined

  return {
    fromUtc: toIsoDate(new Date(previousFrom)),
    toUtc: toIsoDate(new Date(from - millisecondsPerDay)),
  }
}

function toIsoDate(date: Date): string {
  return date.toISOString().slice(0, 10)
}

export function periodLabel(preset: PeriodPreset, range: DateRangeUtc): string {
  if (preset === '7d') return 'Last 7 days'
  if (preset === '30d') return 'Last 30 days'
  if (preset === '90d') return 'Last 90 days'
  return range.fromUtc === range.toUtc ? range.fromUtc : `${range.fromUtc} → ${range.toUtc}`
}
