import { Link } from 'react-router-dom'
import { useTranslation } from 'react-i18next'

import { EmptyState, ErrorState, LoadingBlock } from '@/components/common/state-panel'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import {
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableHeader,
  TableRow,
} from '@/components/ui/table'
import { getErrorMessage } from '@/core/api/api-error'
import { getFormatters } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { useStatisticsList } from '@/hooks/use-statistics-list'
import { statisticsApi } from '@/services/statistics-api'

export function UsersPage() {
  const { t, i18n } = useTranslation()
  const { formatDateTime, formatNumber } = getFormatters(i18n.resolvedLanguage)
  const { filter } = useStatisticsFilter()
  const { search, setSearch, page, setPage, totalPages, query } = useStatisticsList(
    'users',
    filter,
    statisticsApi.users,
  )

  if (query.isError) {
    return <ErrorState message={getErrorMessage(query.error)} />
  }

  return (
    <div className="space-y-4">
      <Input
        placeholder={t('users.search')}
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        className="max-w-sm"
      />

      {query.isLoading ? <LoadingBlock /> : null}
      {!query.isLoading && (query.data?.items.length ?? 0) === 0 ? (
        <EmptyState title={t('users.empty')} />
      ) : null}

      {(query.data?.items.length ?? 0) > 0 ? (
        <div className="overflow-x-auto rounded-xl border">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>{t('metrics.username')}</TableHead>
                <TableHead>{t('metrics.totalExecutions')}</TableHead>
                <TableHead>{t('metrics.uniqueExtensions')}</TableHead>
                <TableHead>{t('metrics.uniqueCommands')}</TableHead>
                <TableHead>{t('metrics.lastActivity')}</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {query.data?.items.map((item) => (
                <TableRow key={item.username}>
                  <TableCell>
                    <Link
                      className="font-medium text-primary hover:underline"
                      to={`/users/${encodeURIComponent(item.username)}`}
                    >
                      {item.username}
                    </Link>
                  </TableCell>
                  <TableCell>{formatNumber(item.executionCount)}</TableCell>
                  <TableCell>{formatNumber(item.uniqueExtensions)}</TableCell>
                  <TableCell>{formatNumber(item.uniqueCommands)}</TableCell>
                  <TableCell>{formatDateTime(item.lastActivityUtc)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      ) : null}

      <div className="flex items-center justify-end gap-2">
        <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
          {t('common.previous')}
        </Button>
        <span className="text-sm text-muted-foreground">
          {t('common.page', { page, totalPages })}
        </span>
        <Button
          variant="outline"
          size="sm"
          disabled={query.isPlaceholderData || page >= totalPages}
          onClick={() => setPage((p) => p + 1)}
        >
          {t('common.next')}
        </Button>
      </div>
    </div>
  )
}
