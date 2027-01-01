import { isSeekingOpponent } from '../api/games'
import { useReferenceData } from '../api/referenceData'
import type { Registration } from '../api/types'
import { dayMonthYear, weekday } from '../lib/dates'
import { type DayGames, groupByDay, splitIntoPages } from '../lib/gameList'
import { plural } from '../lib/plural'
import { usePage } from './Pager'
import { PlayerNames } from './PlayerNames'

const GAMES_PER_PAGE = 20

export function gamesText(count: number): string {
  return plural(count, ['игра', 'игры', 'игр'])
}

export function useGamePages(games: Registration[]) {
  const pages = splitIntoPages(groupByDay(games), GAMES_PER_PAGE)
  const { page, startOfList } = usePage(Math.max(1, pages.length))
  return { days: pages[page - 1] ?? [], page, pageCount: pages.length, startOfList }
}

const tableStyle = 'mt-4 w-full table-fixed text-left max-md:block'

export function GameTable({ days }: { days: DayGames[] }) {
  return (
    <table className={tableStyle}>
      <TableHead firstColumn="Стол" />
      {days.map((day) => (
        <tbody key={day.date} className="max-md:block">
          <tr className="max-md:block">
            <th colSpan={4} scope="rowgroup" className="px-3 pt-8 pb-3 font-normal max-md:block max-md:px-0">
              <span className="font-display text-3xl leading-none font-extrabold">
                <span className="inline-block first-letter:uppercase">{weekday(day.date)}</span>, {dayMonthYear(day.date)}
              </span>
              <span className="ml-3 text-sm text-muted">{gamesText(day.games.length)}</span>
            </th>
          </tr>
          {day.games.map((game) => (
            <GameRow key={game.id} game={game} />
          ))}
        </tbody>
      ))}
    </table>
  )
}

export function DatedGameTable({ games }: { games: Registration[] }) {
  return (
    <table className={tableStyle}>
      <TableHead firstColumn="Дата" />
      <tbody className="max-md:block">
        {games.map((game) => (
          <GameRow key={game.id} game={game} isDated />
        ))}
      </tbody>
    </table>
  )
}

function TableHead({ firstColumn }: { firstColumn: 'Стол' | 'Дата' }) {
  return (
    <thead className="text-sm text-muted max-md:sr-only">
      <tr>
        <th className={`${firstColumn === 'Дата' ? 'w-44' : 'w-20'} px-3 pb-2 font-normal`}>{firstColumn}</th>
        <th className="px-3 pb-2 font-normal">Игрок</th>
        <th className="px-3 pb-2 font-normal">Соперник</th>
        <th className="w-72 px-3 pb-2 font-normal">Игра</th>
      </tr>
    </thead>
  )
}

function GameRow({ game, isDated = false }: { game: Registration; isDated?: boolean }) {
  const { describeGame } = useReferenceData()
  return (
    <tr className="align-baseline even:bg-raised max-md:block max-md:px-3 max-md:py-3">
      <td className={`px-3 py-2.5 tabular-nums ${isDated ? 'max-md:mb-1 max-md:block max-md:p-0 max-md:font-semibold' : 'max-md:hidden'}`}>
        {isDated ? dayMonthYear(game.gameDate) : game.tableNumber}
      </td>
      <td className="px-3 py-2.5 max-md:block max-md:p-0">
        <PlayerNames players={game.players.filter((player) => player.side === 1)} />
      </td>
      <td className="px-3 py-2.5 max-md:block max-md:p-0">
        {isSeekingOpponent(game) ? (
          <p className="text-muted">{(game.opponentsNeeded ?? 1) > 1 ? 'Соперники не указаны' : 'Соперник не указан'}</p>
        ) : (
          <PlayerNames players={game.players.filter((player) => player.side === 2)} />
        )}
      </td>
      <td className="px-3 py-2.5 text-muted max-md:mt-0.5 max-md:block max-md:p-0 max-md:text-sm">
        <span className={isDated ? '' : 'md:hidden'}>Стол {game.tableNumber}. </span>
        {describeGame(game)}
      </td>
    </tr>
  )
}
