import { useState, type FormEvent } from 'react'
import type { GameDay } from '../api/types'
import { Field } from '../components/Field'
import { dayAndMonth, monthAndYear, todayInTashkent, weekday } from '../lib/dates'
import { plural } from '../lib/plural'
import { addGameDay, useGameDays, useRegistrations } from '../store'
import { GameDayEditor } from './GameDayEditor'

export function GameDayManager() {
  const days = useGameDays()
  const registrations = useRegistrations()
  const [edited, setEdited] = useState<GameDay | null>(null)

  const months = [...new Set(days.map((day) => day.date.slice(0, 7)))]
  const countGames = (date: string) => registrations.filter((game) => game.gameDate === date).length

  return (
    <>
      <title>Игродни | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Игродни</h2>
      <p className="mt-1 max-w-3xl text-muted">
        Суббота и воскресенье добавляются сами до конца следующего месяца. Отменённые дни игроки не видят.
      </p>
      {months.map((month) => (
        <section key={month} className="mt-8">
          <h3 className="text-2xl first-letter:uppercase">{monthAndYear(`${month}-01`)}</h3>
          <ul className="mt-3">
            {days
              .filter((day) => day.date.startsWith(month))
              .map((day) => (
                <DayRow key={day.date} day={day} games={countGames(day.date)} onEdit={() => setEdited(day)} />
              ))}
          </ul>
        </section>
      ))}
      <NewDay days={days} />
      {edited && <GameDayEditor day={edited} games={countGames(edited.date)} onClose={() => setEdited(null)} />}
    </>
  )
}

function DayRow({ day, games, onEdit }: { day: GameDay; games: number; onEdit: () => void }) {
  const gamesText = games > 0 ? plural(games, ['игра', 'игры', 'игр']) : 'Записей нет'
  return (
    <li className="flex items-center justify-between gap-4 px-3 py-2.5 odd:bg-raised">
      <div className="min-w-0">
        <p className={day.isCancelled ? 'text-muted' : ''}>
          <span className={`font-medium ${day.isCancelled ? 'line-through' : ''}`}>{dayAndMonth(day.date)}</span>, {weekday(day.date)}
        </p>
        {day.isCancelled ? (
          <p className="text-sm wrap-anywhere text-muted">Отменён{day.comment && `: ${day.comment}`}</p>
        ) : (
          day.title && <p className="font-semibold wrap-anywhere text-accent">{day.title}</p>
        )}
        <p className="text-sm text-muted">
          {gamesText}
          {!day.isCancelled && !day.isBookingOpen && ', запись закрыта'}
        </p>
      </div>
      <button type="button" onClick={onEdit} aria-label={`Изменить ${dayAndMonth(day.date)}`} className="button-quiet shrink-0">
        Изменить
      </button>
    </li>
  )
}

function NewDay({ days }: { days: GameDay[] }) {
  const [error, setError] = useState('')

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const date = String(new FormData(event.currentTarget).get('date'))
    const existing = days.find((day) => day.date === date)
    if (existing) return setError(existing.isCancelled ? 'Этот день уже есть, но отменён. Верните его в списке.' : 'Этот день уже есть.')

    addGameDay(date)
    setError('')
    event.currentTarget.reset()
  }

  return (
    <form onSubmit={submit} className="mt-12 border-t-4 border-accent pt-4">
      <h3 className="text-3xl">Новый день</h3>
      <div className="mt-5 grid items-end gap-5 sm:grid-cols-[14rem_auto] sm:justify-start">
        <Field label="Дата" id="date">
          <input id="date" name="date" type="date" min={todayInTashkent()} required className="field" />
        </Field>
        <button type="submit" className="button-primary">
          Добавить день
        </button>
      </div>
      <p role="alert" className="mt-2 text-accent empty:hidden">
        {error}
      </p>
    </form>
  )
}
