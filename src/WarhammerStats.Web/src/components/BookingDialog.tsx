import { useState, type FormEvent } from 'react'
import { teamSystems, useReferenceData } from '../api/referenceData'
import type { Player, Registration } from '../api/types'
import { displayName } from '../auth/names'
import { useAccount } from '../auth/session'
import { dayAndMonth, weekday, weekdayAccusative } from '../lib/dates'
import { bookTable, joinGame } from '../store'
import { Dialog } from './Dialog'
import { Choice, duel, FactionField, FormatField, opponentFields, PlayerFields, PointsField, readPlayer, SystemField } from './GameFields'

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

export function BookingDialog({ target, onClose, onBooked }: BookingDialogProps) {
  const { gameDate, tableNumber, game } = target
  const { describeGame, factionsOf } = useReferenceData()
  const account = useAccount()!
  const [systemId, setSystemId] = useState(game?.systemId ?? 'WH40K')
  const [points, setPoints] = useState(2000)
  const [chosenFormat, setChosenFormat] = useState(duel)
  const [hasOpponents, setHasOpponents] = useState(true)

  const hosts = game?.players.filter((player) => player.side === 1) ?? []
  const factions = factionsOf(systemId)
  const hasPoints = systemId !== 'KillTeam'
  const hasFormats = teamSystems.includes(systemId)
  const format = hasFormats ? chosenFormat : duel
  const hasPartner = (game?.opponentsNeeded ?? format.hosts) === 2

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const mySide = game ? 2 : 1
    const us: Player[] = [{ ...readPlayer(form, 'me', mySide), name: displayName(account), accountId: account.id }]
    if (hasPartner) us.push(readPlayer(form, 'partner', mySide))

    if (game) {
      joinGame(game.id, us)
    } else {
      const them = hasOpponents ? opponentFields(format.opponents).map(({ id }) => readPlayer(form, id, 2)) : []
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
    <Dialog
      title={game ? `Игра за столом ${tableNumber}` : `Стол ${tableNumber}`}
      subtitle={`${weekday(gameDate)}, ${dayAndMonth(gameDate)}`}
      onClose={onClose}
    >
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        {game && (
          <p className="text-lg">
            {hosts.length > 1 ? 'Соперники' : 'Соперник'}: {hosts.map((player) => player.name).join(' и ')}. {describeGame(game)}
          </p>
        )}

        {!game && (
          <div className="grid grid-cols-[minmax(0,1fr)_6rem] gap-4 sm:grid-cols-2">
            <SystemField value={systemId} onChange={(value) => setSystemId(value ?? 'WH40K')} />
            {hasPoints && <PointsField value={points} onChange={(value) => setPoints(value ?? 2000)} />}
          </div>
        )}

        {!game && hasFormats && <FormatField format={format} points={hasPoints ? points : null} onChange={setChosenFormat} />}

        <div className="grid gap-4 sm:grid-cols-2">
          <div>
            <p className="mb-1.5 text-sm text-muted">Игрок</p>
            <p className="flex min-h-11 items-center font-medium wrap-anywhere">{displayName(account)}</p>
          </div>
          <FactionField id="me" label="Ваша фракция" factions={factions} />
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
    </Dialog>
  )
}
