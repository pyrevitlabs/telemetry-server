import { skipToken, useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { getErrorMessage } from '@/core/api/api-error'
import { calculateChangePercent, getFormatters, successRate } from '@/core/utils/format'
import { previousRange } from '@/core/utils/date-range'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function OverviewPage() {
  const { t, i18n } = useTranslation()
  const { formatNumber, formatPercent } = getFormatters(i18n.resolvedLanguage)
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
            {t('common.retry')}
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
          label={t('overview.totalCommandExecutions')}
          value={overview?.totalCommandExecutions}
          changePercent={calculateChangePercent(
            overview?.totalCommandExecutions ?? 0,
            prev?.totalCommandExecutions ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.activeUsers')}
          value={overview?.activeUsers}
          changePercent={calculateChangePercent(overview?.activeUsers ?? 0, prev?.activeUsers ?? 0)}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('overview.activeExtensions')}
          value={overview?.activeExtensions}
          changePercent={calculateChangePercent(
            overview?.activeExtensions ?? 0,
            prev?.activeExtensions ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.uniqueCommands')}
          value={overview?.uniqueCommands}
          changePercent={calculateChangePercent(
            overview?.uniqueCommands ?? 0,
            prev?.uniqueCommands ?? 0,
          )}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.successRate')}
          value={rate}
          hint={rate != null ? formatPercent(rate) : undefined}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('overview.failedExecutions')}
          value={overview?.errorCount}
          changePercent={calculateChangePercent(overview?.errorCount ?? 0, prev?.errorCount ?? 0)}
          loading={current.isLoading}
        />
      </div>

      <div className="grid gap-4 xl:grid-cols-2">
        <TrendChart
          range={range}
          title={t('overview.executionsOverTime')}
          description={t('overview.launches')}
          data={trend.data}
          loading={trend.isLoading}
        />
        <TrendChart
          range={range}
          title={t('overview.usersOverTime')}
          description={t('overview.distinctUsers')}
          data={trend.data}
          loading={trend.isLoading}
          valueKey="uniqueUsers"
        />
      </div>

      <div className="grid gap-4 xl:grid-cols-2">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('overview.executionsByRevitVersion')}</CardTitle>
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
            <CardTitle>{t('overview.topFiveExtensions')}</CardTitle>
            <Button asChild variant="ghost" size="sm">
              <Link to="/plugins">{t('common.viewAll')}</Link>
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
