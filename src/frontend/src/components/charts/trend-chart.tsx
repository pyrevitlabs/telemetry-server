import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'

import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState, LoadingBlock } from '@/components/common/state-panel'
import type { StatisticsTrend } from '@/core/types/statistics'
import { formatDateUtc, formatNumber } from '@/core/utils/format'

interface TrendChartProps {
  title: string
  description?: string
  data?: StatisticsTrend[]
  loading?: boolean
  valueKey?: 'count' | 'uniqueUsers'
}

export function TrendChart({
  title,
  description,
  data,
  loading,
  valueKey = 'count',
}: TrendChartProps) {
  const chartData =
    data?.map((item) => ({
      ...item,
      label: item.dateUtc.slice(0, 10),
    })) ?? []

  return (
    <Card className="shadow-none">
      <CardHeader>
        <CardTitle>{title}</CardTitle>
        {description ? <CardDescription>{description}</CardDescription> : null}
      </CardHeader>
      <CardContent className="h-72">
        {loading ? <LoadingBlock rows={6} /> : null}
        {!loading && chartData.length === 0 ? (
          <EmptyState title="No trend data" description="Try another period or clear filters." />
        ) : null}
        {!loading && chartData.length > 0 ? (
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={chartData} margin={{ top: 8, right: 8, left: 0, bottom: 0 }}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="hsl(var(--border))" />
              <XAxis
                dataKey="label"
                tickLine={false}
                axisLine={false}
                minTickGap={32}
                tickFormatter={(label: string) => formatDateUtc(label).toUpperCase()}
              />
              <YAxis tickLine={false} axisLine={false} width={48} tickFormatter={(v) => formatNumber(Number(v))} />
              <Tooltip
                formatter={(value) => [formatNumber(Number(value)), valueKey === 'count' ? 'Count' : 'Users']}
                labelFormatter={(label) => formatDateUtc(String(label), 'dd MMM yyyy')}
              />
              <Line
                type="linear"
                dataKey={valueKey}
                stroke="var(--color-primary)"
                strokeWidth={3}
                dot={false}
                activeDot={{ r: 4 }}
              />
            </LineChart>
          </ResponsiveContainer>
        ) : null}
      </CardContent>
    </Card>
  )
}
