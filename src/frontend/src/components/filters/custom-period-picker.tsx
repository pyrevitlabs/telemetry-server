import { CalendarDays } from 'lucide-react'
import { useState } from 'react'
import { useTranslation } from 'react-i18next'

import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Popover, PopoverContent, PopoverTitle, PopoverTrigger } from '@/components/ui/popover'
import { isValidRange, type DateRangeUtc } from '@/core/utils/date-range'
import { getFormatters } from '@/core/utils/format'

interface CustomPeriodPickerProps {
  range: DateRangeUtc
  selected: boolean
  onApply: (range: DateRangeUtc) => void
}

export function CustomPeriodPicker({ range, selected, onApply }: CustomPeriodPickerProps) {
  const { t, i18n } = useTranslation()
  const { formatCalendarDate } = getFormatters(i18n.resolvedLanguage)
  const [open, setOpen] = useState(false)
  const [draft, setDraft] = useState(range)
  const valid = isValidRange(draft)
  const reversed = draft.fromUtc !== '' && draft.toUtc !== '' && draft.fromUtc > draft.toUtc

  let label = t('filters.customRange')
  if (selected) {
    const from = formatCalendarDate(range.fromUtc)
    label = range.fromUtc === range.toUtc ? from : `${from} → ${formatCalendarDate(range.toUtc)}`
  }

  return (
    <Popover
      open={open}
      onOpenChange={(next) => {
        if (next) setDraft(range)
        setOpen(next)
      }}
    >
      <PopoverTrigger asChild>
        <Button size="sm" variant={selected ? 'default' : 'outline'}>
          <CalendarDays />
          {label}
        </Button>
      </PopoverTrigger>
      <PopoverContent align="start" aria-label={t('filters.customDateRange')}>
        <PopoverTitle>{t('filters.customRangeUtc')}</PopoverTitle>
        <form
          className="space-y-3"
          onSubmit={(event) => {
            event.preventDefault()
            if (!valid) return
            onApply(draft)
            setOpen(false)
          }}
        >
          <label className="grid gap-1">
            {t('filters.startDate')}
            <Input
              type="date"
              required
              min="0001-01-01"
              max="9999-12-31"
              value={draft.fromUtc}
              onChange={(event) => setDraft({ ...draft, fromUtc: event.target.value })}
            />
          </label>
          <label className="grid gap-1">
            {t('filters.endDate')}
            <Input
              type="date"
              required
              min="0001-01-01"
              max="9999-12-31"
              value={draft.toUtc}
              aria-invalid={reversed}
              aria-describedby={reversed ? 'period-range-error' : undefined}
              onChange={(event) => setDraft({ ...draft, toUtc: event.target.value })}
            />
          </label>
          {reversed && (
            <p id="period-range-error" role="status" className="text-sm text-destructive">
              {t('filters.reversedRange')}
            </p>
          )}
          <div className="flex justify-end gap-2">
            <Button type="button" size="sm" variant="outline" onClick={() => setOpen(false)}>
              {t('common.cancel')}
            </Button>
            <Button type="submit" size="sm" disabled={!valid}>
              {t('common.apply')}
            </Button>
          </div>
        </form>
      </PopoverContent>
    </Popover>
  )
}
