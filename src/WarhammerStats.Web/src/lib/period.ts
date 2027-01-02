import { useSearchParams } from 'react-router'
import { addDays, todayInTashkent } from './dates'

const presets = [
  { id: '30', days: 30, label: '30 дней' },
  { id: '90', days: 90, label: '3 месяца' },
  { id: 'all', days: Infinity, label: 'Всё время' },
]

const DEFAULT_ID = '90'
const CUSTOM_ID = 'dates'

export const periodOptions = [...presets, { id: CUSTOM_ID, label: 'Выбрать даты' }]

export type Period = { id: string; from: string; to: string }

export function isCustom(period: Period): boolean {
  return period.id === CUSTOM_ID
}

function readDate(params: URLSearchParams, name: string): string {
  const value = params.get(name) ?? ''
  return /^\d{4}-\d{2}-\d{2}$/.test(value) && !Number.isNaN(Date.parse(value)) ? value : ''
}

function readPeriod(params: URLSearchParams, today: string): Period {
  const id = params.get('period')
  if (id === CUSTOM_ID) return { id, from: readDate(params, 'from'), to: readDate(params, 'to') }

  const preset = presets.find((item) => item.id === id) ?? presets.find((item) => item.id === DEFAULT_ID)!
  return { id: preset.id, from: Number.isFinite(preset.days) ? addDays(today, -preset.days) : '', to: '' }
}

export function usePeriod(): Period {
  const [params] = useSearchParams()
  return readPeriod(params, todayInTashkent())
}

export function writePeriod(period: Period): URLSearchParams {
  const params = new URLSearchParams()
  if (period.id !== DEFAULT_ID) params.set('period', period.id)
  if (isCustom(period) && period.from) params.set('from', period.from)
  if (isCustom(period) && period.to) params.set('to', period.to)
  return params
}

// Dates in the wrong order still mean the days between them.
export function writeRange({ from, to }: Period): URLSearchParams {
  const [start, end] = from && to && from > to ? [to, from] : [from, to]
  const params = new URLSearchParams()
  if (start) params.set('from', start)
  if (end) params.set('to', end)
  return params
}
