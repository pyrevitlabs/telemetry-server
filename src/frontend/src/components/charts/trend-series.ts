import type { StatisticsTrend } from '@/core/types/statistics'
import type { DateRangeUtc } from '@/core/utils/date-range'

const dayMs = 86_400_000

function utcDay(date: string): number {
  return Date.parse(date.slice(0, 10)) / dayMs
}

export function trendDate(day: number): string {
  return new Date(day * dayMs).toISOString().slice(0, 10)
}

interface TrendPoint {
  day: number
  count: number
  uniqueUsers: number
}

export function trendSeries(data: StatisticsTrend[], range: DateRangeUtc) {
  const from = utcDay(range.fromUtc)
  const to = utcDay(range.toUtc)
  const recorded = data
    .map(({ dateUtc, count, uniqueUsers }) => ({ day: utcDay(dateUtc), count, uniqueUsers }))
    .filter(({ day }) => day >= from && day <= to)
    .sort((a, b) => a.day - b.day)

  const points: TrendPoint[] = []
  // A numeric axis preserves the space between days. Two zeros are enough to draw a whole gap.
  function addGap(first: number, last: number) {
    if (first > last) return
    points.push({ day: first, count: 0, uniqueUsers: 0 })
    if (last > first) points.push({ day: last, count: 0, uniqueUsers: 0 })
  }

  let nextDay = from
  for (const point of recorded) {
    addGap(nextDay, point.day - 1)
    points.push(point)
    nextDay = point.day + 1
  }
  addGap(nextDay, to)

  const tickCount = Math.min(7, to - from + 1)
  const ticks = tickCount === 1
    ? [from]
    : Array.from({ length: tickCount }, (_, index) =>
        from + Math.round((index * (to - from)) / (tickCount - 1)),
      )

  return { points, from, to, ticks }
}
