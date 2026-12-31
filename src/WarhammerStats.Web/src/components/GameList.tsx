import { useOutletContext, useSearchParams } from 'react-router'
import { useReferenceData } from '../api/referenceData'
import type { Registration } from '../api/types'
import { searchGames } from '../lib/gameList'
import { gamesText, GameTable, useGamePages } from './GameTable'
import { Pager } from './Pager'

export function GameList() {
  const allGames = useOutletContext<Registration[]>()
  const [params, setParams] = useSearchParams()
  const query = params.get('q') ?? ''
  const games = searchGames(allGames, query, useReferenceData())
  const { days, page, pageCount, startOfList } = useGamePages(games)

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
        <GameTable days={days} />
      ) : (
        <p className="mt-10 text-muted">
          {query ? 'Таких игр нет. Проверьте запрос или выберите период побольше.' : 'За этот период игр не было.'}
        </p>
      )}
      <Pager label="Страницы списка игр" page={page} pageCount={pageCount} />
    </>
  )
}
