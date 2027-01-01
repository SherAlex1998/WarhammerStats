import { useMutation, useSuspenseQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { playerOptionsQuery, useGames } from '../api/games'
import type { GameResponse } from '../api/generated'
import { authorName, confirmMessage, describeReviewRefusal, isAuthor, isMessageChanged, rejectMessage, reviewMessagesQuery } from '../api/messages'
import { useReferenceData } from '../api/referenceData'
import type { ReviewMessage } from '../api/types'
import { GameDetails } from '../components/GameDetails'
import { Toast, useToast } from '../components/Toast'
import { dateInTashkent, dayAndMonth, weekday } from '../lib/dates'
import { GameEditor } from './GameEditor'
import { describeProblem } from './problems'

export function MessageReview() {
  const { data } = useSuspenseQuery(reviewMessagesQuery)
  // The editor needs the players at once: without them the whole page would wait when it opens.
  useSuspenseQuery(playerOptionsQuery)
  const [toast, showToast] = useToast()

  return (
    <>
      <title>Проверка записей | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Проверка записей</h2>
      <p className="mt-1 max-w-3xl text-muted">
        Бот может быть не уверен, что правильно разобрал все сообщения о записи игр. Такие сообщения необходимо валидировать и по
        необходимости исправить вручную.
      </p>
      {data.items.length > 0 ? (
        <ul className="mt-6 grid gap-8">
          {data.items.map((message) => (
            <MessageCard key={message.id} message={message} onDone={showToast} />
          ))}
        </ul>
      ) : (
        <p className="mt-10 text-muted">Всё проверено.</p>
      )}
      {data.totalCount > data.items.length && (
        <p className="mt-8 text-muted">
          Показаны первые {data.items.length} из {data.totalCount}. Остальные появятся, когда вы проверите эти.
        </p>
      )}
      <Toast message={toast} />
    </>
  )
}

function MessageCard({ message, onDone }: { message: ReviewMessage; onDone: (text: string) => void }) {
  const { findFaction } = useReferenceData()
  const [edited, setEdited] = useState<GameResponse | 'new' | null>(null)

  const review = useMutation({
    mutationFn: (action: 'confirm' | 'reject') => (action === 'confirm' ? confirmMessage(message.id) : rejectMessage(message.id)),
    onSuccess: (_, action) => onDone(action === 'confirm' ? 'Подтверждено, игра записана' : 'Отклонено, в запись не попадёт'),
    onError: (error) => isMessageChanged(error) && onDone(describeReviewRefusal(error)),
  })

  function openEditor(game: GameResponse | 'new') {
    review.reset()
    setEdited(game)
  }

  return (
    <li className="border-t border-line pt-6">
      <div className="grid gap-x-12 gap-y-5 lg:grid-cols-2">
        <div>
          <p className="text-sm text-muted">
            {authorName(message)}
            {message.authorName && message.authorUsername && `, @${message.authorUsername}`}
            {message.sentAt && `. ${dayAndMonth(dateInTashkent(new Date(message.sentAt)))}`}
          </p>
          <p className="mt-2 text-lg wrap-anywhere whitespace-pre-line">{message.text}</p>
          <ul className="mt-3 text-accent">
            {message.isCorrected ? <li>Исправлено вручную</li> : message.problems.map((problem) => <li key={problem}>{describeProblem(problem, findFaction)}</li>)}
          </ul>
        </div>
        <div>
          <p className="mb-2 text-sm text-muted">{message.isCorrected ? 'После правки' : 'Как понял бот'}</p>
          <div className="grid gap-5">
            {message.registrations.map((game) => (
              <ParsedGame key={game.id} game={withAuthor(game, message)} onEdit={() => openEditor(game)} />
            ))}
            {message.registrations.length === 0 && (
              <div>
                <p>Игры нет</p>
                <button type="button" onClick={() => openEditor('new')} className="button-quiet mt-3">
                  Записать игру
                </button>
              </div>
            )}
          </div>
        </div>
      </div>
      <div className="mt-5 flex flex-wrap gap-2">
        {message.registrations.length > 0 && (
          <button type="button" disabled={review.isPending} onClick={() => review.mutate('confirm')} className="button-quiet">
            Подтвердить
          </button>
        )}
        <button type="button" disabled={review.isPending} onClick={() => review.mutate('reject')} className="button-quiet">
          Отклонить
        </button>
      </div>
      <p role="alert" className="mt-3 text-accent empty:hidden">
        {review.isError && describeReviewRefusal(review.error)}
      </p>
      {edited && (
        <GameEditor
          game={edited === 'new' ? null : edited}
          message={message}
          onClose={() => setEdited(null)}
          onMessage={onDone}
        />
      )}
    </li>
  )
}

function withAuthor(game: GameResponse, message: ReviewMessage): GameResponse {
  const players = game.players.map((player) => (isAuthor(player) ? { ...player, name: authorName(message) } : player))
  return { ...game, players }
}

function ParsedGame({ game, onEdit }: { game: GameResponse; onEdit: () => void }) {
  const current = useGames().find((item) => item.gameDate === game.gameDate && item.tableNumber === game.tableNumber)
  const withoutSide = game.players.filter((player) => player.side !== 1 && player.side !== 2)
  return (
    <div>
      <p className="mb-1 font-semibold first-letter:uppercase">
        {weekday(game.gameDate)}, {dayAndMonth(game.gameDate)}. {game.tableNumber === null ? 'Стол не указан' : `Стол ${game.tableNumber}`}
      </p>
      <GameDetails game={game} />
      {withoutSide.length > 0 && <p className="mt-2 text-accent">Неясно, за кого играют: {withoutSide.map((player) => player.name).join(', ')}</p>}
      {current && (
        <p className="mt-2 text-accent">
          Стол уже занят: {current.players.map((player) => player.name).join(', ')}. После подтверждения эта игра заменит прежнюю.
        </p>
      )}
      <button type="button" onClick={onEdit} className="button-quiet mt-3">
        Исправить
      </button>
    </div>
  )
}
