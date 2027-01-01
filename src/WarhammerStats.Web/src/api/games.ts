import { queryOptions, useSuspenseQuery } from '@tanstack/react-query'
import { ApiError, describeError, getJson, sendJson } from './client'
import type { BookGameRequest, GetApiGamesMineResponse, GetApiPlayersResponse, JoinGameRequest } from './generated'
import { queryClient } from './queryClient'
import type { Account, Registration } from './types'

const gamesQuery = queryOptions({
  queryKey: ['games'],
  queryFn: () => getJson<Registration[]>('/api/games'),
})

export const myGamesQuery = queryOptions({
  queryKey: ['games', 'mine'],
  queryFn: () => getJson<GetApiGamesMineResponse>('/api/games/mine'),
})

export const playerOptionsQuery = queryOptions({
  queryKey: ['players'],
  queryFn: () => getJson<GetApiPlayersResponse>('/api/players'),
  staleTime: 60_000,
})

export function useGames(): Registration[] {
  return useSuspenseQuery(gamesQuery).data
}

// A refusal often means that somebody has changed the games, so the lists load again in any case.
async function changeGames(url: string, request?: BookGameRequest | JoinGameRequest) {
  try {
    await sendJson('POST', url, request)
  } finally {
    await queryClient.invalidateQueries({ queryKey: gamesQuery.queryKey })
    void queryClient.invalidateQueries({ queryKey: playerOptionsQuery.queryKey })
  }
}

export function bookGame(request: BookGameRequest) {
  return changeGames('/api/games', request)
}

export function joinGame(id: number, request: JoinGameRequest) {
  return changeGames(`/api/games/${id}/join`, request)
}

export function cancelGame(id: number) {
  return changeGames(`/api/games/${id}/cancel`)
}

// The codes come from BookingOutcome.cs.
const refusals: Record<string, string> = {
  DayIsClosed: 'Запись на этот день закрыта.',
  TableIsClosed: 'Этот стол занять нельзя.',
  TableIsTaken: 'Этот стол только что заняли. Выберите другой.',
  GameIsWrong: 'Игра заполнена неправильно. Проверьте систему, очки и состав.',
  PlayerNotFound: 'Такого игрока нет. Выберите его из списка или впишите ник в Telegram.',
  PlayerIsRepeated: 'Один и тот же игрок указан дважды.',
  GameNotFound: 'Этой игры больше нет.',
  GameIsFull: 'К этой игре уже присоединились.',
  NotAllowed: 'Отменить игру может только её участник или администратор.',
}

export function describeRefusal(error: unknown): string {
  return describeError(error, refusals)
}

// Somebody has changed the game or the table, so the form does not make sense any more.
export function isOutdated(error: unknown): boolean {
  return error instanceof ApiError && (error.status === 409 || error.status === 404)
}

export function isPlaying(game: Registration, account: Pick<Account, 'id'>): boolean {
  return game.players.some((player) => player.accountId === account.id)
}

export function isSeekingOpponent(game: Registration): boolean {
  return !game.players.some((player) => player.side === 2)
}
