import { skipToken, useQuery } from '@tanstack/react-query'

import { ApiError } from '@/core/api/api-error'
import type { StatisticsQueryFilter } from '@/core/types/statistics'

export function usePreviousStatisticsDetail<T>(
  key: string,
  id: string,
  filter: StatisticsQueryFilter | undefined,
  fetchDetail: (id: string, filter: StatisticsQueryFilter, signal: AbortSignal) => Promise<T>,
): T | null | undefined {
  const query = useQuery({
    queryKey: [key, id, filter],
    queryFn: id && filter ? ({ signal }) => fetchDetail(id, filter, signal) : skipToken,
    retry: (failureCount, error) => failureCount < 1 && !isMissingDetail(error),
  })

  // Detail endpoints return 404 when there was no activity in the requested period.
  if (isMissingDetail(query.error)) return null
  return query.data
}

function isMissingDetail(error: unknown) {
  return error instanceof ApiError && error.status === 404
}
