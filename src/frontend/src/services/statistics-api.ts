import type { AxiosRequestConfig } from 'axios'

import { statisticsBasePath } from '@/app/config'
import { apiGet } from '@/core/api/api-client'
import type {
  CommandDetail,
  CommandRanking,
  CommandResultStatistics,
  EventStatistics,
  ExtensionDetail,
  ExtensionRanking,
  PagedResult,
  RevitVersionStatistics,
  StatisticsFilterOptions,
  StatisticsOverview,
  StatisticsPagingQuery,
  StatisticsQueryFilter,
  StatisticsTrend,
  StatisticsValue,
  UserDetail,
  UserRanking,
} from '@/core/types/statistics'

function buildParams(
  filter: StatisticsQueryFilter,
  paging?: StatisticsPagingQuery,
): Record<string, string | number> {
  const params: Record<string, string | number> = {}
  if (filter.fromUtc) params.fromUtc = filter.fromUtc
  if (filter.toUtc) params.toUtc = filter.toUtc
  if (filter.extensionId) params.extensionId = filter.extensionId
  if (filter.commandId) params.commandId = filter.commandId
  if (filter.eventType) params.eventType = filter.eventType
  if (filter.revitVersion) params.revitVersion = filter.revitVersion
  if (filter.username) params.username = filter.username
  if (paging?.page) params.page = paging.page
  if (paging?.pageSize) params.pageSize = paging.pageSize
  if (paging?.search) params.search = paging.search
  if (paging?.sortBy) params.sortBy = paging.sortBy
  if (paging?.sortDir) params.sortDir = paging.sortDir
  return params
}

function get<T>(path: string, filter: StatisticsQueryFilter, paging?: StatisticsPagingQuery, signal?: AbortSignal) {
  const config: AxiosRequestConfig = {
    params: buildParams(filter, paging),
    signal,
  }
  return apiGet<T>(`${statisticsBasePath()}${path}`, config)
}

export const statisticsApi = {
  overview: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<StatisticsOverview>('/overview', filter, undefined, signal),

  trend: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<StatisticsTrend[]>('/trend', filter, undefined, signal),

  commandResults: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<CommandResultStatistics>('/commands/results', filter, undefined, signal),

  topCommands: (filter: StatisticsQueryFilter, limit = 5, signal?: AbortSignal) =>
    apiGet<StatisticsValue[]>(`${statisticsBasePath()}/commands/top`, {
      params: { ...buildParams(filter), limit },
      signal,
    }),

  topExtensions: (filter: StatisticsQueryFilter, limit = 5, signal?: AbortSignal) =>
    apiGet<StatisticsValue[]>(`${statisticsBasePath()}/extensions/top`, {
      params: { ...buildParams(filter), limit },
      signal,
    }),

  topUsers: (filter: StatisticsQueryFilter, limit = 5, signal?: AbortSignal) =>
    apiGet<StatisticsValue[]>(`${statisticsBasePath()}/users/top`, {
      params: { ...buildParams(filter), limit },
      signal,
    }),

  extensions: (filter: StatisticsQueryFilter, paging: StatisticsPagingQuery, signal?: AbortSignal) =>
    get<PagedResult<ExtensionRanking>>('/extensions', filter, paging, signal),

  extensionDetail: (extensionId: string, filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<ExtensionDetail>(`/extensions/${encodeURIComponent(extensionId)}`, filter, undefined, signal),

  commands: (filter: StatisticsQueryFilter, paging: StatisticsPagingQuery, signal?: AbortSignal) =>
    get<PagedResult<CommandRanking>>('/commands', filter, paging, signal),

  commandDetail: (commandId: string, filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<CommandDetail>(`/commands/${encodeURIComponent(commandId)}`, filter, undefined, signal),

  users: (filter: StatisticsQueryFilter, paging: StatisticsPagingQuery, signal?: AbortSignal) =>
    get<PagedResult<UserRanking>>('/users', filter, paging, signal),

  userDetail: (username: string, filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<UserDetail>(`/users/${encodeURIComponent(username)}`, filter, undefined, signal),

  events: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<EventStatistics[]>('/events', filter, undefined, signal),

  eventTrend: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<StatisticsTrend[]>('/events/trend', filter, undefined, signal),

  eventRevitVersions: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<RevitVersionStatistics[]>('/events/revit-versions', filter, undefined, signal),

  revitVersions: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<RevitVersionStatistics[]>('/revit-versions', filter, undefined, signal),

  filterOptions: (filter: StatisticsQueryFilter, signal?: AbortSignal) =>
    get<StatisticsFilterOptions>('/filter-options', filter, undefined, signal),
}
