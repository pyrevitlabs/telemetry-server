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

export function CommandDetailPage() {
  const { t, i18n } = useTranslation()
  const { formatNumber, formatPercent } = getFormatters(i18n.resolvedLanguage)
  const { id = '' } = useParams()
  const { filter, previousFilter, range } = useStatisticsFilter()

  const query = useQuery({
    queryKey: ['command-detail', id, filter],
    queryFn: ({ signal }) => statisticsApi.commandDetail(id, filter, signal),
    enabled: Boolean(id),
  })
  const previous = usePreviousStatisticsDetail('command-detail', id, previousFilter, statisticsApi.commandDetail)
  const prev = previous === null ? {
    executionCount: 0,
    uniqueUsers: 0,
    successCount: 0,
    errorCount: 0,
    systemExitCount: 0,
    unknownCount: 0,
  } : previous

  if (query.isError) {
    return <ErrorState message={getErrorMessage(query.error)} />
  }

  if (query.isLoading || !query.data) {
    return <LoadingBlock rows={8} />
  }

  const detail = query.data

  return (
    <div className="space-y-6">
      <div>
        <p className="text-sm text-muted-foreground">
          <Link to="/commands" className="hover:underline">
            {t('nav.commands')}
          </Link>{' '}
          / {detail.commandName || detail.commandId}
        </p>
        <h2 className="mt-1 text-2xl font-semibold">{detail.commandName || detail.commandId}</h2>
        <p className="text-sm text-muted-foreground">{detail.extensionId}</p>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <KpiCard label={t('metrics.executions')} value={detail.executionCount} previousValue={prev?.executionCount} />
        <KpiCard label={t('metrics.uniqueUsers')} value={detail.uniqueUsers} previousValue={prev?.uniqueUsers} />
        <KpiCard
          label={t('metrics.success')}
          value={detail.successCount}
          previousValue={prev?.successCount}
          hint={t('metrics.successRateHint', { rate: formatPercent(detail.successRate) })}
        />
        <KpiCard label={t('metrics.errors')} value={detail.errorCount} previousValue={prev?.errorCount} />
        <KpiCard label={t('metrics.systemExits')} value={detail.systemExitCount} previousValue={prev?.systemExitCount} />
        <KpiCard label={t('metrics.otherResults')} value={detail.unknownCount} previousValue={prev?.unknownCount} />
      </div>

      <TrendChart range={range} title={t('chart.executionsOverTime')} data={detail.trend} />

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
  )
}
