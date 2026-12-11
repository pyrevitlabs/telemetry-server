// @vitest-environment jsdom

import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { act } from 'react'
import { createRoot } from 'react-dom/client'
import { MemoryRouter, Route, Routes } from 'react-router-dom'
import { expect, test, vi } from 'vitest'

import { ApiError } from '@/core/api/api-error'
import type { CommandDetail } from '@/core/types/statistics'
import { CommandDetailPage } from '@/features/commands/pages/command-detail-page'
import i18n from '@/i18n'
import { statisticsApi } from '@/services/statistics-api'
import { useFiltersStore } from '@/stores/filters-store'

vi.mock('@/components/charts/trend-chart', () => ({ TrendChart: () => null }))

test('keeps current executions visible while fetching the preceding range and treats missing activity as zero', async () => {
  await i18n.changeLanguage('en')
  vi.useFakeTimers()
  vi.stubGlobal('IS_REACT_ACT_ENVIRONMENT', true)
  const range = { fromUtc: '2026-11-15', toUtc: '2026-11-21' }
  const previousRange = { fromUtc: '2026-11-08', toUtc: '2026-11-14' }
  const revitVersion = '2025'
  useFiltersStore.setState({ range, revitVersion })

  const detail: CommandDetail = {
    commandId: 'cmd', commandName: 'My command', extensionId: 'ext', executionCount: 1433,
    uniqueUsers: 4, successCount: 1433, successRate: 100, errorCount: 0, systemExitCount: 0,
    unknownCount: 0, lastActivityUtc: range.toUtc, topUsers: [], revitVersions: [], trend: [],
    results: { successCount: 1433, errorCount: 0, systemExitCount: 0, unknownCount: 0 },
  }
  let rejectPrevious!: (error: ApiError) => void
  const previous = new Promise<CommandDetail>((_, reject) => { rejectPrevious = reject })
  const fetch = vi.spyOn(statisticsApi, 'commandDetail').mockImplementation((_, filter) =>
    filter.fromUtc === range.fromUtc ? Promise.resolve(detail) : previous,
  )
  const client = new QueryClient()
  const container = document.body.appendChild(document.createElement('div'))
  const root = createRoot(container)

  try {
    await act(() => {
      root.render(
        <QueryClientProvider client={client}>
          <MemoryRouter initialEntries={['/commands/cmd']}>
            <Routes>
              <Route path="/commands/:id" element={<CommandDetailPage />} />
            </Routes>
          </MemoryRouter>
        </QueryClientProvider>,
      )
    })
    await act(() => vi.advanceTimersByTimeAsync(10))

    expect(container.textContent).toContain('1,433')
    expect(container.textContent).not.toContain('previous period')
    expect(fetch).toHaveBeenCalledWith('cmd', { ...previousRange, revitVersion }, expect.any(AbortSignal))

    await act(() => rejectPrevious(new ApiError('No activity', 404, 404)))
    await act(() => vi.advanceTimersByTimeAsync(1000))

    expect(container.textContent).toContain('Was 0 in the previous period')
    expect([...container.querySelectorAll('p')].filter((item) => item.textContent === '0.0%')).toHaveLength(3)
    expect(container.textContent).toContain('1,433')
    expect(fetch).toHaveBeenCalledTimes(2)
  } finally {
    await act(() => root.unmount())
    container.remove()
    client.clear()
    useFiltersStore.setState(useFiltersStore.getInitialState())
    vi.restoreAllMocks()
    vi.useRealTimers()
    vi.unstubAllGlobals()
  }
})
