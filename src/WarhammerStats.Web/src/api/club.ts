import { queryOptions } from '@tanstack/react-query'
import { getJson } from './client'
import type { GetApiGameDaysResponse, GetApiTablesResponse } from './generated'

// The admin panel changes days and tables only in the browser for now, and a repeated request would undo that.
const loadOnce = { staleTime: Infinity, gcTime: Infinity }

export const gameDaysQuery = queryOptions({
  queryKey: ['gameDays'],
  queryFn: () => getJson<GetApiGameDaysResponse>('/api/game-days'),
  ...loadOnce,
})

export const tablesQuery = queryOptions({
  queryKey: ['tables'],
  queryFn: () => getJson<GetApiTablesResponse>('/api/tables'),
  ...loadOnce,
})
