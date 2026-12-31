import { useState } from 'react'
import { useReferenceData } from '../api/referenceData'
import type { Registration, ReviewMessage } from '../api/types'
import { GameDetails } from '../components/GameDetails'
import { Toast, useToast } from '../components/Toast'
import { dayAndMonth, weekday } from '../lib/dates'
import { useRegistrations } from '../store'
import { GameEditor } from './GameEditor'
import { describeProblem } from './problems'
import { confirmMessage, correctGame, removeMessage, useReviewMessages } from './reviewStore'

export function MessageReview() {
  const messages = useReviewMessages()
  const [toast, showToast] = useToast()

  return (
    <>
      <title>Проверка записей | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Проверка записей</h2>
      <p className="mt-1 max-w-3xl text-muted">
        Бот может быть не уверен, что правильно разобрал все сообщения о записи игр. Такие сообщения необходимо валидировать и по
        необходимости исправить вручную.
      </p>
      {messages.length > 0 ? (
        <ul className="mt-6 grid gap-8">
          {messages.map((message) => (
            <MessageCard key={message.id} message={message} onDone={showToast} />
          ))}
        </ul>
      ) : (
        <p className="mt-10 text-muted">Всё проверено.</p>
      )}
      <Toast message={toast} />
    </>
  )
}

function MessageCard({ message, onDone }: { message: ReviewMessage; onDone: (text: string) => void }) {
  const { findFaction } = useReferenceData()
  const [edited, setEdited] = useState<Registration | 'new' | null>(null)

  function finish(action: (message: ReviewMessage) => void, text: string) {
    action(message)
    onDone(text)
  }

  return (
    <li className="border-t border-line pt-6">
      <div className="grid gap-x-12 gap-y-5 lg:grid-cols-2">
        <div>
          <p className="text-sm text-muted">
            {message.authorName}
            {message.authorUsername && `, ${message.authorUsername}`}. {dayAndMonth(message.sentAt)}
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
              <ParsedGame key={game.id} game={game} onEdit={() => setEdited(game)} />
            ))}
            {message.registrations.length === 0 && (
              <div>
                <p>Игры нет</p>
                <button type="button" onClick={() => setEdited('new')} className="button-quiet mt-3">
                  Записать игру
                </button>
              </div>
            )}
          </div>
        </div>
      </div>
      <div className="mt-5 flex flex-wrap gap-2">
        {message.registrations.length > 0 && (
          <button type="button" onClick={() => finish(confirmMessage, 'Подтверждено, игра появилась в записи')} className="button-quiet">
            Подтвердить
          </button>
        )}
        <button type="button" onClick={() => finish(removeMessage, 'Отклонено, в запись не попадёт')} className="button-quiet">
          Отклонить
        </button>
      </div>
      {edited && (
        <GameEditor
          game={edited === 'new' ? null : edited}
          messageText={message.text}
          onClose={() => setEdited(null)}
          onSave={(game) => correctGame(message, game)}
        />
      )}
    </li>
  )
}

function ParsedGame({ game, onEdit }: { game: Registration; onEdit: () => void }) {
  const current = useRegistrations().find((item) => item.gameDate === game.gameDate && item.tableNumber === game.tableNumber)
  return (
    <div>
      <p className="mb-1 font-semibold first-letter:uppercase">
        {weekday(game.gameDate)}, {dayAndMonth(game.gameDate)}. Стол {game.tableNumber}
      </p>
      <GameDetails game={game} />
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
