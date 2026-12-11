import {
  CartesianGrid,
  Line,
  LineChart,
  ResponsiveContainer,
  Tooltip,
  XAxis,
  YAxis,
} from 'recharts'
import { useTranslation } from 'react-i18next'

import { trendDate, trendSeries } from '@/components/charts/trend-series'
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '@/components/ui/card'
import { EmptyState, LoadingBlock } from '@/components/common/state-panel'
import type { StatisticsTrend } from '@/core/types/statistics'
import type { DateRangeUtc } from '@/core/utils/date-range'
import { getFormatters } from '@/core/utils/format'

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
  const { t, i18n } = useTranslation()
  const { formatCalendarDate, formatNumber, formatShortDate } = getFormatters(i18n.resolvedLanguage)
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
          <EmptyState title={t('chart.empty')} description={t('chart.emptyDescription')} />
        ) : null}
        {!loading && series ? (
          <ResponsiveContainer width="100%" height="100%">
            <LineChart data={series.points} margin={{ top: 8, right: 8, left: 0, bottom: 0 }}>
              <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="var(--border)" />
              <XAxis
                dataKey="day"
                type="number"
                domain={[series.from, series.to]}
                ticks={series.ticks}
                interval="preserveStartEnd"
                tickLine={false}
                tick={{ fill: 'var(--muted-foreground)' }}
                axisLine={false}
                minTickGap={32}
                tickFormatter={(day: number) => formatShortDate(trendDate(day))}
              />
              <YAxis
                tickLine={false}
                axisLine={false}
                tick={{ fill: 'var(--muted-foreground)' }}
                width={48}
                tickFormatter={(v) => formatNumber(Number(v))}
              />
              <Tooltip
                contentStyle={{
                  backgroundColor: 'var(--popover)',
                  border: '1px solid var(--border)',
                  color: 'var(--popover-foreground)',
                }}
                itemStyle={{ color: 'var(--popover-foreground)' }}
                formatter={(value) => [formatNumber(Number(value)), valueKey === 'count' ? t('metrics.count') : t('nav.users')]}
                labelFormatter={(label) => formatCalendarDate(trendDate(Number(label)))}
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
