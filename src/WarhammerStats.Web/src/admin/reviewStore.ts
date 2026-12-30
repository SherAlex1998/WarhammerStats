import { reviewMessages } from '../api/mock'
import type { Registration, ReviewMessage } from '../api/types'
import { createStore } from '../lib/createStore'
import { acceptGame } from '../store'

const store = createStore(reviewMessages)

export function useReviewMessages(): ReviewMessage[] {
  return store.use()
}

export function removeMessage(message: ReviewMessage) {
  store.set(store.get().filter((item) => item.id !== message.id))
}

export function correctGame(message: ReviewMessage, game: Registration) {
  const others = message.registrations.filter((item) => item.id !== game.id)
  const corrected = { ...message, registrations: [...others, game], isCorrected: true }
  store.set(store.get().map((item) => (item.id === message.id ? corrected : item)))
}

export function confirmMessage(message: ReviewMessage) {
  message.registrations.forEach(acceptGame)
  removeMessage(message)
}
