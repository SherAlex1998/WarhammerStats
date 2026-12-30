import type { Player, Registration } from '../api/types'

// Only what the current registrations can tell. Win rates need game results, which nobody records yet.
export type Count = { id: string; count: number }

export type PlayerActivity = { name: string; games: number; favouriteFactionId: string | null }

export type Rivalry = { players: [string, string]; games: number }

function countBy(ids: string[]): Count[] {
  const counts = new Map<string, number>()
  for (const id of ids) counts.set(id, (counts.get(id) ?? 0) + 1)
  return [...counts].map(([id, count]) => ({ id, count })).sort((a, b) => b.count - a.count || a.id.localeCompare(b.id))
}

function allPlayers(games: Registration[]): Player[] {
  return games.flatMap((game) => game.players)
}

export function countFactions(games: Registration[]): Count[] {
  return countBy(allPlayers(games).flatMap((player) => player.factionId ?? []))
}

// A game between two armies of the same faction counts once.
export function countGamesWithFaction(games: Registration[], factionId: string): number {
  return games.filter((game) => game.players.some((player) => player.factionId === factionId)).length
}

export function withKnownFactions(games: Registration[]): Registration[] {
  return games.filter((game) => game.players.length === 2 && game.players.every((player) => player.factionId))
}

// The factions that the given one has met. It meets itself in a mirror match.
export function countOpponents(games: Registration[], factionId: string): Count[] {
  return countBy(
    games.flatMap((game) => {
      const ids = game.players.map((player) => player.factionId)
      const index = ids.indexOf(factionId)
      return index === -1 ? [] : (ids[1 - index] ?? [])
    }),
  )
}

export function countSystems(games: Registration[]): Count[] {
  return countBy(games.map((game) => game.systemId))
}

export function countUniquePlayers(games: Registration[]): number {
  return new Set(allPlayers(games).map((player) => player.name)).size
}

// Oldest day first. Days without games are not here.
export function countByGameDay(games: Registration[]): { date: string; count: number }[] {
  return countBy(games.map((game) => game.gameDate))
    .map(({ id, count }) => ({ date: id, count }))
    .sort((a, b) => a.date.localeCompare(b.date))
}

export function mostActivePlayers(games: Registration[], limit: number): PlayerActivity[] {
  const players = allPlayers(games)
  return countBy(players.map((player) => player.name))
    .slice(0, limit)
    .map(({ id: name, count }) => {
      const factionIds = players.flatMap((player) => (player.name === name && player.factionId) || [])
      return { name, games: count, favouriteFactionId: countBy(factionIds)[0]?.id ?? null }
    })
}

export function frequentRivals(games: Registration[], limit: number): Rivalry[] {
  const pairs = games.flatMap((game) => {
    const [first, second] = game.players
    if (game.players.length !== 2 || !first || !second) return []
    return JSON.stringify([first.name, second.name].sort())
  })
  return countBy(pairs)
    .slice(0, limit)
    .map(({ id, count }) => ({ players: JSON.parse(id) as [string, string], games: count }))
}
