import { useMemo } from 'react'

import { useFiltersStore } from '@/stores/filters-store'

export function useStatisticsFilter() {
  const fromUtc = useFiltersStore((state) => state.range.fromUtc)
  const toUtc = useFiltersStore((state) => state.range.toUtc)
  const revitVersion = useFiltersStore((state) => state.revitVersion)
  const extensionId = useFiltersStore((state) => state.extensionId)
  const commandId = useFiltersStore((state) => state.commandId)
  const username = useFiltersStore((state) => state.username)
  const preset = useFiltersStore((state) => state.preset)
  const range = useFiltersStore((state) => state.range)

  const filter = useMemo(
    () => ({
      fromUtc,
      toUtc,
      ...(revitVersion ? { revitVersion } : {}),
      ...(extensionId ? { extensionId } : {}),
      ...(commandId ? { commandId } : {}),
      ...(username ? { username } : {}),
    }),
    [commandId, extensionId, fromUtc, revitVersion, toUtc, username],
  )

  return { filter, range, preset }
}
