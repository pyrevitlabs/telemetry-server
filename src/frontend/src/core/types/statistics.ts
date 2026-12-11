export interface StatisticsQueryFilter {
  fromUtc?: string
  toUtc?: string
  extensionId?: string
  commandId?: string
  eventType?: string
  revitVersion?: string
  username?: string
}

export interface StatisticsPagingQuery {
  page?: number
  pageSize?: number
  search?: string
  sortBy?: string
  sortDir?: 'asc' | 'desc'
}

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
}

export interface StatisticsOverview {
  totalCommandExecutions: number
  activeUsers: number
  activeExtensions: number
  uniqueCommands: number
  successCount: number
  errorCount: number
  systemExitCount: number
  unknownCount: number
  totalEvents: number
  activeEventUsers: number
}

export interface StatisticsValue {
  key: string
  displayName?: string
  count: number
  uniqueUsers: number
}

export interface StatisticsTrend {
  dateUtc: string
  count: number
  uniqueUsers: number
}

export interface CommandResultStatistics {
  successCount: number
  errorCount: number
  systemExitCount: number
  unknownCount: number
}

export interface EventStatistics {
  eventType: string
  eventCount: number
  cancelCount: number
  uniqueUsers: number
  lastActivityUtc?: string | null
}

export interface ExtensionRanking {
  extensionId: string
  executionCount: number
  uniqueUsers: number
  uniqueCommands: number
  successCount: number
  errorCount: number
  successRate: number
  lastActivityUtc: string
}

export interface CommandRanking {
  commandId: string
  commandName: string
  extensionId: string
  executionCount: number
  uniqueUsers: number
  successCount: number
  errorCount: number
  systemExitCount: number
  unknownCount: number
  successRate: number
  lastActivityUtc: string
}

export interface UserRanking {
  username: string
  executionCount: number
  uniqueExtensions: number
  uniqueCommands: number
  lastActivityUtc: string
}

export interface RevitVersionStatistics {
  revitVersion: string
  count: number
  uniqueUsers: number
}

export interface ExtensionDetail extends ExtensionRanking {
  topCommands: CommandRanking[]
  topUsers: StatisticsValue[]
  revitVersions: RevitVersionStatistics[]
  results: CommandResultStatistics
  trend: StatisticsTrend[]
}

export interface CommandDetail extends CommandRanking {
  results: CommandResultStatistics
  topUsers: StatisticsValue[]
  revitVersions: RevitVersionStatistics[]
  trend: StatisticsTrend[]
}

export interface UserDetail extends UserRanking {
  topExtensions: StatisticsValue[]
  topCommands: StatisticsValue[]
  revitVersions: RevitVersionStatistics[]
  trend: StatisticsTrend[]
}

export interface StatisticsFilterOptions {
  revitVersions: string[]
  extensionIds: string[]
  eventTypes: string[]
}
