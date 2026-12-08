import { useQuery } from '@tanstack/react-query'
import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'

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
import { formatNumber, formatPercent } from '@/core/utils/format'
import { useStatisticsFilter } from '@/hooks/use-statistics-filter'
import { statisticsApi } from '@/services/statistics-api'

export function CommandsPage() {
  const { filter } = useStatisticsFilter()
  const [search, setSearch] = useState('')
  const [page, setPage] = useState(1)
  const pageSize = 20

  useEffect(() => {
    setPage(1)
  }, [filter, search])

  const query = useQuery({
    queryKey: ['commands', filter, search, page],
    queryFn: ({ signal }) =>
      statisticsApi.commands(filter, { page, pageSize, search, sortBy: 'executions' }, signal),
  })

  if (query.isError) {
    return <ErrorState message={getErrorMessage(query.error)} />
  }

  const totalPages = Math.max(1, Math.ceil((query.data?.totalCount ?? 0) / pageSize))

  return (
    <div className="space-y-4">
      <Input
        placeholder="Search commands..."
        value={search}
        onChange={(event) => setSearch(event.target.value)}
        className="max-w-sm"
      />

      {query.isLoading ? <LoadingBlock /> : null}
      {!query.isLoading && (query.data?.items.length ?? 0) === 0 ? (
        <EmptyState title="No commands found" />
      ) : null}

      {(query.data?.items.length ?? 0) > 0 ? (
        <div className="overflow-x-auto rounded-xl border">
          <Table>
            <TableHeader>
              <TableRow>
                <TableHead>Command Name</TableHead>
                <TableHead>Extension</TableHead>
                <TableHead>Executions</TableHead>
                <TableHead>Unique Users</TableHead>
                <TableHead>Success Count</TableHead>
                <TableHead>Error Count</TableHead>
                <TableHead>Success Rate</TableHead>
              </TableRow>
            </TableHeader>
            <TableBody>
              {query.data?.items.map((item) => (
                <TableRow key={item.commandId}>
                  <TableCell>
                    <Link
                      className="font-medium text-primary hover:underline"
                      to={`/commands/${encodeURIComponent(item.commandId)}`}
                    >
                      {item.commandName || item.commandId}
                    </Link>
                  </TableCell>
                  <TableCell>{item.extensionId}</TableCell>
                  <TableCell>{formatNumber(item.executionCount)}</TableCell>
                  <TableCell>{formatNumber(item.uniqueUsers)}</TableCell>
                  <TableCell>{formatNumber(item.successCount)}</TableCell>
                  <TableCell>{formatNumber(item.errorCount)}</TableCell>
                  <TableCell>{formatPercent(item.successRate)}</TableCell>
                </TableRow>
              ))}
            </TableBody>
          </Table>
        </div>
      ) : null}

      <div className="flex items-center justify-end gap-2">
        <Button variant="outline" size="sm" disabled={page <= 1} onClick={() => setPage((p) => p - 1)}>
          Previous
        </Button>
        <span className="text-sm text-muted-foreground">
          Page {page} / {totalPages}
        </span>
        <Button
          variant="outline"
          size="sm"
          disabled={page >= totalPages}
          onClick={() => setPage((p) => p + 1)}
        >
          Next
        </Button>
      </div>
    </div>
  )
}
