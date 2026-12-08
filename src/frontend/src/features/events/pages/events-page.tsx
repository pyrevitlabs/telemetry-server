import { useQuery } from '@tanstack/react-query'
import { useMemo, useState } from 'react'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { EmptyState, ErrorState, LoadingBlock } from '@/components/common/state-panel'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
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
import { formatDateTimeUtc, formatNumber } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function EventsPage() {
  const { filter, range } = useStatisticsFilter()
  const [eventType, setEventType] = useState<string | null>(null)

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
    queryFn: ({ signal }) => statisticsApi.revitVersions(filter, signal),
  })

  const overview = useQuery({
    queryKey: ['overview-events', filter],
    queryFn: ({ signal }) => statisticsApi.overview(filter, signal),
  })

  const rows = useMemo(() => {
    const items = events.data ?? []
    return eventType ? items.filter((item) => item.eventType === eventType) : items
  }, [eventType, events.data])

  if (events.isError) {
    return <ErrorState message={getErrorMessage(events.error)} />
  }

  return (
    <div className="space-y-6">
      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <KpiCard label="Total Events" value={overview.data?.totalEvents} loading={overview.isLoading} />
        <KpiCard
          label="Active Users"
          value={overview.data?.activeEventUsers}
          loading={overview.isLoading}
        />
        <KpiCard label="Event Types" value={events.data?.length} loading={events.isLoading} />
        <KpiCard
          label="Cancelled Events"
          value={(events.data ?? []).reduce((sum, item) => sum + item.cancelCount, 0)}
          loading={events.isLoading}
        />
      </div>

      <div className="grid gap-4 xl:grid-cols-2">
        <TrendChart range={range} title="Events Over Time" data={trend.data} loading={trend.isLoading} />
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>Events by Revit Version</CardTitle>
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

      <div className="flex justify-end">
        <Select
          value={eventType ?? 'all'}
          onValueChange={(value) => setEventType(!value || value === 'all' ? null : value)}
        >
          <SelectTrigger className="w-[220px]">
            <SelectValue placeholder="Event type" />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="all">All event types</SelectItem>
            {(events.data ?? []).map((item) => (
              <SelectItem key={item.eventType} value={item.eventType}>
                {item.eventType}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>
      </div>

      {events.isLoading ? <LoadingBlock /> : null}
      {!events.isLoading && rows.length === 0 ? <EmptyState title="No events found" /> : null}

      {rows.length > 0 ? (
        <div className="overflow-x-auto rounded-xl border">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Event Type</TableHead>
                <TableHead>Count</TableHead>
                <TableHead>Unique Users</TableHead>
                <TableHead>Cancelled Count</TableHead>
                <TableHead>Last Activity</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {rows.map((item) => (
                <TableRow key={item.eventType}>
                  <TableCell>{item.eventType}</TableCell>
                  <TableCell>{formatNumber(item.eventCount)}</TableCell>
                  <TableCell>{formatNumber(item.uniqueUsers)}</TableCell>
                  <TableCell>{formatNumber(item.cancelCount)}</TableCell>
                  <TableCell>{formatDateTimeUtc(item.lastActivityUtc)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      ) : null}
    </div>
  )
}
