import { type ChangeEvent, type FocusEvent, useEffect, useRef } from 'react'
import { isCustom, type Period, periodOptions } from '../lib/period'

type PeriodPickerProps = {
  period: Period
  // The days that can have games, for the calendar and for the first look at the date fields.
  firstDay: string
  lastDay: string
  onChange: (period: Period) => void
}

export function PeriodPicker({ period, firstDay, lastDay, onChange }: PeriodPickerProps) {
  // The date fields start from the period on the screen, so opening them changes nothing in the list.
  function select(id: string) {
    onChange({ id, from: period.from || firstDay, to: period.to || lastDay })
  }

  return (
    <div className="grid gap-3 max-sm:w-full">
      <div role="group" aria-label="Период" className="grid grid-cols-2 gap-2 sm:flex lg:justify-end">
        {periodOptions.map((option) => (
          <button
            key={option.id}
            type="button"
            aria-pressed={option.id === period.id}
            onClick={() => select(option.id)}
            className="choice"
          >
            {option.label}
          </button>
        ))}
      </div>
      {isCustom(period) && (
        <div className="grid grid-cols-2 gap-2 sm:flex lg:justify-end sm:gap-4">
          <DateField label="С" value={period.from} min={firstDay} max={lastDay} onChange={(from) => onChange({ ...period, from })} />
          <DateField label="По" value={period.to} min={firstDay} max={lastDay} onChange={(to) => onChange({ ...period, to })} />
        </div>
      )}
    </div>
  )
}

type DateFieldProps = {
  label: string
  value: string
  min: string
  max: string
  onChange: (value: string) => void
}

// While a date is typed the browser reports an empty value, then years like 0002 and 0020.
function isUnfinished({ value, validity }: HTMLInputElement): boolean {
  return validity.badInput || (value !== '' && value < '2000')
}

// The field keeps its own text: writing the value back on every key would erase a half-typed date.
function DateField({ label, value, min, max, onChange }: DateFieldProps) {
  const input = useRef<HTMLInputElement>(null)

  // The "back" button changes the period without touching the field.
  useEffect(() => {
    if (input.current && input.current.value !== value) input.current.value = value
  }, [value])

  function change(event: ChangeEvent<HTMLInputElement>) {
    if (!isUnfinished(event.target)) onChange(event.target.value)
  }

  function restoreUnfinished(event: FocusEvent<HTMLInputElement>) {
    if (isUnfinished(event.target)) event.target.value = value
  }

  return (
    <label className="items-center gap-2 text-muted max-sm:text-sm sm:flex">
      {label}
      <input
        ref={input}
        type="date"
        defaultValue={value}
        min={min}
        max={max}
        onChange={change}
        onBlur={restoreUnfinished}
        className="field max-sm:mt-1 sm:w-44"
      />
    </label>
  )
}
