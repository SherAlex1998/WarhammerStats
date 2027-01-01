import { useSuspenseQuery } from '@tanstack/react-query'
import { gameDaysQuery, tablesQuery } from './api/club'
import type { ClubTable, GameDay } from './api/types'
import { addDays, todayInTashkent } from './lib/dates'

const BOOKING_DAYS = 30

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
