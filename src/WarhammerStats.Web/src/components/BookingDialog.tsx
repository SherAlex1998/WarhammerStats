import { useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react'
import { describeSystem, factions, systems, systemsWithFactions } from '../api/referenceData'
import type { Player, Registration } from '../api/types'
import { dayAndMonth, weekday, weekdayAccusative } from '../lib/dates'
import { bookTable, joinGame } from '../store'
import { FactionOptions } from './FactionOptions'

export type BookingTarget = {
  gameDate: string
  tableNumber: number
  // Set when the player joins a game that is waiting for an opponent.
  game?: Registration
}

type BookingDialogProps = {
  target: BookingTarget
  onClose: () => void
  onBooked: (message: string) => void
}

const pointOptions = [500, 1000, 1500, 2000, 3000]

export function BookingDialog({ target, onClose, onBooked }: BookingDialogProps) {
  const { gameDate, tableNumber, game } = target
  const dialog = useRef<HTMLDialogElement>(null)
  const [systemId, setSystemId] = useState(game?.systemId ?? 'WH40K')
  const [hasOpponent, setHasOpponent] = useState(true)

  useEffect(() => {
    dialog.current?.showModal()
  }, [])

  const host = game?.players[0]
  const hasFactions = systemsWithFactions.includes(systemId)
  const hasPoints = systemId !== 'KillTeam'

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (name: string) => String(form.get(name) ?? '').trim()
    const me: Player = { name: text('name'), side: game ? 2 : 1, factionId: text('faction') || null, isMine: true }

    if (game) {
      joinGame(game.id, me)
    } else {
      const opponent: Player = { name: text('opponent'), side: 2, factionId: text('opponentFaction') || null }
      bookTable({
        gameDate,
        tableNumber,
        systemId,
        points: hasPoints ? Number(text('points')) : null,
        players: hasOpponent ? [me, opponent] : [me],
      })
    }

    onBooked(`Стол ${tableNumber}: Регистрация на ${weekdayAccusative(gameDate)}, ${dayAndMonth(gameDate)}`)
    onClose()
  }

  return (
    <dialog
      ref={dialog}
      onClose={onClose}
      onClick={(event) => event.target === dialog.current && onClose()}
      aria-labelledby="booking-title"
      className="mx-auto mt-auto mb-0 max-h-[92dvh] w-full max-w-lg overflow-y-auto bg-ground text-ink backdrop:bg-deep/80 sm:mb-auto"
    >
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <div className="-mx-5 -mt-5 flex items-start justify-between gap-4 bg-raised px-5 py-4 sm:-mx-6 sm:-mt-6 sm:px-6">
          <div>
            <h2 id="booking-title" className="text-4xl">
              {game ? `Игра за столом ${tableNumber}` : `Стол ${tableNumber}`}
            </h2>
            <p className="mt-1 text-muted">
              {weekday(gameDate)}, {dayAndMonth(gameDate)}
            </p>
          </div>
          <button type="button" onClick={onClose} aria-label="Закрыть" className="-mt-1 -mr-2 size-11 text-2xl text-muted hover:text-ink">
            ×
          </button>
        </div>

        {host && (
          <p className="text-lg">
            Соперник: {host.name}. {describeSystem(systemId, game?.points ?? null)}
          </p>
        )}

        {!game && (
          <div className="grid grid-cols-[minmax(0,1fr)_6rem] gap-4 sm:grid-cols-2">
            <Field label="Система" id="system">
              <select id="system" value={systemId} onChange={(event) => setSystemId(event.target.value)} className="field">
                {systems.map((system) => (
                  <option key={system.id} value={system.id}>
                    {system.name}
                  </option>
                ))}
              </select>
            </Field>
            {hasPoints && (
              <Field label="Очки" id="points">
                <select id="points" name="points" defaultValue={2000} className="field">
                  {pointOptions.map((points) => (
                    <option key={points} value={points}>
                      {points.toLocaleString('ru-RU')}
                    </option>
                  ))}
                </select>
              </Field>
            )}
          </div>
        )}

        <PlayerFields nameLabel="Ваше имя или ник" nameId="name" factionLabel="Ваша фракция" factionId="faction" hasFactions={hasFactions} />

        {!game && (
          <>
            <fieldset>
              <legend className="mb-1.5 text-sm text-muted">Соперник</legend>
              <div className="grid grid-cols-2 gap-2">
                <OpponentOption label="Уже есть" isChecked={hasOpponent} onChange={() => setHasOpponent(true)} />
                <OpponentOption label="Ищу соперника" isChecked={!hasOpponent} onChange={() => setHasOpponent(false)} />
              </div>
            </fieldset>
            {hasOpponent && (
              <PlayerFields nameLabel="Имя или ник соперника" nameId="opponent" factionLabel="Фракция соперника" factionId="opponentFaction" hasFactions={hasFactions} />
            )}
          </>
        )}

        <button type="submit" className="button-primary">
          {game ? 'Записаться на игру' : `Занять стол ${tableNumber}`}
        </button>
      </form>
    </dialog>
  )
}

function Field({ label, id, children }: { label: string; id: string; children: ReactNode }) {
  return (
    <div className="min-w-0">
      <label htmlFor={id} className="mb-1.5 block text-sm text-muted">
        {label}
      </label>
      {children}
    </div>
  )
}

type PlayerFieldsProps = {
  nameLabel: string
  nameId: string
  factionLabel: string
  factionId: string
  hasFactions: boolean
}

function PlayerFields({ nameLabel, nameId, factionLabel, factionId, hasFactions }: PlayerFieldsProps) {
  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <Field label={nameLabel} id={nameId}>
        <input id={nameId} name={nameId} required maxLength={40} autoComplete="off" className="field" />
      </Field>
      {hasFactions && (
        <Field label={factionLabel} id={factionId}>
          <select id={factionId} name={factionId} defaultValue="" className="field">
            <option value="">Не выбрана</option>
            <FactionOptions factions={factions} />
          </select>
        </Field>
      )}
    </div>
  )
}

function OpponentOption({ label, isChecked, onChange }: { label: string; isChecked: boolean; onChange: () => void }) {
  return (
    <label className="choice flex cursor-pointer items-center justify-center px-2 text-center has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent">
      <input type="radio" name="opponentMode" checked={isChecked} onChange={onChange} className="sr-only" />
      {label}
    </label>
  )
}
