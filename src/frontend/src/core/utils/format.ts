import { parseISO } from 'date-fns'

function createFormatters(locale: string) {
  const number = new Intl.NumberFormat(locale, { maximumFractionDigits: 1 })
  const percent = new Intl.NumberFormat(locale, {
    style: 'percent',
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
  })
  const change = new Intl.NumberFormat(locale, {
    style: 'percent',
    minimumFractionDigits: 1,
    maximumFractionDigits: 1,
    signDisplay: 'exceptZero',
  })
  const points = new Intl.NumberFormat(locale, {
    maximumFractionDigits: 1,
    signDisplay: 'exceptZero',
  })
  const shortDate = new Intl.DateTimeFormat(locale, {
    month: 'short', day: 'numeric', timeZone: 'UTC',
  })
  const date = new Intl.DateTimeFormat(locale, { dateStyle: 'medium', timeZone: 'UTC' })
  const dateTime = new Intl.DateTimeFormat(locale, {
    dateStyle: 'medium', timeStyle: 'short', hourCycle: 'h23',
  })

  return {
    formatNumber(value: number | null | undefined) {
      return value == null || Number.isNaN(value) ? '—' : number.format(value)
    },
    formatPercent(value: number | null | undefined) {
      return value == null || Number.isNaN(value) ? '—' : percent.format(value / 100)
    },
    formatChangePercent(value: number) {
      return Number.isFinite(value) ? change.format(value / 100) : '—'
    },
    formatPercentagePointChange(value: number) {
      return points.format(value)
    },
    formatShortDate(value: string) {
      return shortDate.format(new Date(value))
    },
    formatCalendarDate(value: string) {
      return date.format(new Date(value))
    },
    formatDateTime(value: string | null | undefined) {
      return value ? dateTime.format(parseISO(value)) : '—'
    },
  }
}

const formatters = { en: createFormatters('en'), ru: createFormatters('ru') }

export function getFormatters(language: string | undefined) {
  return language === 'ru' ? formatters.ru : formatters.en
}

export function calculateChangePercent(current: number, previous: number): number | null {
  if (previous === 0) {
    return current === 0 ? 0 : null
  }
  return ((current - previous) / previous) * 100
}

export function successRate(successCount: number, errorCount: number): number {
  const total = successCount + errorCount
  return total <= 0 ? 0 : (successCount * 100) / total
}
