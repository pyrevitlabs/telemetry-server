import { expect, test } from 'vitest'

import { useFiltersStore } from './filters-store'

test('keeps a custom period in the URL and sends it to the statistics API', () => {
  const range = { fromUtc: '2021-01-01', toUtc: '2024-07-31' }

  useFiltersStore.getState().setCustomRange(range)
  const params = useFiltersStore.getState().toSearchParams()
  expect(Object.fromEntries(params)).toEqual({ period: 'custom', from: range.fromUtc, to: range.toUtc })

  useFiltersStore.getState().setPreset('7d')
  expect(useFiltersStore.getState().toSearchParams().get('period')).toBe('7d')
  useFiltersStore.getState().hydrateFromSearchParams(params)

  expect(useFiltersStore.getState().preset).toBe('custom')
  expect(useFiltersStore.getState().toQueryFilter()).toEqual(range)
})
