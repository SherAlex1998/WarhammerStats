import type { ReactNode } from 'react'
import { useOutletContext } from 'react-router'
import { findFaction, systemName } from '../api/referenceData'
import type { Registration } from '../api/types'
import { plural, pluralWord } from '../lib/plural'
import {
  countByGameDay,
  countFactions,
  countGamesWithFaction,
  countSystems,
  countUniquePlayers,
  frequentRivals,
  mostActivePlayers,
  withKnownFactions,
} from '../lib/stats'
import { GameDayColumns } from './GameDayColumns'
import { Matchups } from './Matchups'
import { RankedBars } from './RankedBars'

const LEADER_LIMIT = 3

function timesText(count: number): string {
  return plural(count, ['раз', 'раза', 'раз'])
}

export function StatsSummary() {
  const games = useOutletContext<Registration[]>()
  const factionCounts = countFactions(games)
  // Short periods often end in a tie. A tie of many factions has no leader worth naming.
  const leaders = factionCounts.filter((item) => item.count === factionCounts[0]?.count)
  const [leader, ...otherLeaders] = leaders
  const factionTotal = factionCounts.reduce((sum, item) => sum + item.count, 0)
  const playerTotal = games.reduce((sum, game) => sum + game.players.length, 0)
  const players = countUniquePlayers(games)
  const gameDays = countByGameDay(games)
  const matchupGames = withKnownFactions(games)

  if (games.length === 0) {
    return (
      <>
        <title>Статистика | Warhammer Tashkent</title>
        <p className="mt-10 text-muted">За этот период игр не было.</p>
      </>
    )
  }

  return (
    <>
      <title>Статистика | Warhammer Tashkent</title>
      {leader && leaders.length <= LEADER_LIMIT && (
        <p className="mt-6 text-lg md:text-xl">
          {otherLeaders.length === 0 ? 'Самая популярная фракция периода' : 'Самые популярные фракции периода'}:{' '}
          {leaders.map(({ id }) => findFaction(id)?.name ?? id).join(', ')}
          {otherLeaders.length === 0 &&
            `, ${Math.round((countGamesWithFaction(games, leader.id) / games.length) * 100)}% всех игр`}
          .
        </p>
      )}

      <dl className="mt-8 grid grid-cols-2 gap-y-6 md:grid-cols-4">
        <Figure label="Сыграно игр" value={games.length} />
        <Figure label={pluralWord(players, ['Игрок', 'Игрока', 'Игроков'])} value={players} />
        <Figure label={pluralWord(gameDays.length, ['Игродень', 'Игродня', 'Игродней'])} value={gameDays.length} />
        <Figure label="В среднем игр за день" value={games.length / gameDays.length} />
      </dl>

      <div className="mt-10 grid gap-x-16 gap-y-12 lg:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
        <div className="lg:col-span-2">
          <Section title="Популярность фракций" note={`Фракция указана у ${factionTotal} из ${playerTotal} участников игр.`}>
            <RankedBars
              rows={factionCounts.map(({ id, count }) => ({ id, count, label: findFaction(id)?.name ?? id }))}
              formatCount={timesText}
              twoColumns
            />
          </Section>
        </div>

        {matchupGames.length > 0 && (
          <div className="lg:col-span-2">
            <Section title="Матчапы" note="Показывает, какие фракции встречались друг с другом и сколько раз.">
              <Matchups games={matchupGames} leaderId={leader?.id} />
            </Section>
          </div>
        )}

        {gameDays.length > 1 && (
          <Section title="Партии по игродням">
            <GameDayColumns days={gameDays} />
          </Section>
        )}

        <div className={gameDays.length > 1 ? '' : 'lg:col-span-2'}>
          <Section title="Во что играют" note="Число игр по системам.">
            <RankedBars
              rows={countSystems(games).map(({ id, count }) => ({ id, count, label: systemName(id) }))}
              formatCount={(count) => plural(count, ['игра', 'игры', 'игр'])}
            />
          </Section>
        </div>

        <Section title="Самые активные игроки">
          <table className="w-full">
            <thead className="text-left text-sm text-muted">
              <tr>
                <th className="px-3 pb-2 font-normal">Игрок</th>
                <th className="px-3 pb-2 font-normal">Любимая фракция</th>
                <th className="px-3 pb-2 text-right font-normal">Игр</th>
              </tr>
            </thead>
            <tbody>
              {mostActivePlayers(games, 8).map((player) => (
                <tr key={player.name} className="odd:bg-raised">
                  <td className="px-3 py-2.5 font-medium">{player.name}</td>
                  <td className="px-3 py-2.5 text-muted">{findFaction(player.favouriteFactionId)?.name ?? 'Не указана'}</td>
                  <td className="px-3 py-2.5 text-right tabular-nums">{player.games}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </Section>

        <Section title="Чаще всего играют друг с другом">
          <table className="w-full">
            <thead className="text-left text-sm text-muted">
              <tr>
                <th className="px-3 pb-2 font-normal">Соперники</th>
                <th className="px-3 pb-2 text-right font-normal">Игр</th>
              </tr>
            </thead>
            <tbody>
              {frequentRivals(games, 8).map(({ players, games: count }) => (
                <tr key={players.join()} className="odd:bg-raised">
                  <td className="px-3 py-2.5 font-medium">{players.join(' и ')}</td>
                  <td className="px-3 py-2.5 text-right tabular-nums">{count}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </Section>
      </div>
    </>
  )
}

function Figure({ label, value }: { label: string; value: number }) {
  return (
    <div className="flex flex-col-reverse justify-end">
      <dt className="text-sm text-muted">{label}</dt>
      <dd className="font-display text-5xl leading-none font-extrabold">{value.toLocaleString('ru-RU', { maximumFractionDigits: 1 })}</dd>
    </div>
  )
}

function Section({ title, note, children }: { title: string; note?: string; children: ReactNode }) {
  return (
    <section className="min-w-0 border-t-4 border-accent pt-4">
      <h2 className="text-3xl">{title}</h2>
      {note && <p className="mt-1 text-sm text-muted">{note}</p>}
      <div className="mt-5">{children}</div>
    </section>
  )
}
