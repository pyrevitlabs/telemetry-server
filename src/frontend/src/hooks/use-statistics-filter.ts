import { useMemo } from 'react'

import { previousRange } from '@/core/utils/date-range'
import { useFiltersStore } from '@/stores/filters-store'

export function useStatisticsFilter(scope: 'commands' | 'events' = 'commands') {
  const fromUtc = useFiltersStore((state) => state.range.fromUtc)
  const toUtc = useFiltersStore((state) => state.range.toUtc)
  const revitVersion = useFiltersStore((state) => state.revitVersion)
  const extensionId = useFiltersStore((state) => state.extensionId)
  const commandId = useFiltersStore((state) => state.commandId)
  const eventType = useFiltersStore((state) => state.eventType)
  const username = useFiltersStore((state) => state.username)
  const preset = useFiltersStore((state) => state.preset)
  const range = useFiltersStore((state) => state.range)

  const filter = useMemo(
    () => ({
      fromUtc,
      toUtc,
      ...(revitVersion ? { revitVersion } : {}),
      ...(scope === 'commands' && extensionId ? { extensionId } : {}),
      ...(scope === 'commands' && commandId ? { commandId } : {}),
      ...(scope === 'events' && eventType ? { eventType } : {}),
      ...(username ? { username } : {}),
    }),
    [commandId, eventType, extensionId, fromUtc, revitVersion, scope, toUtc, username],
  )

  const previous = previousRange(range)
  const previousFilter = previous && { ...filter, ...previous }

  return { filter, previousFilter, range, preset }
}
