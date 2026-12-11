import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'
import { useTranslation } from 'react-i18next'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { getErrorMessage } from '@/core/api/api-error'
import { getFormatters } from '@/core/utils/format'
import { usePreviousStatisticsDetail } from '@/hooks/use-previous-statistics-detail'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function PluginDetailPage() {
  const { t, i18n } = useTranslation()
  const { formatNumber } = getFormatters(i18n.resolvedLanguage)
  const { id = '' } = useParams()
  const { filter, previousFilter, range } = useStatisticsFilter()

  const query = useQuery({
    queryKey: ['extension-detail', id, filter],
    queryFn: ({ signal }) => statisticsApi.extensionDetail(id, filter, signal),
    enabled: Boolean(id),
  })
  const previous = usePreviousStatisticsDetail('extension-detail', id, previousFilter, statisticsApi.extensionDetail)
  const prev = previous === null ? { executionCount: 0, uniqueUsers: 0, uniqueCommands: 0 } : previous

  if (query.isError) {
    return <ErrorState message={getErrorMessage(query.error)} />
  }

  if (query.isLoading || !query.data) {
    return <LoadingBlock rows={8} />
  }

  const detail = query.data
  const previousRate = detail.successCount + detail.errorCount > 0
    && previous && previous.successCount + previous.errorCount > 0
    ? previous.successRate
    : undefined

  return (
    <div className="space-y-6">
      <div>
        <p className="text-sm text-muted-foreground">
          <Link to="/plugins" className="hover:underline">
            {t('metrics.extensions')}
          </Link>{' '}
          / {detail.extensionId}
        </p>
        <h2 className="mt-1 text-2xl font-semibold">{detail.extensionId}</h2>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <KpiCard label={t('metrics.executions')} value={detail.executionCount} previousValue={prev?.executionCount} />
        <KpiCard label={t('metrics.uniqueUsers')} value={detail.uniqueUsers} previousValue={prev?.uniqueUsers} />
        <KpiCard label={t('nav.commands')} value={detail.uniqueCommands} previousValue={prev?.uniqueCommands} />
        <KpiCard label={t('metrics.successRate')} value={detail.successRate} previousValue={previousRate} percent />
      </div>

      <TrendChart range={range} title={t('chart.executionsOverTime')} data={detail.trend} />

      <div className="grid gap-4 xl:grid-cols-2">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('metrics.topCommands')}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {detail.topCommands.map((item) => (
              <Link
                key={item.commandId}
                to={`/commands/${encodeURIComponent(item.commandId)}`}
                className="flex justify-between rounded-md px-2 py-1.5 text-sm hover:bg-muted/50"
              >
                <span>{item.commandName || item.commandId}</span>
                <span className="text-muted-foreground">{formatNumber(item.executionCount)}</span>
              </Link>
            ))}
          </CardContent>
        </Card>

        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('metrics.revitVersions')}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {detail.revitVersions.map((item) => (
              <div key={item.revitVersion} className="flex justify-between text-sm">
                <span>{item.revitVersion}</span>
                <span className="text-muted-foreground">{formatNumber(item.count)}</span>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
