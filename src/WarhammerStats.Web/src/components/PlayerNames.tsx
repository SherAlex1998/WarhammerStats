import { useReferenceData } from '../api/referenceData'
import type { Player } from '../api/types'
import { FactionMark } from './FactionMark'
import { PlayerLink } from './PlayerLink'

export function PlayerNames({ players }: { players: Player[] }) {
  const { findFaction } = useReferenceData()
  return players.map((player, index) => (
    <p key={index} className="flex items-baseline gap-2">
      <FactionMark group={findFaction(player.factionId)?.group} />
      <span className="min-w-0">
        <span className="font-medium">
          <PlayerLink player={player} />
        </span>
        {player.factionId && <span className="text-sm text-muted"> {findFaction(player.factionId)?.name}</span>}
      </span>
    </p>
  ))
}
