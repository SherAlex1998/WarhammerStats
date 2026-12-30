import { useSyncExternalStore } from 'react'
import { createId, history, upcoming } from './api/mock'
import type { Account, Player, Registration } from './api/types'
import { useAccounts } from './auth/session'

// Bookings live in memory until the site talks to the API, so a reload resets them.
let registrations = upcoming
const listeners = new Set<() => void>()

function update(next: Registration[]) {
  registrations = next
  listeners.forEach((listener) => listener())
}

function subscribe(listener: () => void) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

function withCurrentNames(games: Registration[], accounts: Account[]): Registration[] {
  const names = new Map(accounts.map((account) => [account.id, account.name]))
  return games.map((game) => ({
    ...game,
    players: game.players.map((player) => ({ ...player, name: names.get(player.accountId ?? 0) ?? player.name })),
  }))
}

export function useRegistrations(): Registration[] {
  const games = useSyncExternalStore(subscribe, () => registrations)
  return withCurrentNames(games, useAccounts())
}

export function useHistory(): Registration[] {
  return withCurrentNames(history, useAccounts())
}

export function bookTable(booking: Omit<Registration, 'id'>) {
  update([...registrations, { ...booking, id: createId() }])
}

export function joinGame(id: number, side: Player[]) {
  update(registrations.map((game) => (game.id === id ? { ...game, players: [...game.players, ...side] } : game)))
}

export function cancelGame(game: Registration) {
  update(registrations.filter((item) => item.id !== game.id))
}

export function leaveGame(game: Registration, account: Account) {
  const hosts = game.players.filter((player) => player.side === 1)
  const isHost = hosts.some((player) => player.accountId === account.id)
  if (isHost) cancelGame(game)
  else update(registrations.map((item) => (item.id === game.id ? { ...item, players: hosts } : item)))
}

export function isPlaying(game: Registration, account: Account): boolean {
  return game.players.some((player) => player.accountId === account.id)
}

export function isSeekingOpponent(game: Registration): boolean {
  return !game.players.some((player) => player.side === 2)
}
