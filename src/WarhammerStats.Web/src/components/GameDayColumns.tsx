import { useState } from 'react'
import { dayMonthYear, shortDate, weekday } from '../lib/dates'
import { plural } from '../lib/plural'

const PLOT_HEIGHT = 176
const TICK_STEP = 2

type GameDayColumnsProps = {
  days: { date: string; count: number }[]
}

function dayLabel(date: string): string {
  return `${weekday(date)}, ${dayMonthYear(date)}`
}

function gamesText(count: number): string {
  return plural(count, ['игра', 'игры', 'игр'])
}

export function GameDayColumns({ days }: GameDayColumnsProps) {
  const [activeIndex, setActiveIndex] = useState<number | null>(null)

  const top = Math.ceil(Math.max(...days.map((day) => day.count), 1) / TICK_STEP) * TICK_STEP
  const ticks = Array.from({ length: top / TICK_STEP + 1 }, (_, index) => index * TICK_STEP)
  const labelEvery = Math.ceil(days.length / 5)
  const active = activeIndex === null ? undefined : days[activeIndex]

  return (
    <div>
      <p className="h-6 text-sm text-muted" aria-hidden="true">
        {active && (
          <>
            <strong className="text-ink">{gamesText(active.count)}</strong>, {dayLabel(active.date)}
          </>
        )}
      </p>
      <div className="relative ml-7" style={{ height: PLOT_HEIGHT }}>
        {ticks.map((tick) => (
          <div key={tick} className="absolute inset-x-0 border-t border-line" style={{ bottom: (tick / top) * PLOT_HEIGHT }}>
            <span className="absolute -left-7 w-5 -translate-y-1/2 text-right text-xs text-muted tabular-nums">{tick}</span>
          </div>
        ))}
        <div className="absolute inset-0 flex" onPointerLeave={() => setActiveIndex(null)}>
          {days.map((day, index) => (
            <button
              key={day.date}
              type="button"
              aria-label={`${dayLabel(day.date)}: ${gamesText(day.count)}`}
              onPointerEnter={() => setActiveIndex(index)}
              onFocus={() => setActiveIndex(index)}
              onBlur={() => setActiveIndex(null)}
              className="flex h-full min-w-0 flex-1 cursor-default items-end justify-center"
            >
              <span
                className={`w-2/3 max-w-6 ${index === activeIndex ? 'bg-accent' : 'bg-mark'}`}
                style={{ height: `${(day.count / top) * 100}%` }}
              />
            </button>
          ))}
        </div>
      </div>
      <div className="ml-7 flex pt-1.5 text-xs text-muted" aria-hidden="true">
        {days.map((day, index) => (
          <span key={day.date} className="flex min-w-0 flex-1 justify-center overflow-visible whitespace-nowrap">
            {index % labelEvery === 0 && shortDate(day.date)}
          </span>
        ))}
      </div>
      <details className="mt-4 text-sm">
        <summary className="cursor-pointer text-muted hover:text-ink">Показать таблицей</summary>
        <table className="mt-2 w-full max-w-sm">
          <thead className="text-left text-muted">
            <tr>
              <th className="px-3 py-1 font-normal">Игродень</th>
              <th className="px-3 py-1 text-right font-normal">Игр</th>
            </tr>
          </thead>
          <tbody>
            {days.map((day) => (
              <tr key={day.date} className="odd:bg-raised">
                <td className="px-3 py-1 first-letter:uppercase">{dayLabel(day.date)}</td>
                <td className="px-3 py-1 text-right tabular-nums">{day.count}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </details>
    </div>
  )
}
