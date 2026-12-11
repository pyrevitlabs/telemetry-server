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

      <div className="flex flex-col gap-4">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('overview.executionsByRevitVersion')}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {revitVersions.isLoading ? <LoadingBlock /> : null}
            {(revitVersions.data ?? []).map((item) => (
              <div key={item.revitVersion} className="flex justify-between text-sm">
                <span>{item.revitVersion}</span>
                <span className="text-muted-foreground">{formatNumber(item.count)}</span>
              </div>
            ))}
          </CardContent>
        </Card>

        <Card className="shadow-none">
          <CardHeader className="flex flex-wrap items-center justify-between gap-2">
            <CardTitle>{t('overview.topFiveExtensions')}</CardTitle>
            <Button asChild variant="ghost" size="sm">
              <Link to="/plugins">{t('common.viewAll')}</Link>
            </Button>
          </CardHeader>
          <CardContent className="space-y-2">
            {topExtensions.isLoading ? <LoadingBlock /> : null}
            {(topExtensions.data ?? []).map((item) => (
              <Link
                key={item.key}
                to={`/plugins/${encodeURIComponent(item.key)}`}
                className="flex justify-between gap-3 rounded-md px-2 py-1.5 text-sm hover:bg-muted/50"
              >
                <span className="truncate">{item.key}</span>
                <span className="shrink-0 text-muted-foreground">{formatNumber(item.count)}</span>
              </Link>
            ))}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
