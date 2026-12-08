import { skipToken, useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { getErrorMessage } from '@/core/api/api-error'
import { calculateChangePercent, formatNumber, successRate } from '@/core/utils/format'
import { previousRange } from '@/core/utils/date-range'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function OverviewPage() {
  const { filter, range } = useStatisticsFilter()
  const previous = previousRange(range)
  const previousFilter = previous && { ...filter, ...previous }

  const current = useQuery({
    queryKey: ['overview', filter],
    queryFn: ({ signal }) => statisticsApi.overview(filter, signal),
  })

  const previousOverview = useQuery({
    queryKey: ['overview', previousFilter],
    queryFn: previousFilter ? ({ signal }) => statisticsApi.overview(previousFilter, signal) : skipToken,
  })

  const trend = useQuery({
    queryKey: ['trend', filter],
    queryFn: ({ signal }) => statisticsApi.trend(filter, signal),
  })

  const usersTrend = useQuery({
    queryKey: ['trend-users', filter],
    queryFn: ({ signal }) => statisticsApi.trend(filter, signal),
  })

  const revitVersions = useQuery({
    queryKey: ['revit-versions', filter],
    queryFn: ({ signal }) => statisticsApi.revitVersions(filter, signal),
  })

  const topExtensions = useQuery({
    queryKey: ['extensions-top', filter],
    queryFn: ({ signal }) => statisticsApi.topExtensions(filter, 5, signal),
  })

  if (current.isError) {
    return (
      <ErrorState
        message={getErrorMessage(current.error)}
        action={
          <Button variant="outline" onClick={() => void current.refetch()}>
            Retry
          </Button>
        }
      />
    )
  }

  const overview = current.data
  const prev = previousOverview.data
  const rate = overview ? successRate(overview.successCount, overview.errorCount) : undefined

  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <KpiCard
          label="Total Command Executions"
          value={overview?.totalCommandExecutions}
          changePercent={calculateChangePercent(
            overview?.totalCommandExecutions ?? 0,
            prev?.totalCommandExecutions ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label="Active Users"
          value={overview?.activeUsers}
          changePercent={calculateChangePercent(overview?.activeUsers ?? 0, prev?.activeUsers ?? 0)}
          loading={current.isLoading}
        />
        <KpiCard
          label="Active Extensions"
          value={overview?.activeExtensions}
          changePercent={calculateChangePercent(
            overview?.activeExtensions ?? 0,
            prev?.activeExtensions ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label="Unique Commands"
          value={overview?.uniqueCommands}
          changePercent={calculateChangePercent(
            overview?.uniqueCommands ?? 0,
            prev?.uniqueCommands ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label="Success Rate"
          value={rate}
          hint={rate != null ? `${rate.toFixed(1)}%` : undefined}
          loading={current.isLoading}
        />
        <KpiCard
          label="Failed Executions"
          value={overview?.errorCount}
          changePercent={calculateChangePercent(overview?.errorCount ?? 0, prev?.errorCount ?? 0)}
          loading={current.isLoading}
        />
      </div>

      <div className="grid gap-4 xl:grid-cols-2">
        <TrendChart
          range={range}
          title="Command Executions Over Time"
          description="Launches over time"
          data={trend.data}
          loading={trend.isLoading}
        />
        <TrendChart
          range={range}
          title="Active Users Over Time"
          description="Distinct users per day"
          data={usersTrend.data}
          loading={usersTrend.isLoading}
          valueKey="uniqueUsers"
        />
      </div>

      <div className="grid gap-4 xl:grid-cols-2">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>Executions by Revit Version</CardTitle>
          </CardHeader>
          <CardContent>
            {revitVersions.isLoading ? <LoadingBlock /> : null}
            <div className="space-y-3">
              {(revitVersions.data ?? []).map((item) => {
                const max = Math.max(...(revitVersions.data ?? []).map((row) => row.count), 1)
                return (
                  <div key={item.revitVersion} className="space-y-1">
                    <div className="flex justify-between text-sm">
                      <span>{item.revitVersion}</span>
                      <span className="text-muted-foreground">{formatNumber(item.count)}</span>
                    </div>
                    <div className="h-2 rounded-full bg-muted">
                      <div
                        className="h-2 rounded-full bg-primary"
                        style={{ width: `${(item.count / max) * 100}%` }}
                      />
                    </div>
                  </div>
                )
              })}
            </div>
          </CardContent>
        </Card>

        <Card className="shadow-none">
          <CardHeader className="flex-row items-center justify-between">
            <CardTitle>Top 5 Extensions</CardTitle>
            <Button asChild variant="ghost" size="sm">
              <Link to="/plugins">View all</Link>
            </Button>
          </CardHeader>
          <CardContent>
            {topExtensions.isLoading ? <LoadingBlock /> : null}
            <div className="space-y-3">
              {(topExtensions.data ?? []).map((item) => {
                const max = Math.max(...(topExtensions.data ?? []).map((row) => row.count), 1)
                return (
                  <Link
                    key={item.key}
                    to={`/plugins/${encodeURIComponent(item.key)}`}
                    className="block space-y-1 rounded-md p-1 hover:bg-muted/50"
                  >
                    <div className="flex justify-between text-sm">
                      <span className="truncate pr-3">{item.key}</span>
                      <span className="text-muted-foreground">{formatNumber(item.count)}</span>
                    </div>
                    <div className="h-2 rounded-full bg-muted">
                      <div
                        className="h-2 rounded-full bg-primary"
                        style={{ width: `${(item.count / max) * 100}%` }}
                      />
                    </div>
                  </Link>
                )
              })}
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
