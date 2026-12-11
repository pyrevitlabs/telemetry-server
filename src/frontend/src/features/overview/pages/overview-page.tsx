import { skipToken, useQuery } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Button } from '@/components/ui/button'
import { getErrorMessage } from '@/core/api/api-error'
import { getFormatters, successRate } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function OverviewPage() {
  const { t, i18n } = useTranslation()
  const { formatNumber } = getFormatters(i18n.resolvedLanguage)
  const { filter, previousFilter, range } = useStatisticsFilter()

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
  const previousRate = overview && overview.successCount + overview.errorCount > 0
    && prev && prev.successCount + prev.errorCount > 0
    ? successRate(prev.successCount, prev.errorCount)
    : undefined

  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <KpiCard
          label={t('overview.totalCommandExecutions')}
          value={overview?.totalCommandExecutions}
          previousValue={prev?.totalCommandExecutions}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.activeUsers')}
          value={overview?.activeUsers}
          previousValue={prev?.activeUsers}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('overview.activeExtensions')}
          value={overview?.activeExtensions}
          previousValue={prev?.activeExtensions}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.uniqueCommands')}
          value={overview?.uniqueCommands}
          previousValue={prev?.uniqueCommands}
          loading={current.isLoading}
        />
        <KpiCard
          label={t('metrics.successRate')}
          value={rate}
          previousValue={previousRate}
          percent
          loading={current.isLoading}
        />
        <KpiCard
          label={t('overview.failedExecutions')}
          value={overview?.errorCount}
          previousValue={prev?.errorCount}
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
