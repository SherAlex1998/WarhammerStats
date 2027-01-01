import { groupNames, type ReferenceData } from '../api/referenceData'
import type { Registration } from '../api/types'

export type DayGames = { date: string; games: Registration[] }

function simplify(text: string): string {
  return text.toLocaleLowerCase('ru-RU').replaceAll('ё', 'е')
}

function searchText(game: Registration, { findFaction, systemName }: ReferenceData): string {
  const words = game.players.flatMap((player) => {
    const faction = findFaction(player.factionId)
    return faction ? [player.name, faction.name, groupNames[faction.group]] : [player.name]
  })
  return simplify([...words, game.systemId ? systemName(game.systemId) : ''].join(' '))
}

export function searchGames(games: Registration[], query: string, referenceData: ReferenceData): Registration[] {
  const words = simplify(query).split(/\s+/).filter(Boolean)
  if (words.length === 0) return games
  return games.filter((game) => {
    const text = searchText(game, referenceData)
    return words.every((word) => text.includes(word))
  })
}

export function groupByDay(games: Registration[]): DayGames[] {
  const days = new Map<string, Registration[]>()
  for (const game of games) days.set(game.gameDate, [...(days.get(game.gameDate) ?? []), game])
  return [...days]
    .map(([date, dayGames]) => ({ date, games: dayGames.sort((a, b) => (a.tableNumber ?? 0) - (b.tableNumber ?? 0)) }))
    .sort((a, b) => b.date.localeCompare(a.date))
}

// A page takes whole days until it has enough games, so no day is torn between two pages.
export function splitIntoPages(days: DayGames[], gamesPerPage: number): DayGames[][] {
  const pages: DayGames[][] = []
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
