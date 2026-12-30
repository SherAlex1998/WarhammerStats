import { useEffect, useRef, useState, type FormEvent } from 'react'
import { describeGame, factionsOf, systems, teamSystems } from '../api/referenceData'
import type { Faction, Player, Registration, SideSize } from '../api/types'
import { findAccountByName, useAccount } from '../auth/session'
import { dayAndMonth, weekday, weekdayAccusative } from '../lib/dates'
import { bookTable, joinGame } from '../store'
import { FactionOptions } from './FactionOptions'
import { Field } from './Field'

export type BookingTarget = {
  gameDate: string
  tableNumber: number
  game?: Registration
}

type BookingDialogProps = {
  target: BookingTarget
  onClose: () => void
  onBooked: (message: string) => void
}

const pointOptions = [500, 1000, 1500, 2000, 2500, 3000]

const formats: { label: string; hosts: SideSize; opponents: SideSize }[] = [
  { label: '1 на 1', hosts: 1, opponents: 1 },
  { label: '1 на 2', hosts: 1, opponents: 2 },
  { label: '2 на 1', hosts: 2, opponents: 1 },
  { label: '2 на 2', hosts: 2, opponents: 2 },
]

export function BookingDialog({ target, onClose, onBooked }: BookingDialogProps) {
  const { gameDate, tableNumber, game } = target
  const account = useAccount()!
  const dialog = useRef<HTMLDialogElement>(null)
  const [systemId, setSystemId] = useState(game?.systemId ?? 'WH40K')
  const [points, setPoints] = useState(2000)
  const [chosenFormat, setChosenFormat] = useState(formats[0]!)
  const [hasOpponents, setHasOpponents] = useState(true)

  useEffect(() => {
    dialog.current?.showModal()
  }, [])

  const hosts = game?.players.filter((player) => player.side === 1) ?? []
  const factions = factionsOf(systemId)
  const hasPoints = systemId !== 'KillTeam'
  const hasFormats = teamSystems.includes(systemId)
  const format = hasFormats ? chosenFormat : formats[0]!
  const isTeamGame = format.hosts > 1 || format.opponents > 1
  const hasPartner = (game?.opponentsNeeded ?? format.hosts) === 2

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const text = (name: string) => String(form.get(name) ?? '').trim()
    const readPlayer = (id: string, side: Player['side']): Player => ({
      name: text(id),
      side,
      factionId: text(`${id}Faction`) || null,
      accountId: findAccountByName(text(id))?.id,
    })

    const mySide = game ? 2 : 1
    const us: Player[] = [{ ...readPlayer('me', mySide), name: account.name, accountId: account.id }]
    if (hasPartner) us.push(readPlayer('partner', mySide))

    if (game) {
      joinGame(game.id, us)
    } else {
      const them = hasOpponents ? opponentFields(format.opponents).map(({ id }) => readPlayer(id, 2)) : []
      bookTable({
        gameDate,
        tableNumber,
        systemId,
        points: hasPoints ? points : null,
        opponentsNeeded: format.opponents,
        players: [...us, ...them],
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

        {game && (
          <p className="text-lg">
            {hosts.length > 1 ? 'Соперники' : 'Соперник'}: {hosts.map((player) => player.name).join(' и ')}. {describeGame(game)}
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
                <select id="points" value={points} onChange={(event) => setPoints(Number(event.target.value))} className="field">
                  {pointOptions.map((option) => (
                    <option key={option} value={option}>
                      {option.toLocaleString('ru-RU')}
                    </option>
                  ))}
                </select>
              </Field>
            )}
          </div>
        )}

        {!game && hasFormats && (
          <fieldset>
            <legend className="mb-1.5 text-sm text-muted">Формат</legend>
            <div className="grid grid-cols-4 gap-2">
              {formats.map((item) => (
                <Choice key={item.label} name="format" label={item.label} isChecked={item === format} onChange={() => setChosenFormat(item)} />
              ))}
            </div>
            {isTeamGame && hasPoints && (
              <p className="mt-2 text-sm text-muted">
                {points.toLocaleString('ru-RU')} очков на сторону, {format.hosts === format.opponents ? 'по' : 'в паре по'}{' '}
                {(points / 2).toLocaleString('ru-RU')} на игрока.
              </p>
            )}
          </fieldset>
        )}

        <div className="grid gap-4 sm:grid-cols-2">
          <div>
            <p className="mb-1.5 text-sm text-muted">Игрок</p>
            <p className="flex min-h-11 items-center font-medium wrap-anywhere">{account.name}</p>
          </div>
          <FactionField key={systemId} id="me" label="Ваша фракция" factions={factions} favourite={account.favouriteFactions[systemId]} />
        </div>
        {hasPartner && <PlayerFields id="partner" nameLabel="Имя или ник напарника" factionLabel="Фракция напарника" factions={factions} />}

        {!game && (
          <>
            <fieldset>
              <legend className="mb-1.5 text-sm text-muted">{format.opponents === 2 ? 'Соперники' : 'Соперник'}</legend>
              <div className="grid grid-cols-2 gap-2">
                <Choice name="opponentMode" label="Уже есть" isChecked={hasOpponents} onChange={() => setHasOpponents(true)} />
                <Choice
                  name="opponentMode"
                  label={`${format.hosts === 2 ? 'Ищем' : 'Ищу'} ${format.opponents === 2 ? 'соперников' : 'соперника'}`}
                  isChecked={!hasOpponents}
                  onChange={() => setHasOpponents(false)}
                />
              </div>
            </fieldset>
            {hasOpponents && opponentFields(format.opponents).map((fields) => <PlayerFields key={fields.id} {...fields} factions={factions} />)}
          </>
        )}

        <button type="submit" className="button-primary">
          {game ? 'Записаться на игру' : `Занять стол ${tableNumber}`}
        </button>
      </form>
    </dialog>
  )
}

type PlayerLabels = {
  id: string
  nameLabel: string
  factionLabel: string
}

function opponentFields(count: SideSize): PlayerLabels[] {
  if (count === 1) return [{ id: 'opponent', nameLabel: 'Имя или ник соперника', factionLabel: 'Фракция соперника' }]
  return [
    { id: 'opponent', nameLabel: 'Первый соперник', factionLabel: 'Фракция первого соперника' },
    { id: 'secondOpponent', nameLabel: 'Второй соперник', factionLabel: 'Фракция второго соперника' },
  ]
}

type PlayerFieldsProps = PlayerLabels & {
  factions: Faction[]
}

function PlayerFields({ id, nameLabel, factionLabel, factions }: PlayerFieldsProps) {
  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <Field label={nameLabel} id={id}>
        <input id={id} name={id} required maxLength={40} autoComplete="off" className="field" />
      </Field>
      <FactionField id={id} label={factionLabel} factions={factions} />
    </div>
  )
}

type FactionFieldProps = {
  id: string
  label: string
  factions: Faction[]
  favourite?: string
}

function FactionField({ id, label, factions, favourite = '' }: FactionFieldProps) {
  const factionId = `${id}Faction`
  if (factions.length === 0) return null
  return (
    <Field label={label} id={factionId}>
      <select id={factionId} name={factionId} defaultValue={favourite} className="field">
        <option value="">Не выбрана</option>
        <FactionOptions factions={factions} />
      </select>
    </Field>
  )
}

function Choice({ name, label, isChecked, onChange }: { name: string; label: string; isChecked: boolean; onChange: () => void }) {
  return (
    <label className="choice flex cursor-pointer items-center justify-center px-2 text-center has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent">
      <input type="radio" name={name} checked={isChecked} onChange={onChange} className="sr-only" />
      {label}
    </label>
  )
}
