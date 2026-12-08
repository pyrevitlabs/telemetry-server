import { CalendarDays } from 'lucide-react'
import { useState } from 'react'

import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Popover, PopoverContent, PopoverTitle, PopoverTrigger } from '@/components/ui/popover'
import { isValidRange, periodLabel, type DateRangeUtc } from '@/core/utils/date-range'

interface CustomPeriodPickerProps {
  range: DateRangeUtc
  selected: boolean
  onApply: (range: DateRangeUtc) => void
}

export function CustomPeriodPicker({ range, selected, onApply }: CustomPeriodPickerProps) {
  const [open, setOpen] = useState(false)
  const [draft, setDraft] = useState(range)
  const valid = isValidRange(draft)
  const reversed = draft.fromUtc !== '' && draft.toUtc !== '' && draft.fromUtc > draft.toUtc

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
          {selected ? periodLabel('custom', range) : 'Custom range'}
        </Button>
      </PopoverTrigger>
      <PopoverContent align="start" aria-label="Custom date range">
        <PopoverTitle>Custom range (UTC)</PopoverTitle>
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
            Start date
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
            End date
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
              End date must be on or after the start date.
            </p>
          )}
          <div className="flex justify-end gap-2">
            <Button type="button" size="sm" variant="outline" onClick={() => setOpen(false)}>
              Cancel
            </Button>
            <Button type="submit" size="sm" disabled={!valid}>
              Apply
            </Button>
          </div>
        </form>
      </PopoverContent>
    </Popover>
  )
}
