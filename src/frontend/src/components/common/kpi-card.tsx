import { TrendingDown, TrendingUp } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { calculateChangePercent, getFormatters } from '@/core/utils/format'
import { cn } from '@/lib/utils'

interface KpiCardProps {
  label: string
  value?: number | null
  previousValue?: number
  percent?: boolean
  hint?: string
  loading?: boolean
}

export function KpiCard({ label, value, previousValue, percent, hint, loading }: KpiCardProps) {
  const { t, i18n } = useTranslation()
  const { formatChangePercent, formatNumber, formatPercent, formatPercentagePointChange } =
    getFormatters(i18n.resolvedLanguage)
  const change = value != null && previousValue != null
    ? percent ? value - previousValue : calculateChangePercent(value, previousValue)
    : undefined
  const positive = (change ?? 0) > 0
  const negative = (change ?? 0) < 0
  const formattedChange = change == null ? undefined : percent
    ? t('metrics.percentagePointChange', { change: formatPercentagePointChange(change) })
    : formatChangePercent(change)

  return (
    <Card className="border-border/70 shadow-none">
      <CardHeader className="pb-2">
        <CardTitle className="text-sm font-medium text-muted-foreground">{label}</CardTitle>
      </CardHeader>
      <CardContent className="space-y-2">
        {loading ? (
          <>
            <Skeleton className="h-8 w-24" />
            <Skeleton className="h-4 w-16" />
          </>
        ) : (
          <>
            <p className="text-3xl font-semibold tracking-tight">
              {percent ? formatPercent(value) : formatNumber(value)}
            </p>
            {change !== undefined || hint ? (
              <div className="flex items-baseline gap-x-2">
                {formattedChange != null ? (
                  <p
                    className={cn(
                      'flex shrink-0 items-center gap-1 text-sm font-medium',
                      positive && 'text-success',
                      negative && 'text-destructive',
                      !positive && !negative && 'text-muted-foreground',
                    )}
                  >
                    {positive ? <TrendingUp className="size-3.5" /> : null}
                    {negative ? <TrendingDown className="size-3.5" /> : null}
                    {formattedChange}
                  </p>
                ) : change === null ? (
                  <p className="text-sm text-muted-foreground">{t('metrics.previousPeriodZero')}</p>
                ) : null}
                {hint ? <p className="ml-auto text-right text-xs text-muted-foreground">{hint}</p> : null}
              </div>
            ) : null}
          </>
        )}
      </CardContent>
    </Card>
  )
}
