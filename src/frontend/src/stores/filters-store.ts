import { create } from 'zustand'

import { type DateRangeUtc, type PeriodPreset, isValidRange, presetRange } from '@/core/utils/date-range'

export interface FiltersState {
  preset: PeriodPreset
  range: DateRangeUtc
  revitVersion: string | null
  extensionId: string | null
  commandId: string | null
  eventType: string | null
  username: string | null
  setPreset: (preset: Exclude<PeriodPreset, 'custom'>) => void
  setCustomRange: (range: DateRangeUtc) => void
  setRevitVersion: (value: string | null) => void
  setExtensionId: (value: string | null) => void
  setCommandId: (value: string | null) => void
  setEventType: (value: string | null) => void
  setUsername: (value: string | null) => void
  hydrateFromSearchParams: (params: URLSearchParams) => void
  toSearchParams: () => URLSearchParams
  toQueryFilter: () => {
    fromUtc: string
    toUtc: string
    revitVersion?: string
    extensionId?: string
    commandId?: string
    eventType?: string
    username?: string
  }
}

const initialRange = presetRange('30d')

export const useFiltersStore = create<FiltersState>((set, get) => ({
  preset: '30d',
  range: initialRange,
  revitVersion: null,
  extensionId: null,
  commandId: null,
  eventType: null,
  username: null,

  setPreset: (preset) => set({ preset, range: presetRange(preset) }),

  setCustomRange: (range) => {
    if (isValidRange(range)) set({ preset: 'custom', range })
  },

  setRevitVersion: (revitVersion) => set({ revitVersion }),
  setExtensionId: (extensionId) => set({ extensionId }),
  setCommandId: (commandId) => set({ commandId }),
  setEventType: (eventType) => set({ eventType }),
  setUsername: (username) => set({ username }),

  hydrateFromSearchParams: (params) => {
    const presetParam = params.get('period')
    const range = { fromUtc: params.get('from') ?? '', toUtc: params.get('to') ?? '' }
    const next: Partial<FiltersState> = {
      revitVersion: params.get('revit') || null,
      extensionId: params.get('extension') || null,
      commandId: params.get('command') || null,
      eventType: params.get('eventType') || null,
      username: params.get('user') || null,
    }

    if (presetParam === '7d' || presetParam === '30d' || presetParam === '90d') {
      next.preset = presetParam
      next.range = presetRange(presetParam)
    } else if (isValidRange(range)) {
      next.preset = 'custom'
      next.range = range
    }

    set(next)
  },

  toSearchParams: () => {
    const state = get()
    const params = new URLSearchParams()
    if (state.preset === 'custom') {
      params.set('period', 'custom')
      params.set('from', state.range.fromUtc)
      params.set('to', state.range.toUtc)
    } else {
      params.set('period', state.preset)
    }
    if (state.revitVersion) params.set('revit', state.revitVersion)
    if (state.extensionId) params.set('extension', state.extensionId)
    if (state.commandId) params.set('command', state.commandId)
    if (state.eventType) params.set('eventType', state.eventType)
    if (state.username) params.set('user', state.username)
    return params
  },

  toQueryFilter: () => {
    const state = get()
    return {
      fromUtc: state.range.fromUtc,
      toUtc: state.range.toUtc,
      ...(state.revitVersion ? { revitVersion: state.revitVersion } : {}),
      ...(state.extensionId ? { extensionId: state.extensionId } : {}),
      ...(state.commandId ? { commandId: state.commandId } : {}),
      ...(state.eventType ? { eventType: state.eventType } : {}),
      ...(state.username ? { username: state.username } : {}),
    }
  },
}))
