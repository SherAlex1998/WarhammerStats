import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { cancelGame, describeRefusal, isPlaying, isSeekingOpponent, useGames } from '../api/games'
import type { ClubTable, Registration } from '../api/types'
import { can } from '../auth/roles'
import { useAccount } from '../auth/session'
import { Board } from '../components/Board'
import { BoardLegend } from '../components/BoardLegend'
import { BookingDialog, type BookingTarget } from '../components/BookingDialog'
import { DayPicker } from '../components/DayPicker'
import { EventText } from '../components/EventText'
import { GameDetails } from '../components/GameDetails'
import { Toast, useToast } from '../components/Toast'
import { useTables, useUpcomingDays } from '../store'

const filters = [
  { id: 'all', label: 'Все' },
  { id: 'free', label: 'Свободные' },
  { id: 'seeking', label: 'Ищут соперника' },
] as const

type FilterId = (typeof filters)[number]['id']

export function BookingPage() {
  const registrations = useGames()
  const clubTables = useTables()
  const days = useUpcomingDays()
  const [params, setParams] = useSearchParams()
  const [filter, setFilter] = useState<FilterId>('all')
  const [message, setMessage] = useToast()

  const requestedDay = params.get('date')
  const gameDay = days.find((item) => item.date === requestedDay) ?? days[0]
  const day = gameDay?.date ?? ''
  const isBookingOpen = gameDay?.isBookingOpen ?? false
  const games = new Map(registrations.filter((game) => game.gameDate === day).map((game) => [game.tableNumber, game]))

  // Booked games stay in sight even when the table is hidden or the booking is closed.
  const tables = clubTables.filter((table) => games.has(table.number) || (isBookingOpen && !table.isHidden))

  const requestedTable = Number(params.get('table'))
  const canOpenForm = isBookingOpen && tables.some((table) => table.number === requestedTable)
  const target = canOpenForm ? toTarget(day, requestedTable, games.get(requestedTable)) : null

  const visibleTables = !isBookingOpen ? tables : tables.filter((table) => {
    const game = games.get(table.number)
    if (filter === 'free') return !game
    if (filter === 'seeking') return game && isSeekingOpponent(game)
    return true
  })

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <title>Запись на игру | Warhammer Tashkent</title>

      <DayPicker
        heading={<h1 className="text-5xl md:text-6xl">Запись на игру</h1>}
        days={days}
        selected={day}
        freeTables={(item) => countFreeTables(clubTables, registrations, item)}
        onSelect={(item) => setParams({ date: item })}
      />

      {gameDay && <EventText day={gameDay} className="mt-8 max-w-3xl" />}

      {isBookingOpen && (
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
          <BoardLegend games={[...games.values()]} />
        </div>
      )}

      {visibleTables.length > 0 ? (
        <ul className="mt-6 grid grid-cols-1 gap-x-10 gap-y-6 border-t-4 border-accent pt-6 lg:grid-cols-2">
          {visibleTables.map((table) => (
            <TableRow
              key={table.number}
              table={table}
              game={games.get(table.number)}
              isBookingOpen={isBookingOpen}
              onSelect={() => setParams({ date: day, table: String(table.number) })}
              onMessage={setMessage}
            />
          ))}
        </ul>
      ) : (
        <p className="mt-10 text-muted">
          {!isBookingOpen
            ? 'На этот день записи нет. Посмотрите другой день.'
            : filter === 'free' ? 'На этот день все столы заняты. Посмотрите другой день.' : 'Сейчас никто не ищет соперника. Займите свободный стол и откройте место сами.'}
        </p>
      )}

      {target && (
        <BookingDialog
          key={`${day}-${target.tableNumber}`}
          target={target}
          onClose={() => setParams({ date: day }, { replace: true })}
          onMessage={setMessage}
        />
      )}

      <Toast message={message} />
    </div>
  )
}

function countFreeTables(tables: ClubTable[], games: Registration[], day: string): number {
  const taken = new Set(games.filter((game) => game.gameDate === day).map((game) => game.tableNumber))
  return tables.filter((table) => !table.isHidden && !taken.has(table.number)).length
}

// A full table opens no form, even when the address of the page asks for it.
function toTarget(gameDate: string, tableNumber: number, game: Registration | undefined): BookingTarget | null {
  if (game && !isSeekingOpponent(game)) return null
  return { gameDate, tableNumber, game }
}

type TableRowProps = {
  table: ClubTable
  game: Registration | undefined
  isBookingOpen: boolean
  onSelect: () => void
  onMessage: (message: string) => void
}

function TableRow({ table, game, isBookingOpen, onSelect, onMessage }: TableRowProps) {
  return (
    <li className="flex items-center gap-3 min-[24rem]:gap-4">
      <Board table={table} game={game} className="w-20 shrink-0 min-[24rem]:w-28 sm:w-40 lg:w-32 xl:w-40" />
      <div className="min-w-0 flex-1">
        <span className="sr-only">Стол {table.number}</span>
        {game ? <GameDetails game={game} /> : <p className="font-semibold text-free min-[22.5rem]:text-lg">Свободен</p>}
      </div>
      <TableAction table={table} game={game} isBookingOpen={isBookingOpen} onSelect={onSelect} onMessage={onMessage} />
    </li>
  )
}

const tableButton = 'button-quiet w-22 shrink-0 px-0 text-sm min-[24rem]:w-26 min-[24rem]:text-base'

function TableAction({ table: { number: tableNumber }, game, isBookingOpen, onSelect, onMessage }: TableRowProps) {
  const account = useAccount()!
  const [isCancelling, setIsCancelling] = useState(false)
  if (!game) {
    return (
      <button type="button" onClick={onSelect} aria-label={`Занять стол ${tableNumber}`} className={tableButton}>
        Занять
      </button>
    )
  }

  async function cancel(id: number) {
    setIsCancelling(true)
    try {
      await cancelGame(id)
    } catch (error) {
      onMessage(describeRefusal(error))
    }
    setIsCancelling(false)
  }

  const isMine = isPlaying(game, account)
  const canCancel = isMine || game.createdByAccountId === account.id || can(account, 'CancelAnyGame')
  return (
    <div className="grid shrink-0 gap-2">
      {isBookingOpen && !isMine && isSeekingOpponent(game) && (
        <button type="button" onClick={onSelect} aria-label={`Сыграть за столом ${tableNumber}`} className={tableButton}>
          Сыграть
        </button>
      )}
      {canCancel && (
        <button
          type="button"
          disabled={isCancelling}
          onClick={() => void cancel(game.id)}
          aria-label={isMine ? `Отменить запись на стол ${tableNumber}` : `Отменить игру за столом ${tableNumber}`}
          className={tableButton}
        >
          Отменить
        </button>
      )}
    </div>
  )
}
