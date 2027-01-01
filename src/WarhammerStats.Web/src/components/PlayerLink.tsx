import { Link } from 'react-router'
import type { Player } from '../api/types'

export function PlayerLink({ player }: { player: Pick<Player, 'name' | 'accountId' | 'isRegistered'> }) {
  // A guest gets no names of those who have not registered on the site.
  if (!player.isRegistered) return player.name || 'N\\A'
  return (
    <Link to={`/players/${player.accountId}`} className="underline decoration-muted/50 underline-offset-4 hover:decoration-accent">
      {player.name}
    </Link>
  )
}
