import { useEffect, useState } from 'react'
import { useSearchParams } from 'react-router'
import { tables, upcomingDays } from '../api/mock'
import { describeSystem } from '../api/referenceData'
import type { ClubTable, Registration } from '../api/types'
import { Board } from '../components/Board'
import { BoardLegend } from '../components/BoardLegend'
import { BookingDialog, type BookingTarget } from '../components/BookingDialog'
import { PlayerNames } from '../components/PlayerNames'
import { dayAndMonth, weekday } from '../lib/dates'
import { cancelMine, isMine, isSeekingOpponent, useRegistrations } from '../store'

const filters = [
  { id: 'all', label: 'Все' },
  { id: 'free', label: 'Свободные' },
  { id: 'seeking', label: 'Ищут соперника' },
] as const

type FilterId = (typeof filters)[number]['id']

export function BookingPage() {
  const registrations = useRegistrations()
  const [params, setParams] = useSearchParams()
  const [filter, setFilter] = useState<FilterId>('all')
  const [message, setMessage] = useState('')

  const requestedDay = params.get('date')
  const day = upcomingDays.find((item) => item === requestedDay) ?? upcomingDays[0]!
  const games = new Map(registrations.filter((game) => game.gameDate === day).map((game) => [game.tableNumber, game]))

  const requestedTable = Number(params.get('table'))
  const target = tables.some((table) => table.number === requestedTable) ? toTarget(day, requestedTable, games.get(requestedTable)) : null

  useEffect(() => {
    if (!message) return
    const timer = setTimeout(() => setMessage(''), 6000)
    return () => clearTimeout(timer)
  }, [message])

  const visibleTables = tables.filter((table) => {
    const game = games.get(table.number)
    if (filter === 'free') return !game
    if (filter === 'seeking') return game && isSeekingOpponent(game)
    return true
  })

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <title>Запись на игру | Warhammer Tashkent</title>
      <h1 className="text-5xl md:text-6xl">Запись на игру</h1>

      <div role="group" aria-label="День игры" className="mt-6 grid grid-cols-2 gap-2 md:grid-cols-4">
        {upcomingDays.map((item) => {
          const freeCount = tables.length - registrations.filter((game) => game.gameDate === item).length
          return (
            <button
              key={item}
              type="button"
              aria-pressed={item === day}
              onClick={() => setParams({ date: item })}
              className="choice py-3 text-left"
            >
              <span className="block text-sm first-letter:uppercase">{weekday(item)}</span>
              <span className="block font-display text-3xl leading-tight font-extrabold text-ink">{dayAndMonth(item)}</span>
              <span className="block text-sm text-accent">Свободно: {freeCount}</span>
            </button>
          )
        })}
      </div>

      <div className="mt-6 flex flex-wrap items-center justify-between gap-x-8 gap-y-4">
        <div role="group" aria-label="Какие столы показать" className="flex flex-wrap gap-2">
          {filters.map((item) => (
            <button
              key={item.id}
              type="button"
              aria-pressed={item.id === filter}
              onClick={() => setFilter(item.id)}
              className="choice px-3 text-sm sm:px-4 sm:text-base"
            >
              {item.label}
            </button>
          ))}
        </div>
        <BoardLegend />
      </div>

      {visibleTables.length > 0 ? (
        <ul className="mt-6 grid gap-x-10 gap-y-6 border-t-4 border-accent pt-6 lg:grid-cols-2">
          {visibleTables.map((table) => (
            <TableRow
              key={table.number}
              table={table}
              game={games.get(table.number)}
              onSelect={() => setParams({ date: day, table: String(table.number) })}
            />
          ))}
        </ul>
      ) : (
        <p className="mt-10 text-muted">
          {filter === 'free' ? 'На этот день все столы заняты. Посмотрите другой день.' : 'Сейчас никто не ищет соперника. Займите свободный стол и откройте место сами.'}
        </p>
      )}

      {target && (
        <BookingDialog
          key={`${day}-${target.tableNumber}`}
          target={target}
          onClose={() => setParams({ date: day }, { replace: true })}
          onBooked={setMessage}
        />
      )}

      <div role="status" className="pointer-events-none fixed inset-x-4 bottom-4 z-30 flex justify-center">
        {message && <p className="bg-accent px-5 py-3 font-medium text-deep">{message}</p>}
      </div>
    </div>
  )
}

// A full table opens no form, even when the address of the page asks for it.
function toTarget(gameDate: string, tableNumber: number, game: Registration | undefined): BookingTarget | null {
  if (game && !isSeekingOpponent(game)) return null
  return { gameDate, tableNumber, game }
}

type TableRowProps = {
  table: ClubTable
  game: Registration | undefined
  onSelect: () => void
}

function TableRow({ table, game, onSelect }: TableRowProps) {
  return (
    <li className="flex items-center gap-4">
      <Board table={table} game={game} className="w-28 shrink-0 sm:w-40 lg:w-32 xl:w-40" />
      <div className="min-w-0 flex-1">
        <span className="sr-only">Стол {table.number}</span>
        {game ? <GameDetails game={game} /> : <p className="text-muted">Свободен</p>}
      </div>
      <TableAction table={table} game={game} onSelect={onSelect} />
    </li>
  )
}

function GameDetails({ game }: { game: Registration }) {
  return (
    <>
      <PlayerNames players={game.players.filter((player) => player.side === 1)} />
      {isSeekingOpponent(game) ? (
        <p className="text-accent">Ищет соперника</p>
      ) : (
        <PlayerNames players={game.players.filter((player) => player.side === 2)} />
      )}
      <p className="mt-0.5 text-sm text-muted">
        {describeSystem(game.systemId, game.points)}
      </p>
    </>
  )
}

// The same look and width for every action, so the buttons line up in a column.
const tableButton = 'button-quiet w-26 shrink-0 px-0'

function TableAction({ table: { number: tableNumber }, game, onSelect }: TableRowProps) {
  if (!game) {
    return (
      <button type="button" onClick={onSelect} aria-label={`Занять стол ${tableNumber}`} className={tableButton}>
        Занять
      </button>
    )
  }
  if (isMine(game)) {
    return (
      <button type="button" onClick={() => cancelMine(game)} aria-label={`Отменить запись на стол ${tableNumber}`} className={tableButton}>
        Отменить
      </button>
    )
  }
  if (isSeekingOpponent(game)) {
    return (
      <button type="button" onClick={onSelect} aria-label={`Сыграть за столом ${tableNumber}`} className={tableButton}>
        Сыграть
      </button>
    )
  }
  return null
}
