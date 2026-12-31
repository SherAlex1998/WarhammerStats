import { useSuspenseQuery } from '@tanstack/react-query'
import { gameDaysQuery, tablesQuery } from './api/club'
import { createId, history, upcoming } from './api/mock'
import { queryClient } from './api/queryClient'
import type { Account, ClubTable, GameDay, Player, Registration } from './api/types'
import { displayName } from './auth/names'
import { useAccounts } from './auth/session'
import { createStore } from './lib/createStore'
import { addDays, todayInTashkent } from './lib/dates'

const BOOKING_DAYS = 30

// The days and the tables come from the API. The games are invented and live in memory, and so do all the changes made here:
// a reload resets them.
const registrationStore = createStore(upcoming)

function withCurrentNames(games: Registration[], accounts: Account[]): Registration[] {
  const names = new Map(accounts.map((account) => [account.id, displayName(account)]))
  return games.map((game) => ({
    ...game,
    players: game.players.map((player) => ({ ...player, name: names.get(player.accountId ?? 0) ?? player.name })),
  }))
}

export function useRegistrations(): Registration[] {
  return withCurrentNames(registrationStore.use(), useAccounts())
}

export function useHistory(): Registration[] {
  return withCurrentNames(history, useAccounts())
}

export function bookTable(booking: Omit<Registration, 'id'>) {
  registrationStore.set([...registrationStore.get(), { ...booking, id: createId() }])
}

export function joinGame(id: number, side: Player[]) {
  registrationStore.set(registrationStore.get().map((game) => (game.id === id ? { ...game, players: [...game.players, ...side] } : game)))
}

export function cancelGame(game: Registration) {
  registrationStore.set(registrationStore.get().filter((item) => item.id !== game.id))
}

export function leaveGame(game: Registration, account: Account) {
  const hosts = game.players.filter((player) => player.side === 1)
  const isHost = hosts.some((player) => player.accountId === account.id)
  if (isHost) cancelGame(game)
  else registrationStore.set(registrationStore.get().map((item) => (item.id === game.id ? { ...item, players: hosts } : item)))
}

export function isPlaying(game: Registration, account: Account): boolean {
  return game.players.some((player) => player.accountId === account.id)
}

export function isSeekingOpponent(game: Registration): boolean {
  return !game.players.some((player) => player.side === 2)
}

// On the server a later message replaces an earlier game at the same table.
export function acceptGame(game: Registration) {
  const others = registrationStore.get().filter((item) => item.gameDate !== game.gameDate || item.tableNumber !== game.tableNumber)
  registrationStore.set([...others, game])
}

export function useGameDays(): GameDay[] {
  return useSuspenseQuery(gameDaysQuery).data
}

export function useUpcomingDays(): GameDay[] {
  const lastDay = addDays(todayInTashkent(), BOOKING_DAYS)
  return useGameDays().filter((day) => !day.isCancelled && day.date <= lastDay)
}

export function addGameDay(date: string) {
  const day: GameDay = { date, isCancelled: false, comment: null, title: null, description: null, isBookingOpen: true }
  queryClient.setQueryData(gameDaysQuery.queryKey, (days = []) => [...days, day].sort((a, b) => a.date.localeCompare(b.date)))
}

export function updateGameDay(date: string, changes: Partial<GameDay>) {
  queryClient.setQueryData(gameDaysQuery.queryKey, (days) => days?.map((day) => (day.date === date ? { ...day, ...changes } : day)))
}

export function useTables(): ClubTable[] {
  return useSuspenseQuery(tablesQuery).data
}

export function addTable(table: ClubTable) {
  queryClient.setQueryData(tablesQuery.queryKey, (tables = []) => [...tables, table].sort((a, b) => a.number - b.number))
}

export function updateTable(number: number, changes: Partial<ClubTable>) {
  queryClient.setQueryData(tablesQuery.queryKey, (tables) =>
    tables?.map((table) => (table.number === number ? { ...table, ...changes } : table)),
  )
}
