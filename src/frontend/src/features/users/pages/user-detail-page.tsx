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

export function UserDetailPage() {
  const { t, i18n } = useTranslation()
  const { formatNumber } = getFormatters(i18n.resolvedLanguage)
  const { id = '' } = useParams()
  const { filter, previousFilter, range } = useStatisticsFilter()

  const query = useQuery({
    queryKey: ['user-detail', id, filter],
    queryFn: ({ signal }) => statisticsApi.userDetail(id, filter, signal),
    enabled: Boolean(id),
  })
  const previous = usePreviousStatisticsDetail('user-detail', id, previousFilter, statisticsApi.userDetail)
  const prev = previous === null ? { executionCount: 0, uniqueExtensions: 0, uniqueCommands: 0 } : previous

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
          <Link to="/users" className="hover:underline">
            {t('nav.users')}
          </Link>{' '}
          / {detail.username}
        </p>
        <h2 className="mt-1 text-2xl font-semibold">{detail.username}</h2>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <KpiCard label={t('metrics.executions')} value={detail.executionCount} previousValue={prev?.executionCount} />
        <KpiCard label={t('metrics.extensions')} value={detail.uniqueExtensions} previousValue={prev?.uniqueExtensions} />
        <KpiCard label={t('nav.commands')} value={detail.uniqueCommands} previousValue={prev?.uniqueCommands} />
      </div>

      <TrendChart range={range} title={t('users.activityOverTime')} data={detail.trend} />

      <div className="grid gap-4 xl:grid-cols-2">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('metrics.topExtensions')}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {detail.topExtensions.map((item) => (
              <div key={item.key} className="flex justify-between text-sm">
                <span>{item.key}</span>
                <span className="text-muted-foreground">{formatNumber(item.count)}</span>
              </div>
            ))}
          </CardContent>
        </Card>
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('metrics.topCommands')}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {detail.topCommands.map((item) => (
              <div key={item.key} className="flex justify-between gap-3 text-sm">
                <span className="min-w-0 wrap-anywhere">{item.displayName?.trim() || item.key}</span>
                <span className="shrink-0 text-muted-foreground">{formatNumber(item.count)}</span>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </div>
  )
}
