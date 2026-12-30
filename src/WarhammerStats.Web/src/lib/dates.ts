const DAY_MS = 24 * 60 * 60 * 1000
const SATURDAY = 6

// Dates are "YYYY-MM-DD" strings, as in the API. They are handled in UTC so that no time zone shifts them.
function toDate(iso: string): Date {
  return new Date(`${iso}T00:00:00Z`)
}

export function todayInTashkent(): string {
  return new Intl.DateTimeFormat('en-CA', { timeZone: 'Asia/Tashkent' }).format(new Date())
}

export function addDays(iso: string, days: number): string {
  return new Date(toDate(iso).getTime() + days * DAY_MS).toISOString().slice(0, 10)
}

export function endOfNextMonth(iso: string): string {
  const date = toDate(iso)
  return new Date(Date.UTC(date.getUTCFullYear(), date.getUTCMonth() + 2, 0)).toISOString().slice(0, 10)
}

export function monthAndYear(iso: string): string {
  return `${format(iso, { month: 'long' })} ${iso.slice(0, 4)}`
}

export function isSaturday(iso: string): boolean {
  return toDate(iso).getUTCDay() === SATURDAY
}

function isSunday(iso: string): boolean {
  return toDate(iso).getUTCDay() === 0
}

export function gameDaysBetween(from: string, to: string): string[] {
  const days: string[] = []
  for (let day = from; day <= to; day = addDays(day, 1)) {
    if (isSaturday(day) || isSunday(day)) days.push(day)
  }
  return days
}

function format(iso: string, options: Intl.DateTimeFormatOptions): string {
  return new Intl.DateTimeFormat('ru-RU', { ...options, timeZone: 'UTC' }).format(toDate(iso))
}

export function weekday(iso: string): string {
  return format(iso, { weekday: 'long' })
}

export function weekdayAccusative(iso: string): string {
  return weekday(iso).replace(/а$/, 'у')
}

export function dayAndMonth(iso: string): string {
  return format(iso, { day: 'numeric', month: 'long' }).replace(' ', '\u00a0')
}

export function dayMonthYear(iso: string): string {
  const year = iso.slice(0, 4)
  return year === todayInTashkent().slice(0, 4) ? dayAndMonth(iso) : `${dayAndMonth(iso)} ${year}`
}

export function shortDate(iso: string): string {
  return format(iso, { day: 'numeric', month: 'short' }).replace('.', '')
}
