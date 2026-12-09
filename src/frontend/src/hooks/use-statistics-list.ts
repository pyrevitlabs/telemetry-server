import { useQuery } from '@tanstack/react-query'
import { useEffect, useState } from 'react'

import type {
  PagedResult,
  StatisticsPagingQuery,
  StatisticsQueryFilter,
} from '@/core/types/statistics'

const pageSize = 20
const searchDelayMs = 300

export function useStatisticsList<T>(
  resource: 'users' | 'commands' | 'extensions',
  filter: StatisticsQueryFilter,
  fetchPage: (
    filter: StatisticsQueryFilter,
    paging: StatisticsPagingQuery,
    signal?: AbortSignal,
  ) => Promise<PagedResult<T>>,
) {
  const [search, setSearch] = useState('')
  const [paging, setPaging] = useState({ filter, search: '', page: 1 })

  useEffect(() => {
    if (search === paging.search) return

    const timer = window.setTimeout(() => {
      setPaging((current) => ({ ...current, search, page: 1 }))
    }, searchDelayMs)

    return () => window.clearTimeout(timer)
  }, [search, paging.search])

  const filterChanged = paging.filter !== filter
  const page = filterChanged ? 1 : paging.page
  if (filterChanged) {
    setPaging({ ...paging, filter, page })
  }

  const query = useQuery({
    queryKey: [resource, filter, paging.search, page] as const,
    queryFn: ({ signal }) =>
      fetchPage(filter, { page, pageSize, search: paging.search, sortBy: 'executions' }, signal),
    placeholderData: (previousData, previousQuery) =>
      previousQuery?.queryKey[1] === filter && previousQuery.queryKey[2] !== paging.search
        ? previousData
        : undefined,
  })

  const totalPages = Math.max(1, Math.ceil((query.data?.totalCount ?? 0) / pageSize))

  function setPage(update: (page: number) => number) {
    setPaging((current) => ({ ...current, page: update(current.page) }))
  }

  return { search, setSearch, page, setPage, totalPages, query }
}
