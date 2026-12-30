import { useState } from 'react'
import { factions, findFaction } from '../api/referenceData'
import type { Registration } from '../api/types'
import { plural } from '../lib/plural'
import { countFactions, countOpponents } from '../lib/stats'
import { FactionOptions } from './FactionOptions'
import { RankedBars } from './RankedBars'

function gamesText(count: number): string {
  return plural(count, ['игра', 'игры', 'игр'])
}

type MatchupsProps = {
  // Only games where both factions are known.
  games: Registration[]
  // The faction to show until the visitor chooses one.
  leaderId: string | undefined
}

export function Matchups({ games, leaderId }: MatchupsProps) {
  const [chosenId, setChosenId] = useState<string | null>(null)
  const played = countFactions(games)

  // Another period may have no games of the chosen faction, so there is always a next one to show.
  const factionId = [chosenId, leaderId, played[0]?.id].find((id) => played.some((item) => item.id === id))
  if (!factionId) return null

  const opponents = countOpponents(games, factionId)
  const gameTotal = opponents.reduce((sum, { count }) => sum + count, 0)

  return (
    <>
      <div className="mb-5 flex flex-wrap items-center gap-x-4 gap-y-2">
        <label className="flex items-center gap-3 max-sm:w-full">
          Фракция
          <select value={factionId} onChange={(event) => setChosenId(event.target.value)} className="field sm:w-64">
            <FactionOptions factions={factions.filter(({ id }) => played.some((item) => item.id === id))} />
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
