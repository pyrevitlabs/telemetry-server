// @vitest-environment jsdom

import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { act, useLayoutEffect } from 'react'
import { createRoot } from 'react-dom/client'
import { expect, test, vi } from 'vitest'

import type { PagedResult } from '@/core/types/statistics'
import { useStatisticsList } from '@/hooks/use-statistics-list'

test('debounces search and requests only the first page while keeping the previous results visible', async () => {
  vi.useFakeTimers()
  vi.stubGlobal('IS_REACT_ACT_ENVIRONMENT', true)
  const client = new QueryClient({ defaultOptions: { queries: { staleTime: Infinity } } })
  const filter = { revitVersion: '2025' }
  const firstPage = { items: ['Alice'], totalCount: 21, page: 1, pageSize: 20 }
  const secondPage = { ...firstPage, items: ['Bob'], page: 2 }
  const searchResults = { ...firstPage, totalCount: 1 }
  client.setQueryData(['users', filter, '', 1], firstPage)
  client.setQueryData(['users', filter, '', 2], secondPage)

  const fetchPage = vi.fn(
    () => new Promise<PagedResult<string>>((resolve) => setTimeout(() => resolve(searchResults), 100)),
  )
  const container = document.body.appendChild(document.createElement('div'))
  const root = createRoot(container)
  let current!: ReturnType<typeof useStatisticsList<string>>

  function Harness() {
    const list = useStatisticsList('users', filter, fetchPage)
    useLayoutEffect(() => {
      current = list
    }, [list])
    return null
  }

  try {
    await act(() => {
      root.render(
        <QueryClientProvider client={client}>
          <Harness />
        </QueryClientProvider>,
      )
    })

    act(() => current.setPage((page) => page + 1))
    expect(current.query.data).toEqual(secondPage)

    act(() => current.setSearch('a'))
    await act(() => vi.advanceTimersByTimeAsync(200))
    act(() => current.setSearch('al'))
    await act(() => vi.advanceTimersByTimeAsync(299))

    expect(current.search).toBe('al')
    expect(current.page).toBe(2)
    expect(current.query.data).toEqual(secondPage)
    expect(fetchPage).not.toHaveBeenCalled()

    await act(() => vi.advanceTimersByTimeAsync(1))

    expect(fetchPage).toHaveBeenCalledTimes(1)
    expect(fetchPage).toHaveBeenCalledWith(
      filter,
      { page: 1, pageSize: 20, search: 'al', sortBy: 'executions' },
      expect.any(AbortSignal),
    )
    expect(current.page).toBe(1)
    expect(current.query.data).toEqual(secondPage)
    expect(current.query.isPlaceholderData).toBe(true)

    await act(() => vi.advanceTimersByTimeAsync(101))

    expect(current.query.data).toEqual(searchResults)
    expect(current.query.isPlaceholderData).toBe(false)
  } finally {
    await act(() => root.unmount())
    container.remove()
    client.clear()
    vi.useRealTimers()
    vi.unstubAllGlobals()
  }
})
