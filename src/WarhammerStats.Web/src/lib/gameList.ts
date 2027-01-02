import type { Registration } from '../api/types'

export type DayGames = { date: string; games: Registration[] }

// The games come from the API in order, so the games of one day stand together.
export function groupByDay(games: Registration[]): DayGames[] {
  const days: DayGames[] = []
  for (const game of games) {
    const day = days.at(-1)
    if (day?.date === game.gameDate) day.games.push(game)
    else days.push({ date: game.gameDate, games: [game] })
  }
  return days
}
