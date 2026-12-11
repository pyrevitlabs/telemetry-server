import { useQuery } from '@tanstack/react-query'
import { useMatch } from 'react-router-dom'
import { useTranslation } from 'react-i18next'

import { CustomPeriodPicker } from '@/components/filters/custom-period-picker'
import { Button } from '@/components/ui/button'
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from '@/components/ui/select'
import { presetDays, type PeriodPreset } from '@/core/utils/date-range'
import { statisticsApi } from '@/services/statistics-api'
import { useFiltersStore } from '@/stores/filters-store'

const presets: Exclude<PeriodPreset, 'custom'>[] = ['7d', '30d', '90d']

export function GlobalFilters() {
  const { t } = useTranslation()
  const isEventsPage = Boolean(useMatch('/events'))
  const preset = useFiltersStore((state) => state.preset)
  const range = useFiltersStore((state) => state.range)
  const setPreset = useFiltersStore((state) => state.setPreset)
  const setCustomRange = useFiltersStore((state) => state.setCustomRange)
  const revitVersion = useFiltersStore((state) => state.revitVersion)
  const extensionId = useFiltersStore((state) => state.extensionId)
  const eventType = useFiltersStore((state) => state.eventType)
  const setRevitVersion = useFiltersStore((state) => state.setRevitVersion)
  const setExtensionId = useFiltersStore((state) => state.setExtensionId)
  const setEventType = useFiltersStore((state) => state.setEventType)
  const { fromUtc, toUtc } = range

  const optionsQuery = useQuery({
    queryKey: ['filter-options', fromUtc, toUtc],
    queryFn: ({ signal }) => statisticsApi.filterOptions({ fromUtc, toUtc }, signal),
  })

  return (
    <div className="flex flex-col gap-3 lg:flex-row lg:items-center lg:justify-between">
      <div className="flex flex-wrap gap-2">
        {presets.map((item) => (
          <Button
            key={item}
            size="sm"
            variant={preset === item ? 'default' : 'outline'}
            aria-pressed={preset === item}
            onClick={() => setPreset(item)}
          >
            {t('filters.lastDays', { count: presetDays[item] })}
          </Button>
        ))}
        <CustomPeriodPicker range={range} selected={preset === 'custom'} onApply={setCustomRange} />
      </div>

      <div className="flex flex-wrap gap-2">
        <Select
          value={revitVersion ?? 'all'}
          onValueChange={(value) => setRevitVersion(!value || value === 'all' ? null : value)}
        >
          <SelectTrigger aria-label={t('filters.revitVersion')} className="w-[180px]">
            <SelectValue placeholder={t('filters.revitVersion')} />
          </SelectTrigger>
          <SelectContent>
            <SelectItem value="all">{t('filters.allRevitVersions')}</SelectItem>
            {(optionsQuery.data?.revitVersions ?? []).map((version) => (
              <SelectItem key={version} value={version}>
                {version}
              </SelectItem>
            ))}
          </SelectContent>
        </Select>

        {isEventsPage ? (
          <Select
            value={eventType ? `event:${eventType}` : 'all'}
            onValueChange={(value) => setEventType(value.startsWith('event:') ? value.slice('event:'.length) : null)}
          >
            <SelectTrigger aria-label={t('metrics.eventType')} className="w-[180px]">
              <SelectValue>{eventType ?? t('filters.allEventTypes')}</SelectValue>
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">{t('filters.allEventTypes')}</SelectItem>
              {(optionsQuery.data?.eventTypes ?? []).map((type) => (
                <SelectItem key={type} value={`event:${type}`}>
                  {type}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        ) : (
          <Select
            value={extensionId ?? 'all'}
            onValueChange={(value) => setExtensionId(!value || value === 'all' ? null : value)}
          >
            <SelectTrigger aria-label={t('metrics.extension')} className="w-[180px]">
              <SelectValue placeholder={t('metrics.extension')} />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">{t('filters.allExtensions')}</SelectItem>
              {(optionsQuery.data?.extensionIds ?? []).map((id) => (
                <SelectItem key={id} value={id}>
                  {id}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        )}
      </div>
    </div>
  )
}
