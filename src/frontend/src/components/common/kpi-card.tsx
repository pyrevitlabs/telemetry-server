import { TrendingDown, TrendingUp } from 'lucide-react'
import { useTranslation } from 'react-i18next'

import { Card, CardContent, CardHeader, CardTitle } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'
import { getFormatters } from '@/core/utils/format'
import { cn } from '@/lib/utils'

interface KpiCardProps {
  label: string
  value?: number | null
  changePercent?: number | null
  hint?: string
  loading?: boolean
}

export function KpiCard({ label, value, changePercent, hint, loading }: KpiCardProps) {
  const { t, i18n } = useTranslation()
  const { formatChangePercent, formatNumber } = getFormatters(i18n.resolvedLanguage)
  const positive = (changePercent ?? 0) > 0
  const negative = (changePercent ?? 0) < 0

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
            <p className="text-3xl font-semibold tracking-tight">{formatNumber(value)}</p>
            {changePercent != null ? (
              <p
                className={cn(
                  'flex items-center gap-1 text-sm font-medium',
                  positive && 'text-success',
                  negative && 'text-destructive',
                  !positive && !negative && 'text-muted-foreground',
                )}
              >
                {positive ? <TrendingUp className="size-3.5" /> : null}
                {negative ? <TrendingDown className="size-3.5" /> : null}
                {formatChangePercent(changePercent)}
              </p>
            ) : hint ? (
              <p className="text-sm text-muted-foreground">{hint}</p>
            ) : (
              <p className="text-sm text-muted-foreground">{t('metrics.previousPeriod')}</p>
            )}
          </>
        )}
      </CardContent>
    </Card>
  )
}
