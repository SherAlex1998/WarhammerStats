import { findFaction, groupNames, systemName } from '../api/referenceData'
import type { Registration } from '../api/types'

export type GameDay = { date: string; games: Registration[] }

function simplify(text: string): string {
  return text.toLocaleLowerCase('ru-RU').replaceAll('ё', 'е')
}

function searchText(game: Registration): string {
  const words = game.players.flatMap((player) => {
    const faction = findFaction(player.factionId)
    return faction ? [player.name, faction.name, groupNames[faction.group]] : [player.name]
  })
  return simplify([...words, systemName(game.systemId)].join(' '))
}

// Every word of the query must be somewhere in the game: «Тимур Necrons» finds Timur's games with Necrons.
export function searchGames(games: Registration[], query: string): Registration[] {
  const words = simplify(query).split(/\s+/).filter(Boolean)
  if (words.length === 0) return games
  return games.filter((game) => {
    const text = searchText(game)
    return words.every((word) => text.includes(word))
  })
}

// Newest day first, tables in order.
export function groupByDay(games: Registration[]): GameDay[] {
  const days = new Map<string, Registration[]>()
  for (const game of games) days.set(game.gameDate, [...(days.get(game.gameDate) ?? []), game])
  return [...days]
    .map(([date, dayGames]) => ({ date, games: dayGames.sort((a, b) => a.tableNumber - b.tableNumber) }))
    .sort((a, b) => b.date.localeCompare(a.date))
}

// A page takes whole days until it has enough games, so no day is torn between two pages.
export function splitIntoPages(days: GameDay[], gamesPerPage: number): GameDay[][] {
  const pages: GameDay[][] = []
  let gamesOnPage = gamesPerPage
  for (const day of days) {
    if (gamesOnPage >= gamesPerPage) {
      pages.push([])
      gamesOnPage = 0
    }
    pages.at(-1)!.push(day)
    gamesOnPage += day.games.length
  }
  return pages
}
