import { findFaction } from '../api/referenceData'
import type { Player } from '../api/types'
import { FactionMark } from './FactionMark'

export function PlayerNames({ players }: { players: Player[] }) {
  return players.map((player, index) => (
    <p key={index} className="flex items-baseline gap-2">
      <FactionMark group={findFaction(player.factionId)?.group} />
      <span className="min-w-0">
        <span className="font-medium">{player.name}</span>
        {player.factionId && <span className="text-sm text-muted"> {findFaction(player.factionId)?.name}</span>}
      </span>
    </p>
  ))
}
