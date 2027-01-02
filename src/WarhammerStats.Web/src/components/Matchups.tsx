import { useState } from 'react'
import type { MatchupResponse } from '../api/generated'
import { useReferenceData } from '../api/referenceData'
import { plural } from '../lib/plural'
import { FactionOptions } from './FactionOptions'
import { RankedBars } from './RankedBars'

function gamesText(count: number): string {
  return plural(count, ['игра', 'игры', 'игр'])
}

type MatchupsProps = {
  matchups: MatchupResponse[]
  leaderId: string | undefined
}

export function Matchups({ matchups, leaderId }: MatchupsProps) {
  const { factions, findFaction } = useReferenceData()
  const [chosenId, setChosenId] = useState<string | null>(null)
  const played = new Set(matchups.flatMap((matchup) => [matchup.firstFactionId, matchup.secondFactionId]))

  // Another period may have no games of the chosen faction, so there is always a next one to show.
  const factionId = [chosenId, leaderId, matchups[0]?.firstFactionId].find((id) => id && played.has(id))
  if (!factionId) return null

  const opponents = matchups.flatMap(({ firstFactionId, secondFactionId, gameCount }) => {
    if (firstFactionId === factionId) return { id: secondFactionId, count: gameCount }
    return secondFactionId === factionId ? { id: firstFactionId, count: gameCount } : []
  })
  const gameTotal = opponents.reduce((sum, { count }) => sum + count, 0)

  return (
    <>
      <div className="mb-5 flex flex-wrap items-center gap-x-4 gap-y-2">
        <label className="flex items-center gap-3 max-sm:w-full">
          Фракция
          <select value={factionId} onChange={(event) => setChosenId(event.target.value)} className="field sm:w-64">
            <FactionOptions factions={factions.filter(({ id }) => played.has(id))} />
          </select>
        </label>
        <p role="status" className="text-muted">
          {gamesText(gameTotal)} против:
        </p>
      </div>
      <RankedBars
        rows={opponents.map(({ id, count }) => ({ id, count, label: findFaction(id)?.name ?? id }))}
        formatCount={gamesText}
        twoColumns
      />
    </>
  )
}
