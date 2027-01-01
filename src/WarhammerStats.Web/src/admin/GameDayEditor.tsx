import { useState, type FormEvent } from 'react'
import { describeClubRefusal, updateGameDay } from '../api/club'
import type { GameDay } from '../api/types'
import { Dialog } from '../components/Dialog'
import { Field } from '../components/Field'
import { Choice } from '../components/GameFields'
import { dayAndMonth, weekday } from '../lib/dates'
import { plural, pluralWord } from '../lib/plural'

type GameDayEditorProps = {
  day: GameDay
  games: number
  onClose: () => void
}

export function GameDayEditor({ day, games, onClose }: GameDayEditorProps) {
  const [isCancelled, setIsCancelled] = useState(day.isCancelled)
  const [isBookingOpen, setIsBookingOpen] = useState(day.isBookingOpen)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)
  const gamesText = plural(games, ['игра', 'игры', 'игр'])
  const registeredText = pluralWord(games, ['зарегистрирована', 'зарегистрировано', 'зарегистрировано'])

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (name: string) => String(form.get(name) ?? '').trim() || null
    // A cancelled day keeps its title and text in case it returns.
    const changes = isCancelled
      ? { ...day, isCancelled, comment: text('comment') }
      : { isCancelled, comment: null, title: text('title'), description: text('description'), isBookingOpen }

    setError('')
    setIsSaving(true)
    try {
      await updateGameDay(day.date, changes)
      onClose()
    } catch (error) {
      setError(describeClubRefusal(error))
      setIsSaving(false)
    }
  }

  return (
    <Dialog title={dayAndMonth(day.date)} subtitle={weekday(day.date)} onClose={onClose}>
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <fieldset>
          <legend className="mb-1.5 text-sm text-muted">Игродень</legend>
          <div className="grid grid-cols-2 gap-2">
            <Choice name="state" label="Состоится" isChecked={!isCancelled} onChange={() => setIsCancelled(false)} />
            <Choice name="state" label="Отменён" isChecked={isCancelled} onChange={() => setIsCancelled(true)} />
          </div>
        </fieldset>

        {isCancelled ? (
          <>
            {games > 0 && (
              <p className="text-accent">
                На этот день уже {registeredText} {gamesText}. В случае отмены игродня пользователи смогут прочесть причину в своём профиле
              </p>
            )}
            <Field label="Причина" id="comment">
              <input id="comment" name="comment" defaultValue={day.comment ?? ''} maxLength={100} autoComplete="off" className="field" />
            </Field>
          </>
        ) : (
          <>
            <Field label="Название игродня, если это не рядовой игродень" id="title">
              <input id="title" name="title" defaultValue={day.title ?? ''} maxLength={40} autoComplete="off" placeholder="Турнир" className="field" />
            </Field>
            <Field label="Текст для игроков" id="description">
              <textarea id="description" name="description" defaultValue={day.description ?? ''} rows={4} maxLength={1000} className="field py-2" />
            </Field>
            <fieldset>
              <legend className="mb-1.5 text-sm text-muted">Запись на столы</legend>
              <div className="grid grid-cols-2 gap-2">
                <Choice name="booking" label="Открыта" isChecked={isBookingOpen} onChange={() => setIsBookingOpen(true)} />
                <Choice name="booking" label="Закрыта" isChecked={!isBookingOpen} onChange={() => setIsBookingOpen(false)} />
              </div>
              {!isBookingOpen && (
                <p className="mt-2 text-sm text-muted">
                  День останется в списке, но занять стол будет нельзя.{games > 0 && ` Уже записанные игры (${games}) сохранятся.`}
                </p>
              )}
            </fieldset>
          </>
        )}

        <p role="alert" className="text-accent empty:hidden">
          {error}
        </p>

        <button type="submit" disabled={isSaving} className="button-primary">
          Сохранить
        </button>
      </form>
    </Dialog>
  )
}
