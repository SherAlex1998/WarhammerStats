import { queryOptions } from '@tanstack/react-query'
import { type Period, writeRange } from '../lib/period'
import { getJson } from './client'
import type { GetApiPlayersByIdGamesResponse, GetApiPlayersByIdStatsResponse, GetApiStatsGamesResponse, GetApiStatsSummaryResponse } from './generated'

// A guest does not get the names of unregistered players, so their answers are kept apart.
export function statsSummaryQuery(systemId: string, period: Period, isGuest: boolean) {
  const params = writeRange(period)
  params.set('systemId', systemId)
  return queryOptions({
    queryKey: ['stats', 'summary', isGuest, params.toString()],
    queryFn: () => getJson<GetApiStatsSummaryResponse>(`/api/stats/summary?${params}`),
  })
}

export function playedGamesQuery(period: Period, query: string, page: number, isGuest: boolean) {
  const params = writeRange(period)
  if (query) params.set('query', query)
  params.set('page', String(page))
  return queryOptions({
    queryKey: ['stats', 'games', isGuest, params.toString()],
    queryFn: () => getJson<GetApiStatsGamesResponse>(`/api/stats/games?${params}`),
  })
}

export function playerGamesQuery(id: number, page: number) {
  return queryOptions({
    queryKey: ['player', id, 'games', page],
    queryFn: () => getJson<GetApiPlayersByIdGamesResponse>(`/api/players/${id}/games?page=${page}`),
  })
}

export function playerStatsQuery(id: number) {
  return queryOptions({
    queryKey: ['player', id, 'stats'],
    queryFn: () => getJson<GetApiPlayersByIdStatsResponse>(`/api/players/${id}/stats`),
  })
}
