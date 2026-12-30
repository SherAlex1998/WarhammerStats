import { useSyncExternalStore } from 'react'
import { createId, upcoming } from './api/mock'
import type { Player, Registration } from './api/types'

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

export function useRegistrations(): Registration[] {
  return useSyncExternalStore(subscribe, () => registrations)
}

export function bookTable(booking: Omit<Registration, 'id'>) {
  update([...registrations, { ...booking, id: createId() }])
}

export function joinGame(id: number, player: Player) {
  update(registrations.map((game) => (game.id === id ? { ...game, players: [...game.players, player] } : game)))
}

// Leaving someone else's game keeps it open for another opponent.
export function cancelMine(game: Registration) {
  const isHost = game.players.some((player) => player.side === 1 && player.isMine)
  if (isHost) {
    update(registrations.filter((item) => item.id !== game.id))
    return
  }

  const others = game.players.filter((player) => !player.isMine)
  update(registrations.map((item) => (item.id === game.id ? { ...item, players: others } : item)))
}

export function isMine(game: Registration): boolean {
  return game.players.some((player) => player.isMine)
}

export function isSeekingOpponent(game: Registration): boolean {
  return !game.players.some((player) => player.side === 2)
}
