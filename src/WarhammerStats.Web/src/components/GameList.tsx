import { useSuspenseQuery } from '@tanstack/react-query'
import { playedGamesQuery } from '../api/stats'
import { useAccount } from '../auth/session'
import { usePeriod } from '../lib/period'
import { gamesText, GameTable } from './GameTable'
import { Pager, useRequestedPage } from './Pager'
import { SearchField, useSearch } from './SearchField'

export function GameList() {
  const { query, search } = useSearch()
  const { page: requestedPage, startOfList } = useRequestedPage()
  const isGuest = useAccount() === null
  const { data } = useSuspenseQuery(playedGamesQuery(usePeriod(), query, requestedPage, isGuest))

  return (
    <>
      <title>Все игры | Warhammer Tashkent</title>
      <h2 ref={startOfList} tabIndex={-1} className="sr-only">
        Все игры
      </h2>
      <div className="mt-6 flex flex-wrap items-center justify-between gap-x-8 gap-y-3">
        <SearchField query={query} label="Найти игру" placeholder="Игрок, фракция или система" onSearch={search} />
        <p role="status" className="text-muted">
          {gamesText(data.gameCount)}
        </p>
      </div>

      {data.gameCount > 0 ? (
        <GameTable games={data.games} />
      ) : (
        <p className="mt-10 text-muted">
          {query ? 'Таких игр нет. Проверьте запрос или выберите период побольше.' : 'За этот период игр не было.'}
        </p>
      )}
      <Pager label="Страницы списка игр" page={data.page} pageCount={data.pageCount} />
    </>
  )
}
