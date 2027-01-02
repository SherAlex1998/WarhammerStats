import { queryOptions } from '@tanstack/react-query'
import { describeError, getJson, reasonOf, sendJson } from './client'
import type { CorrectGameRequest, GetApiMessagesResponse } from './generated'
import { queryClient } from './queryClient'
import type { Player, ReviewMessage } from './types'

// The bot calls the author this way until the game is confirmed. The same word is in GameBooking.cs.
export const AUTHOR = 'я'

export const reviewMessagesQuery = queryOptions({
  queryKey: ['messages'],
  queryFn: () => getJson<GetApiMessagesResponse>('/api/messages?status=NeedsReview&pageSize=50'),
})

// The list loads again even after a refusal: it may mean that the message has changed.
async function changeMessage(method: 'POST' | 'PUT', url: string, game?: CorrectGameRequest) {
  try {
    await sendJson(method, url, game)
  } finally {
    await queryClient.invalidateQueries({ queryKey: reviewMessagesQuery.queryKey })
    void queryClient.invalidateQueries({ queryKey: ['games'] })
    void queryClient.invalidateQueries({ queryKey: ['players'] })
  }
}

export function confirmMessage(id: number) {
  return changeMessage('POST', `/api/messages/${id}/confirm`)
}

export function rejectMessage(id: number) {
  return changeMessage('POST', `/api/messages/${id}/reject`)
}

// Without a game id the game is new: the bot has not found it.
export function correctGame(messageId: number, gameId: number | undefined, game: CorrectGameRequest) {
  if (gameId === undefined) return changeMessage('POST', `/api/messages/${messageId}/games`, game)
  return changeMessage('PUT', `/api/messages/${messageId}/games/${gameId}`, game)
}

const changedMessage = 'Это сообщение уже проверили или изменили. Список обновлён.'

// The codes come from ReviewOutcome.cs.
const refusals: Record<string, string> = {
  MessageNotFound: changedMessage,
  WrongStatus: changedMessage,
  GameNotFound: changedMessage,
  DayNotFound: 'Такого игродня нет. Добавьте его в разделе «Игродни».',
  TableNotFound: 'Стол не указан, или его нет в клубе. Исправьте игру.',
  TableIsRepeated: 'Две игры записаны за один стол. Исправьте одну из них.',
  GameIsWrong: 'Игра заполнена неправильно. Проверьте систему, очки и состав.',
  SidesAreWrong: 'Непонятно, кто против кого играет. Исправьте игру.',
  PlayerNotFound: 'Выбраны не все игроки. Исправьте игру: выберите игрока из списка или впишите его ник.',
  PlayerIsRepeated: 'Один и тот же игрок указан дважды. Исправьте игру.',
}

export function describeReviewRefusal(error: unknown): string {
  return describeError(error, refusals)
}

export function isMessageChanged(error: unknown): boolean {
  return refusals[reasonOf(error)] === changedMessage
}

export function isAuthor(player: Player): boolean {
  return !player.accountId && player.name.toLowerCase() === AUTHOR
}

export function authorName(message: ReviewMessage): string {
  if (message.authorName) return message.authorName
  return message.authorUsername ? `@${message.authorUsername}` : 'Без имени'
}
