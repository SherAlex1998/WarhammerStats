import { useSuspenseQuery } from '@tanstack/react-query'
import { useState, type ReactNode } from 'react'
import { Link } from 'react-router'
import { cancelGame, describeRefusal, isPlaying, myGamesQuery } from '../api/games'
import type { MyGameResponse } from '../api/generated'
import { useReferenceData } from '../api/referenceData'
import type { Account, Registration } from '../api/types'
import { updateProfile, useAccount } from '../auth/session'
import { dayAndMonth, weekday } from '../lib/dates'
import { plural } from '../lib/plural'
import { summarizePlayer } from '../lib/stats'
import { useHistory, useTables } from '../store'
import { Board } from './Board'
import { GameDetails } from './GameDetails'
import { PlayerLink } from './PlayerLink'
import { ProfileForm } from './ProfileForm'
import { Section } from './Section'
import { Toast, useToast } from './Toast'

export function MyProfile() {
  const account = useAccount()!
  const { data: upcoming } = useSuspenseQuery(myGamesQuery)
  const [message, setMessage] = useToast()
  const played = useHistory().filter((game) => isPlaying(game, account))

  return (
    <div className="mt-10 grid gap-x-16 gap-y-12 lg:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
      <title>{`${account.name} | Warhammer Tashkent`}</title>
      <div className="grid content-start gap-y-12">
        <Section title="Ближайшие игры">
          {upcoming.length > 0 ? (
            <ul className="grid gap-6">
              {upcoming.map((item) => (
                <UpcomingGame key={item.game.id} item={item} onMessage={setMessage} />
              ))}
            </ul>
          ) : (
            <>
              <p className="text-muted">Вы пока никуда не записаны.</p>
              <Link to="/booking" className="button-primary mt-4">
                Записаться на игру
              </Link>
            </>
          )}
        </Section>

        <Section title="Сыгранные игры">
          <PlayedGames games={played} account={account} />
        </Section>
      </div>

      <Section title="Данные профиля">
        <ProfileSettings key={account.id} account={account} />
      </Section>
      <Toast message={message} />
    </div>
  )
}

function UpcomingGame({ item, onMessage }: { item: MyGameResponse; onMessage: (message: string) => void }) {
  const { game, isDayCancelled, cancelReason } = item
  const table = useTables().find((item) => item.number === game.tableNumber)
  const [isCancelling, setIsCancelling] = useState(false)

  async function cancel() {
    setIsCancelling(true)
    try {
      await cancelGame(game.id)
    } catch (error) {
      onMessage(describeRefusal(error))
    }
    setIsCancelling(false)
  }

  return (
    <li className="grid grid-cols-[5rem_minmax(0,1fr)] items-center gap-x-4 gap-y-3 sm:grid-cols-[8rem_minmax(0,1fr)_auto]">
      {table ? <Board table={table} game={game} className="w-full" /> : <span />}
      <div className="min-w-0">
        <p className="mb-1 font-semibold first-letter:uppercase">
          {weekday(game.gameDate)}, {dayAndMonth(game.gameDate)}
        </p>
        {isDayCancelled && (
          <p className="mb-1 wrap-anywhere text-accent">Игродень отменён{cancelReason && `: ${cancelReason}`}</p>
        )}
        <GameDetails game={game} />
      </div>
      <button
        type="button"
        disabled={isCancelling}
        onClick={() => void cancel()}
        aria-label={`Отменить запись на ${dayAndMonth(game.gameDate)}`}
        className="button-quiet max-sm:col-start-2 max-sm:justify-self-start"
      >
        Отменить
      </button>
    </li>
  )
}

function PlayedGames({ games, account }: { games: Registration[]; account: Account }) {
  const { findFaction } = useReferenceData()
  if (games.length === 0) return <p className="text-muted">Здесь появятся ваши игры и статистика по ним.</p>

  const { factionId, rival } = summarizePlayer(games, account.id)
  return (
    <>
      <dl className="grid gap-y-3">
        <Fact label="Всего" value={plural(games.length, ['игра', 'игры', 'игр'])} />
        {factionId && <Fact label="Чаще всего за" value={findFaction(factionId)?.name ?? factionId} />}
        {rival && <Fact label="Чаще всего против" value={<PlayerLink player={rival} />} />}
      </dl>
      <Link to={`/players/${account.id}`} className="button-quiet mt-6">
        Все мои игры
      </Link>
    </>
  )
}

function Fact({ label, value }: { label: string; value: ReactNode }) {
  return (
    <div className="grid grid-cols-[10rem_minmax(0,1fr)]">
      <dt className="text-muted">{label}</dt>
      <dd className="font-medium">{value}</dd>
    </div>
  )
}

function ProfileSettings({ account }: { account: Account }) {
  const [isSaved, setIsSaved] = useState(false)
  return (
    <div onChange={() => setIsSaved(false)}>
      <ProfileForm
        profile={account}
        signIns={account.signIns}
        submitLabel="Сохранить"
        onSubmit={async (profile) => {
          await updateProfile(profile)
          setIsSaved(true)
        }}
      />
      <p role="status" className="mt-3 text-free">
        {isSaved && 'Сохранено'}
      </p>
    </div>
  )
}
