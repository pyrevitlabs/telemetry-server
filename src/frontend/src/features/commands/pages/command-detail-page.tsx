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

export function CommandDetailPage() {
  const { id = '' } = useParams()
  const { filter, range } = useStatisticsFilter()

  const query = useQuery({
    queryKey: ['command-detail', id, filter],
    queryFn: ({ signal }) => statisticsApi.commandDetail(id, filter, signal),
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
          <Link to="/commands" className="hover:underline">
            Commands
          </Link>{' '}
          / {detail.commandName || detail.commandId}
        </p>
        <h2 className="mt-1 text-2xl font-semibold">{detail.commandName || detail.commandId}</h2>
        <p className="text-sm text-muted-foreground">{detail.extensionId}</p>
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        <KpiCard label="Executions" value={detail.executionCount} />
        <KpiCard label="Unique Users" value={detail.uniqueUsers} />
        <KpiCard label="Success" value={detail.successCount} hint={`Success rate ${formatPercent(detail.successRate)}`} />
        <KpiCard label="Errors" value={detail.errorCount} />
        <KpiCard label="System Exits" value={detail.systemExitCount} />
        <KpiCard label="Other Results" value={detail.unknownCount} />
      </div>

      <TrendChart range={range} title="Executions over time" data={detail.trend} />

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
  )
}
