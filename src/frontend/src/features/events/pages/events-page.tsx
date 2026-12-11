import { skipToken, useQuery } from '@tanstack/react-query'
import { useTranslation } from 'react-i18next'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { EmptyState, ErrorState, LoadingBlock } from '@/components/common/state-panel'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { getErrorMessage } from '@/core/api/api-error'
import { getFormatters } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function EventsPage() {
  const { t, i18n } = useTranslation()
  const { formatDateTime, formatNumber } = getFormatters(i18n.resolvedLanguage)
  const { filter, previousFilter, range } = useStatisticsFilter('events')

  const events = useQuery({
    queryKey: ['events', filter],
    queryFn: ({ signal }) => statisticsApi.events(filter, signal),
  })

  const trend = useQuery({
    queryKey: ['events-trend', filter],
    queryFn: ({ signal }) => statisticsApi.eventTrend(filter, signal),
  })

  const revitVersions = useQuery({
    queryKey: ['revit-versions-events', filter],
    queryFn: ({ signal }) => statisticsApi.eventRevitVersions(filter, signal),
  })

  const overview = useQuery({
    queryKey: ['overview-events', filter],
    queryFn: ({ signal }) => statisticsApi.overview(filter, signal),
  })

  const previousOverview = useQuery({
    queryKey: ['overview-events', previousFilter],
    queryFn: previousFilter ? ({ signal }) => statisticsApi.overview(previousFilter, signal) : skipToken,
  })

  const previousEvents = useQuery({
    queryKey: ['events', previousFilter],
    queryFn: previousFilter ? ({ signal }) => statisticsApi.events(previousFilter, signal) : skipToken,
  })

  const rows = events.data ?? []

  if (events.isError) {
    return <ErrorState message={getErrorMessage(events.error)} />
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <KpiCard
          label={t('events.totalEvents')}
          value={overview.data?.totalEvents}
          previousValue={previousOverview.data?.totalEvents}
          loading={overview.isLoading}
        />
        <KpiCard
          label={t('metrics.activeUsers')}
          value={overview.data?.activeEventUsers}
          previousValue={previousOverview.data?.activeEventUsers}
          loading={overview.isLoading}
        />
        <KpiCard
          label={t('events.eventTypes')}
          value={events.data?.length}
          previousValue={previousEvents.data?.length}
          loading={events.isLoading}
        />
        <KpiCard
          label={t('events.cancelledEvents')}
          value={rows.reduce((sum, item) => sum + item.cancelCount, 0)}
          previousValue={previousEvents.data?.reduce((sum, item) => sum + item.cancelCount, 0)}
          loading={events.isLoading}
        />
      </div>

      <div className="flex flex-col gap-4">
        <TrendChart range={range} title={t('events.overTime')} data={trend.data} loading={trend.isLoading} />
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>{t('events.byRevitVersion')}</CardTitle>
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
      </div>

      {events.isLoading ? <LoadingBlock /> : null}
      {!events.isLoading && rows.length === 0 ? <EmptyState title={t('events.empty')} /> : null}

      {rows.length > 0 ? (
        <Card className="shadow-none">
          <CardContent>
            <Table className="[&_th:first-child]:pl-0 [&_td:first-child]:pl-0 [&_th:last-child]:pr-0 [&_td:last-child]:pr-0">
              <TableHeader className="[&_tr]:border-0 [&_th]:h-auto [&_th]:pb-2">
                <TableRow>
                  <TableHead>{t('metrics.eventType')}</TableHead>
                  <TableHead>{t('metrics.count')}</TableHead>
                  <TableHead>{t('metrics.uniqueUsers')}</TableHead>
                  <TableHead>{t('metrics.cancelledCount')}</TableHead>
                  <TableHead>{t('metrics.lastActivity')}</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody className="[&_tr]:border-0 [&_td]:py-1 [&_td:not(:first-child)]:text-muted-foreground">
                {rows.map((item) => (
                  <TableRow key={item.eventType}>
                    <TableCell>{item.eventType}</TableCell>
                    <TableCell>{formatNumber(item.eventCount)}</TableCell>
                    <TableCell>{formatNumber(item.uniqueUsers)}</TableCell>
                    <TableCell>{formatNumber(item.cancelCount)}</TableCell>
                    <TableCell>{formatDateTime(item.lastActivityUtc)}</TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </CardContent>
        </Card>
      ) : null}
    </div>
  )
}
