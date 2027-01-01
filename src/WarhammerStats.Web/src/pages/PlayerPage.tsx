import { queryOptions, useSuspenseQuery } from '@tanstack/react-query'
import { useParams } from 'react-router'
import { isPlaying } from '../api/games'
import { ApiError, getJson } from '../api/client'
import type { PlayerProfile } from '../api/types'
import { describeSignIn } from '../auth/methods'
import { DatedGameTable, gamesText, useGamePages } from '../components/GameTable'
import { Pager } from '../components/Pager'
import { useHistory } from '../store'

function playerQuery(id: string) {
  return queryOptions({
    queryKey: ['player', id],
    queryFn: async () => {
      try {
        return await getJson<PlayerProfile>(`/api/players/${id}`)
      } catch (error) {
        if (error instanceof ApiError && error.status === 404) return null
        throw error
      }
    },
  })
}

export function PlayerPage() {
  const { id = '' } = useParams()
  const { data: player } = useSuspenseQuery(playerQuery(id))
  const games = useHistory().filter((game) => player && isPlaying(game, player))
  const { days, page, pageCount, startOfList } = useGamePages(games)

  if (!player) {
    return (
      <div className="page py-16">
        <h1 className="text-5xl">Такого игрока нет</h1>
      </div>
    )
  }

  const { name } = player
  const nicknames = player.signIns.filter((signIn) => signIn.nickname)

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <title>{`${name} | Warhammer Tashkent`}</title>
      <h1 className="text-5xl wrap-anywhere md:text-6xl">{name}</h1>
      {nicknames.length > 0 && <p className="mt-2 text-muted">{nicknames.map(describeSignIn).join(', ')}</p>}

      <div className="mt-10 flex flex-wrap items-baseline justify-between gap-x-8 border-t-4 border-accent pt-4">
        <h2 ref={startOfList} tabIndex={-1} className="text-3xl">
          Сыгранные игры
        </h2>
        <p className="text-muted">{gamesText(games.length)}</p>
      </div>
      {games.length > 0 ? <DatedGameTable games={days.flatMap((day) => day.games)} /> : <p className="mt-5 text-muted">Сыгранных игр пока нет.</p>}
      <Pager label="Страницы списка игр" page={page} pageCount={pageCount} />
    </div>
  )
}
