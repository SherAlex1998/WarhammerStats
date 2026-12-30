import { useId } from 'react'
import { findFaction } from '../api/referenceData'
import type { ClubTable, FactionGroup, Registration } from '../api/types'

export const groupColors: Record<FactionGroup, string> = {
  Imperium: 'var(--color-imperium)',
  Chaos: 'var(--color-chaos)',
  Xenos: 'var(--color-xenos)',
}

type BoardProps = {
  table: ClubTable
  game?: Registration
  className?: string
}

// The real table from above. In a booked game the short sides show who plays: a strip in the color of the faction.
export function Board({ table, game, className }: BoardProps) {
  return (
    <svg viewBox="0 0 60 44" className={className} aria-hidden="true">
      <rect width="60" height="44" fill="var(--color-raised)" />
      {table.imageUrl && <image href={table.imageUrl} width="60" height="44" preserveAspectRatio="xMidYMid slice" />}
      {game && (
        <>
          <Zone x={0} players={game.players.filter((player) => player.side === 1)} />
          <Zone x={50} players={game.players.filter((player) => player.side === 2)} />
          {/* Keeps the strips apart from a tabletop of a similar color. */}
          <path d="M10.4 0v44M49.6 0v44" stroke="var(--color-deep)" strokeWidth="0.8" />
        </>
      )}
      <rect x="24" y="0" width="12" height="12" fill="var(--color-deep)" />
      <text
        x="30"
        y="6.4"
        textAnchor="middle"
        dominantBaseline="central"
        fontSize="10.5"
        fontWeight="800"
        fontFamily="var(--font-display)"
        fill="var(--color-accent)"
      >
        {table.number}
      </text>
      {!game && <rect x="0.4" y="0.4" width="59.2" height="43.2" fill="none" stroke="var(--color-accent)" strokeWidth="0.8" />}
    </svg>
  )
}

const ZONE_WIDTH = 10

function Zone({ x, players }: { x: number; players: Registration['players'] }) {
  if (players.length === 0) {
    return (
      <>
        <rect x={x} width={ZONE_WIDTH} height="44" fill="var(--color-deep)" fillOpacity="0.7" />
        <rect x={x + 0.8} y="0.8" width={ZONE_WIDTH - 1.6} height="42.4" fill="none" stroke="var(--color-accent)" strokeWidth="0.8" strokeDasharray="2.4 1.8" />
      </>
    )
  }

  const height = 44 / players.length
  return players.map((player, index) => {
    const faction = findFaction(player.factionId)
    const y = index * height
    return faction ? (
      <rect key={player.name} x={x} y={y} width={ZONE_WIDTH} height={height} fill={groupColors[faction.group]} />
    ) : (
      <HatchedZone key={player.name} x={x} y={y} height={height} />
    )
  })
}

function HatchedZone({ x, y, height }: { x: number; y: number; height: number }) {
  const patternId = useId()
  return (
    <>
      <pattern id={patternId} width="3" height="3" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
        <rect width="3" height="3" fill="var(--color-ground)" />
        <rect width="1" height="3" fill="var(--color-unknown)" />
      </pattern>
      <rect x={x} y={y} width={ZONE_WIDTH} height={height} fill={`url(#${patternId})`} />
    </>
  )
}
