import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'

import { trendDate, trendSeries } from '@/components/charts/trend-series'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState, LoadingBlock } from '@/components/common/state-panel'
import type { StatisticsTrend } from '@/core/types/statistics'
import type { DateRangeUtc } from '@/core/utils/date-range'
import { formatDateUtc, formatNumber } from '@/core/utils/format'

interface TrendChartProps {
  title: string
  description?: string
  range: DateRangeUtc
  data?: StatisticsTrend[]
  loading?: boolean
  valueKey?: 'count' | 'uniqueUsers'
}

export function TrendChart({
  title,
  description,
  range,
  data,
  loading,
  valueKey = 'count',
}: TrendChartProps) {
  const series = data && trendSeries(data, range)

  return (
    <Card className="shadow-none">
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        {description ? <CardDescription>{description}</CardDescription> : null}
      </CardHeader>
      <CardContent className="h-72">
        {loading ? <LoadingBlock rows={6} /> : null}
        {!loading && !series ? (
          <EmptyState title="No trend data" description="Try another period or clear filters." />
        ) : null}
        {!loading && series ? (
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={series.points} margin={{ top: 8, right: 8, left: 0, bottom: 0 }}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="hsl(var(--border))" />
              <XAxis
                dataKey="day"
                type="number"
                domain={[series.from, series.to]}
                ticks={series.ticks}
                interval="preserveStartEnd"
                tickLine={false}
                axisLine={false}
                minTickGap={32}
                tickFormatter={(day: number) => formatDateUtc(trendDate(day)).toUpperCase()}
              />
              <YAxis tickLine={false} axisLine={false} width={48} tickFormatter={(v) => formatNumber(Number(v))} />
              <Tooltip
                contentStyle={{
                  backgroundColor: 'var(--popover)',
                  border: '1px solid var(--border)',
                  color: 'var(--popover-foreground)',
                }}
                itemStyle={{ color: 'var(--popover-foreground)' }}
                formatter={(value) => [formatNumber(Number(value)), valueKey === 'count' ? 'Count' : 'Users']}
                labelFormatter={(label) => formatDateUtc(trendDate(Number(label)), 'dd MMM yyyy')}
              />
              <Line
                type="linear"
                dataKey={valueKey}
                stroke="var(--color-primary)"
                strokeWidth={3}
                dot={series.points.length === 1}
                activeDot={{ r: 4 }}
              />
            </LineChart>
          </ResponsiveContainer>
        ) : null}
      </CardContent>
    </Card>
  )
}
