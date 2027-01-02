import { isSeekingOpponent } from '../api/games'
import { useReferenceData } from '../api/referenceData'
import type { Registration } from '../api/types'
import { PlayerNames } from './PlayerNames'

export function GameDetails({ game }: { game: Registration }) {
  const { describeGame } = useReferenceData()
  return (
    <>
      <PlayerNames players={game.players.filter((player) => player.side === 1)} />
      {isSeekingOpponent(game) ? (
        <p className="text-accent">
          {game.players.length > 1 ? 'Ищут' : 'Ищет'} {(game.opponentsNeeded ?? 1) > 1 ? 'соперников' : 'соперника'}
        </p>
      ) : (
        <PlayerNames players={game.players.filter((player) => player.side === 2)} />
      )}
      <p className="mt-0.5 text-sm text-muted">{describeGame(game)}</p>
    </>
  )
}
