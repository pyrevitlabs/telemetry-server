import { useQuery } from '@tanstack/react-query'
import { Link, useParams } from 'react-router-dom'

import { TrendChart } from '@/components/charts/trend-chart'
import { KpiCard } from '@/components/common/kpi-card'
import { ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { getErrorMessage } from '@/core/api/api-error'
import { formatNumber, formatPercent } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function PluginDetailPage() {
  const { id = '' } = useParams()
  const { filter, range } = useStatisticsFilter()

  const query = useQuery({
    queryKey: ['extension-detail', id, filter],
    queryFn: ({ signal }) => statisticsApi.extensionDetail(id, filter, signal),
    enabled: Boolean(id),
  })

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
          <Link to="/plugins" className="hover:underline">
            Extensions
          </Link>{' '}
          / {detail.extensionId}
        </p>
        <h2 className="mt-1 text-2xl font-semibold">{detail.extensionId}</h2>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <KpiCard label="Executions" value={detail.executionCount} />
        <KpiCard label="Unique Users" value={detail.uniqueUsers} />
        <KpiCard label="Commands" value={detail.uniqueCommands} />
        <KpiCard label="Success Rate" value={detail.successRate} hint={formatPercent(detail.successRate)} />
      </div>

      <TrendChart range={range} title="Executions over time" data={detail.trend} />

      <div className="grid gap-4 xl:grid-cols-2">
        <Card className="shadow-none">
          <CardHeader>
            <CardTitle>Top commands</CardTitle>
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
            <CardTitle>Revit versions</CardTitle>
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
