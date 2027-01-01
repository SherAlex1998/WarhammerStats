import { useSuspenseQuery } from '@tanstack/react-query'
import { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router'
import { playedGamesQuery } from '../api/stats'
import { useAccount } from '../auth/session'
import { usePeriod } from '../lib/period'
import { gamesText, GameTable } from './GameTable'
import { Pager, useRequestedPage } from './Pager'

const TYPING_PAUSE_MS = 300

export function GameList() {
  const [params, setParams] = useSearchParams()
  const query = params.get('q') ?? ''
  const { page: requestedPage, startOfList } = useRequestedPage()
  const isGuest = useAccount() === null
  const { data } = useSuspenseQuery(playedGamesQuery(usePeriod(), query, requestedPage, isGuest))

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
        <SearchField query={query} onSearch={search} />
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

// The server searches, so a request goes out only after a pause in typing. The field keeps its own text meanwhile.
function SearchField({ query, onSearch }: { query: string; onSearch: (text: string) => void }) {
  const [text, setText] = useState(query)
  const sentQuery = useRef(query)
  const timer = useRef<number>(undefined)

  // The "back" button and the tabs change the query without touching the field.
  useEffect(() => {
    if (query === sentQuery.current) return
    sentQuery.current = query
    setText(query)
  }, [query])

  useEffect(() => () => clearTimeout(timer.current), [])

  function change(next: string) {
    setText(next)
    clearTimeout(timer.current)
    timer.current = setTimeout(() => {
      sentQuery.current = next
      onSearch(next)
    }, TYPING_PAUSE_MS)
  }

  return (
    <input
      type="search"
      value={text}
      onChange={(event) => change(event.target.value)}
      maxLength={100}
      aria-label="Найти игру"
      placeholder="Игрок, фракция или система"
      className="field sm:max-w-80"
    />
  )
}
