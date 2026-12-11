import { expect, test } from 'vitest'

import { trendDate, trendSeries } from './trend-series'

test('keeps the full 90-day axis and anchors unrecorded stretches at zero', () => {
  const series = trendSeries([
    { dateUtc: '2026-11-17T00:00:00Z', count: 14, uniqueUsers: 3 },
    { dateUtc: '2026-11-14T00:00:00Z', count: 10, uniqueUsers: 5 },
  ], { fromUtc: '2026-09-10', toUtc: '2026-12-08' })

  expect(series.to - series.from + 1).toBe(90)
  expect(series.ticks.map(trendDate).at(-1)).toBe('2026-12-08')
  expect(series.points.map(({ day, count, uniqueUsers }) => [trendDate(day), count, uniqueUsers])).toEqual([
    ['2026-09-10', 0, 0],
    ['2026-11-13', 0, 0],
    ['2026-11-14', 10, 5],
    ['2026-11-15', 0, 0],
    ['2026-11-16', 0, 0],
    ['2026-11-17', 14, 3],
    ['2026-11-18', 0, 0],
    ['2026-12-08', 0, 0],
  ])
})

test('shows zero for a one-day range without telemetry', () => {
  const series = trendSeries([], { fromUtc: '2026-12-08', toUtc: '2026-12-08' })

  expect(series.ticks.map(trendDate)).toEqual(['2026-12-08'])
  expect(series.points).toEqual([{ day: series.from, count: 0, uniqueUsers: 0 }])
})
