import { useSuspenseQuery } from '@tanstack/react-query'
import { gameDaysQuery, tablesQuery } from './api/club'
import { history } from './api/mock'
import type { ClubTable, GameDay, Registration } from './api/types'
import { addDays, todayInTashkent } from './lib/dates'

const BOOKING_DAYS = 30

// The played games are invented until the statistics works with the API.
export function useHistory(): Registration[] {
  return history
}

export function useGameDays(): GameDay[] {
  return useSuspenseQuery(gameDaysQuery).data
}

export function useUpcomingDays(): GameDay[] {
  const lastDay = addDays(todayInTashkent(), BOOKING_DAYS)
  return useGameDays().filter((day) => !day.isCancelled && day.date <= lastDay)
}

export function useTables(): ClubTable[] {
  return useSuspenseQuery(tablesQuery).data
}
