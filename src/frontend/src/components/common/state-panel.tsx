import type { ReactNode } from 'react'
import { useTranslation } from 'react-i18next'

import { Card, CardContent } from '@/components/ui/card'
import { Skeleton } from '@/components/ui/skeleton'

export function LoadingBlock({ rows = 4 }: { rows?: number }) {
  return (
    <div className="space-y-3">
      {Array.from({ length: rows }).map((_, index) => (
        <Skeleton key={index} className="h-10 w-full" />
      ))}
    </div>
  )
}

export function EmptyState({ title, description }: { title: string; description?: string }) {
  return (
    <Card className="border-dashed shadow-none">
      <CardContent className="py-10 text-center">
        <p className="font-medium">{title}</p>
        {description ? <p className="mt-1 text-sm text-muted-foreground">{description}</p> : null}
      </CardContent>
    </Card>
  )
}

export function ErrorState({ message, action }: { message: string; action?: ReactNode }) {
  const { t } = useTranslation()
  return (
    <Card className="border-destructive/40 shadow-none">
      <CardContent className="flex flex-col items-start gap-3 py-6 md:flex-row md:items-center md:justify-between">
        <div>
          <p className="font-medium text-destructive">{t('errors.title')}</p>
          <p className="text-sm text-muted-foreground">{message}</p>
        </div>
        {action}
      </CardContent>
    </Card>
  )
}
