import { queryOptions } from '@tanstack/react-query'
import { describeError, getJson, sendJson } from './client'
import type { GetApiGameDaysAllResponse, GetApiGameDaysResponse, GetApiTablesResponse, UpdateGameDayRequest } from './generated'
import { imageRefusals, sendImage } from './images'
import { queryClient } from './queryClient'

export const gameDaysQuery = queryOptions({
  queryKey: ['gameDays'],
  queryFn: () => getJson<GetApiGameDaysResponse>('/api/game-days'),
})

export const adminGameDaysQuery = queryOptions({
  queryKey: ['gameDays', 'all'],
  queryFn: () => getJson<GetApiGameDaysAllResponse>('/api/game-days/all'),
})

export const tablesQuery = queryOptions({
  queryKey: ['tables'],
  queryFn: () => getJson<GetApiTablesResponse>('/api/tables'),
})

// The lists load again even after a refusal: it may mean that another admin has changed them.
async function changeDays(request: Promise<void>) {
  try {
    await request
  } finally {
    await queryClient.invalidateQueries({ queryKey: gameDaysQuery.queryKey })
    void queryClient.invalidateQueries({ queryKey: ['games'] })
  }
}

export function addGameDay(date: string) {
  return changeDays(sendJson('POST', '/api/game-days', { date }))
}

export function updateGameDay(date: string, day: UpdateGameDayRequest) {
  return changeDays(sendJson('PUT', `/api/game-days/${date}`, day))
}

async function changeTables(request: Promise<void>) {
  try {
    await request
  } finally {
    await queryClient.invalidateQueries({ queryKey: tablesQuery.queryKey })
  }
}

export function addTable(number: number) {
  return changeTables(sendJson('POST', '/api/tables', { number }))
}

export function hideTable(number: number, isHidden: boolean) {
  return changeTables(sendJson('PUT', `/api/tables/${number}`, { isHidden }))
}

export function changeTableImage(number: number, image: File) {
  return changeTables(sendImage(`/api/tables/${number}/image`, image))
}

// The codes come from SaveGameDayOutcome.cs and SaveTableOutcome.cs.
const refusals: Record<string, string> = {
  DayNotFound: 'Этого дня больше нет.',
  DayExists: 'Этот день уже есть.',
  DayIsPast: 'Этот день уже прошёл.',
  TableNotFound: 'Этого стола больше нет.',
  TableExists: 'Стол с таким номером уже есть.',
  ...imageRefusals,
}

export function describeClubRefusal(error: unknown): string {
  return describeError(error, refusals)
}
