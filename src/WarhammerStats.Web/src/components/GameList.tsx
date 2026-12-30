import { useOutletContext, useSearchParams } from 'react-router'
import { describeSystem } from '../api/referenceData'
import type { Registration } from '../api/types'
import { dayMonthYear, weekday } from '../lib/dates'
import { type GameDay, groupByDay, searchGames, splitIntoPages } from '../lib/gameList'
import { plural } from '../lib/plural'
import { isSeekingOpponent } from '../store'
import { Pager, usePage } from './Pager'
import { PlayerNames } from './PlayerNames'

const GAMES_PER_PAGE = 20

function gamesText(count: number): string {
  return plural(count, ['игра', 'игры', 'игр'])
}

export function GameList() {
  const allGames = useOutletContext<Registration[]>()
  const [params, setParams] = useSearchParams()
  const query = params.get('q') ?? ''
  const games = searchGames(allGames, query)
  const pages = splitIntoPages(groupByDay(games), GAMES_PER_PAGE)
  const { page, startOfList } = usePage(Math.max(1, pages.length))

  function search(text: string) {
    const next = new URLSearchParams(params)
    if (text) next.set('q', text)
    else next.delete('q')
    next.delete('page')
    setParams(next, { replace: true })
  }

  return (
    <>
      <title>Все игры | Warhammer Tashkent</title>
      <h2 ref={startOfList} tabIndex={-1} className="sr-only">
        Все игры
      </h2>
      <div className="mt-6 flex flex-wrap items-center justify-between gap-x-8 gap-y-3">
        <input
          type="search"
          value={query}
          onChange={(event) => search(event.target.value)}
          aria-label="Найти игру"
          placeholder="Игрок, фракция или система"
          className="field sm:max-w-80"
        />
        <p role="status" className="text-muted">
          {gamesText(games.length)}
        </p>
      </div>

      {games.length > 0 ? (
        <GameTable days={pages[page - 1]!} />
      ) : (
        <p className="mt-10 text-muted">
          {query ? 'Таких игр нет. Проверьте запрос или выберите период побольше.' : 'За этот период игр не было.'}
        </p>
      )}
      <Pager label="Страницы списка игр" page={page} pageCount={pages.length} />
    </>
  )
}

// On a phone every row folds into three lines: a player, an opponent, a table with a system.
function GameTable({ days }: { days: GameDay[] }) {
  return (
    <table className="mt-4 w-full table-fixed text-left max-md:block">
      <thead className="text-sm text-muted max-md:sr-only">
        <tr>
          <th className="w-20 px-3 font-normal">Стол</th>
          <th className="px-3 font-normal">Игрок</th>
          <th className="px-3 font-normal">Соперник</th>
          <th className="w-72 px-3 font-normal">Игра</th>
        </tr>
      </thead>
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

function GameRow({ game }: { game: Registration }) {
  return (
    <tr className="align-baseline even:bg-raised max-md:block max-md:px-3 max-md:py-3">
      <td className="px-3 py-2.5 tabular-nums max-md:hidden">{game.tableNumber}</td>
      <td className="px-3 py-2.5 max-md:block max-md:p-0">
        <PlayerNames players={game.players.filter((player) => player.side === 1)} />
      </td>
      <td className="px-3 py-2.5 max-md:block max-md:p-0">
        {isSeekingOpponent(game) ? (
          <p className="text-muted">Соперник не указан</p>
        ) : (
          <PlayerNames players={game.players.filter((player) => player.side === 2)} />
        )}
      </td>
      <td className="px-3 py-2.5 text-muted max-md:mt-0.5 max-md:block max-md:p-0 max-md:text-sm">
        <span className="md:hidden">Стол {game.tableNumber}. </span>
        {describeSystem(game.systemId, game.points)}
      </td>
    </tr>
  )
}
