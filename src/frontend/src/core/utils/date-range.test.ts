import { expect, test } from 'vitest'

import { isValidRange, presetRange, previousRange } from './date-range'

test('quick periods use the UTC date and include both endpoints', () => {
  const now = new Date('2026-12-08T23:30:00-03:00')

  expect(presetRange('7d', now)).toEqual({ fromUtc: '2026-12-03', toUtc: '2026-12-09' })
  expect(presetRange('30d', now)).toEqual({ fromUtc: '2026-11-10', toUtc: '2026-12-09' })
  expect(presetRange('90d', now)).toEqual({ fromUtc: '2026-09-11', toUtc: '2026-12-09' })
})

test('custom periods support single days and multiple years, and reject invalid dates', () => {
  expect(isValidRange({ fromUtc: '2024-02-29', toUtc: '2024-02-29' })).toBe(true)
  expect(isValidRange({ fromUtc: '2020-01-01', toUtc: '2026-12-09' })).toBe(true)
  expect(isValidRange({ fromUtc: '2023-02-29', toUtc: '2026-12-09' })).toBe(false)
  expect(isValidRange({ fromUtc: '2026-12-09', toUtc: '2020-01-01' })).toBe(false)
})

test('previous period starts one full range before the selected UTC dates', () => {
  expect(previousRange({ fromUtc: '2024-02-28', toUtc: '2024-03-01' })).toEqual({
    fromUtc: '2024-02-25',
    toUtc: '2024-02-27',
  })
})
