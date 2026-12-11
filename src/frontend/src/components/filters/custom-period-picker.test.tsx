// @vitest-environment jsdom

import { act } from 'react'
import { createRoot } from 'react-dom/client'
import { expect, test, vi } from 'vitest'

import { CustomPeriodPicker } from '@/components/filters/custom-period-picker'
import i18n from '@/i18n'

function button(label: string): HTMLButtonElement {
  const match = [...document.querySelectorAll('button')].find((item) => item.textContent === label)
  if (!match) throw new Error(`Missing button: ${label}`)
  return match
}

function changeDate(label: string, value: string) {
  const match = [...document.querySelectorAll('label')].find((item) => item.textContent === label)
  const input = match?.querySelector('input')
  if (!input) throw new Error(`Missing date field: ${label}`)

  const setValue = Object.getOwnPropertyDescriptor(HTMLInputElement.prototype, 'value')?.set
  setValue?.call(input, value)
  input.dispatchEvent(new Event('change', { bubbles: true }))
}

test('applies a historical range only after both dates are valid', async () => {
  await i18n.changeLanguage('en')
  vi.stubGlobal('IS_REACT_ACT_ENVIRONMENT', true)
  const onApply = vi.fn()
  const container = document.body.appendChild(document.createElement('div'))
  const root = createRoot(container)

  try {
    await act(() => {
      root.render(
        <CustomPeriodPicker
          range={{ fromUtc: '2026-11-09', toUtc: '2026-12-08' }}
          selected={false}
          onApply={onApply}
        />,
      )
    })

    await act(() => button('Custom range').click())
    await act(() => changeDate('End date', '2025-03-01'))
    expect(document.querySelector('[role="status"]')?.textContent).toContain('End date must be on or after')
    expect(button('Apply').disabled).toBe(true)

    await act(() => changeDate('Start date', '2024-01-01'))
    expect(onApply).not.toHaveBeenCalled()
    await act(() => button('Apply').click())

    expect(onApply).toHaveBeenCalledWith({ fromUtc: '2024-01-01', toUtc: '2025-03-01' })
  } finally {
    await act(() => root.unmount())
    container.remove()
    vi.unstubAllGlobals()
  }
})
