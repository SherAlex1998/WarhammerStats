import { useSuspenseQuery } from '@tanstack/react-query'
import type { ActivePlayerResponse, RivalsResponse } from '../api/generated'
import { useReferenceData } from '../api/referenceData'
import { statsSummaryQuery } from '../api/stats'
import { useAccount } from '../auth/session'
import { usePeriod } from '../lib/period'
import { plural, pluralWord } from '../lib/plural'
import { GameDayColumns } from './GameDayColumns'
import { Matchups } from './Matchups'
import { PlayerLink } from './PlayerLink'
import { RankedBars } from './RankedBars'
import { Section } from './Section'

const SYSTEM_ID = 'WH40K'

const LEADER_LIMIT = 3

function timesText(count: number): string {
  return plural(count, ['раз', 'раза', 'раз'])
}

export function StatsSummary() {
  const { findFaction } = useReferenceData()
  const isGuest = useAccount() === null
  const { data: summary } = useSuspenseQuery(statsSummaryQuery(SYSTEM_ID, usePeriod(), isGuest))
  const { gameCount, playerCount, participantCount, factions, matchups, gameDays, activePlayers, rivals } = summary

  // Short periods often end in a tie. A tie of many factions has no leader worth naming.
  const leaders = factions.filter((item) => item.playerCount === factions[0]?.playerCount)
  const [leader, ...otherLeaders] = leaders
  const knownFactionCount = factions.reduce((sum, item) => sum + item.playerCount, 0)

  if (gameCount === 0) {
    return (
      <>
        <title>Сводка Wh40k | Warhammer Tashkent</title>
        <p className="mt-10 text-muted">За этот период игр по Warhammer 40,000 не было.</p>
      </>
    )
  }

  return (
    <>
      <title>Сводка Wh40k | Warhammer Tashkent</title>
      {leader && leaders.length <= LEADER_LIMIT && (
        <p className="mt-6 text-lg md:text-xl">
          {otherLeaders.length === 0 ? 'Самая популярная фракция периода' : 'Самые популярные фракции периода'}:{' '}
          {leaders.map(({ factionId }) => findFaction(factionId)?.name ?? factionId).join(', ')}
          {otherLeaders.length === 0 &&
            `, ${Math.round((leader.gameCount / gameCount) * 100)}% всех игр`}
          .
        </p>
      )}

      <dl className="mt-8 grid grid-cols-2 gap-y-6 md:grid-cols-4">
        <Figure label="Сыграно игр" value={gameCount} />
        <Figure label={pluralWord(playerCount, ['Игрок', 'Игрока', 'Игроков'])} value={playerCount} />
        <Figure label={pluralWord(gameDays.length, ['Игродень', 'Игродня', 'Игродней'])} value={gameDays.length} />
        <Figure label="В среднем игр за день" value={gameCount / gameDays.length} />
      </dl>

      <div className="mt-10 grid gap-x-16 gap-y-12 lg:grid-cols-[minmax(0,3fr)_minmax(0,2fr)]">
        <div className="lg:col-span-2">
          <Section title="Популярность фракций" note={`Фракция указана у ${knownFactionCount} из ${participantCount} участников игр.`}>
            <RankedBars
              rows={factions.map(({ factionId, playerCount }) => ({ id: factionId, count: playerCount, label: findFaction(factionId)?.name ?? factionId }))}
              formatCount={timesText}
              twoColumns
            />
          </Section>
        </div>

        {matchups.length > 0 && (
          <div className="lg:col-span-2">
            <Section title="Матчапы" note="Показывает, какие фракции встречались друг с другом и сколько раз. Только игры 1 на 1.">
              <Matchups matchups={matchups} leaderId={leader?.factionId} />
            </Section>
          </div>
        )}

        {gameDays.length > 1 && (
          <div className="lg:col-span-2">
            <Section title="Партии по игродням">
              <GameDayColumns days={gameDays.map((day) => ({ date: day.date, count: day.gameCount }))} />
            </Section>
          </div>
        )}

        <ActivePlayers players={activePlayers} />
        <FrequentRivals rivals={rivals} />
      </div>
    </>
  )
}

function ActivePlayers({ players }: { players: ActivePlayerResponse[] }) {
  const { findFaction } = useReferenceData()
  return (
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
          {players.map(({ player, gameCount, favouriteFactionId }) => (
            <tr key={player.accountId} className="odd:bg-raised">
              <td className="px-3 py-2.5 font-medium">
                <PlayerLink player={player} />
              </td>
              <td className="px-3 py-2.5 text-muted">{findFaction(favouriteFactionId)?.name ?? 'Не указана'}</td>
              <td className="px-3 py-2.5 text-right tabular-nums">{gameCount}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </Section>
  )
}

function FrequentRivals({ rivals }: { rivals: RivalsResponse[] }) {
  return (
    <Section title="Чаще всего играют друг с другом" note="Только игры 1 на 1.">
      <table className="w-full">
        <thead className="text-left text-sm text-muted">
          <tr>
            <th className="px-3 pb-2 font-normal">Соперники</th>
            <th className="px-3 pb-2 text-right font-normal">Игр</th>
          </tr>
        </thead>
        <tbody>
          {rivals.map(({ first, second, gameCount }) => (
            <tr key={`${first.accountId}, ${second.accountId}`} className="odd:bg-raised">
              <td className="px-3 py-2.5 font-medium">
                <PlayerLink player={first} /> и <PlayerLink player={second} />
              </td>
              <td className="px-3 py-2.5 text-right tabular-nums">{gameCount}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </Section>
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
