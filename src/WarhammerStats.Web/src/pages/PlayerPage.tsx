import { useParams } from 'react-router'
import { describeSignIn } from '../auth/methods'
import { displayName } from '../auth/names'
import { useAccounts } from '../auth/session'
import { DatedGameTable, gamesText, useGamePages } from '../components/GameTable'
import { Pager } from '../components/Pager'
import { isPlaying, useHistory } from '../store'

export function PlayerPage() {
  const id = Number(useParams().id)
  const account = useAccounts().find((item) => item.id === id)
  const games = useHistory().filter((game) => account && isPlaying(game, account))
  const { days, page, pageCount, startOfList } = useGamePages(games)

  if (!account) {
    return (
      <div className="page py-16">
        <h1 className="text-5xl">Такого игрока нет</h1>
      </div>
    )
  }

  const name = displayName(account)
  const nicks = account.showsNick ? account.signIns.filter((signIn) => signIn.nick) : []

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <title>{`${name} | Warhammer Tashkent`}</title>
      <h1 className="text-5xl wrap-anywhere md:text-6xl">{name}</h1>
      {nicks.length > 0 && <p className="mt-2 text-muted">{nicks.map(describeSignIn).join(', ')}</p>}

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
