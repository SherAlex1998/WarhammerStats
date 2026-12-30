import type { Player, Registration } from '../api/types'

export type Count = { id: string; count: number }

export type PlayerActivity = { player: Player; games: number; favouriteFactionId: string | null }

export type Rivalry = { players: Player[]; games: number }

function countBy(ids: string[]): Count[] {
  const counts = new Map<string, number>()
  for (const id of ids) counts.set(id, (counts.get(id) ?? 0) + 1)
  return [...counts].map(([id, count]) => ({ id, count })).sort((a, b) => b.count - a.count || a.id.localeCompare(b.id))
}

function playersByName(games: Registration[]): Map<string, Player> {
  return new Map(allPlayers(games).map((player) => [player.name, player]))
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

// In a team game nobody can tell who fought whom.
function isDuel(game: Registration): boolean {
  return [1, 2].every((side) => game.players.filter((player) => player.side === side).length === 1)
}

export function duelsWithKnownFactions(games: Registration[]): Registration[] {
  return games.filter((game) => isDuel(game) && game.players.every((player) => player.factionId))
}

export function countOpponents(games: Registration[], factionId: string): Count[] {
  return countBy(
    games.flatMap((game) => {
      const ids = game.players.map((player) => player.factionId)
      const index = ids.indexOf(factionId)
      return index === -1 ? [] : (ids[1 - index] ?? [])
    }),
  )
}

export function countUniquePlayers(games: Registration[]): number {
  return new Set(allPlayers(games).map((player) => player.name)).size
}

export function countByGameDay(games: Registration[]): { date: string; count: number }[] {
  return countBy(games.map((game) => game.gameDate))
    .map(({ id, count }) => ({ date: id, count }))
    .sort((a, b) => a.date.localeCompare(b.date))
}

export function summarizePlayer(games: Registration[], accountId: number): { factionId: string | null; rival: Player | null } {
  const factionIds = allPlayers(games).flatMap((player) => (player.accountId === accountId && player.factionId) || [])
  const rivals = games.filter(isDuel).flatMap((game) => game.players.filter((player) => player.accountId !== accountId).map((player) => player.name))
  return { factionId: countBy(factionIds)[0]?.id ?? null, rival: playersByName(games).get(countBy(rivals)[0]?.id ?? '') ?? null }
}

export function mostActivePlayers(games: Registration[], limit: number): PlayerActivity[] {
  const players = allPlayers(games)
  const byName = playersByName(games)
  return countBy(players.map((player) => player.name))
    .slice(0, limit)
    .map(({ id: name, count }) => {
      const factionIds = players.flatMap((player) => (player.name === name && player.factionId) || [])
      return { player: byName.get(name)!, games: count, favouriteFactionId: countBy(factionIds)[0]?.id ?? null }
    })
}

export function frequentRivals(games: Registration[], limit: number): Rivalry[] {
  const pairs = games.filter(isDuel).map((game) => JSON.stringify(game.players.map((player) => player.name).sort()))
  const byName = playersByName(games)
  return countBy(pairs)
    .slice(0, limit)
    .map(({ id, count }) => ({ players: (JSON.parse(id) as string[]).map((name) => byName.get(name)!), games: count }))
}
