import { useQuery } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { bookGame, describeRefusal, isOutdated, joinGame, playerOptionsQuery } from '../api/games'
import type { PlayerRequest } from '../api/generated'
import { useReferenceData } from '../api/referenceData'
import type { Registration } from '../api/types'
import { useAccount } from '../auth/session'
import { dayAndMonth, weekday, weekdayAccusative } from '../lib/dates'
import { Dialog } from './Dialog'
import { Choice, duel, FactionField, FormatField, opponentFields, PlayerFields, PointsField, SystemField } from './GameFields'
import { PlayerList, playerListId, readPlayerRequest } from './PlayerList'

export type BookingTarget = {
  gameDate: string
  tableNumber: number
  game?: Registration
}

type BookingDialogProps = {
  target: BookingTarget
  onClose: () => void
  onMessage: (message: string) => void
}

export function BookingDialog({ target, onClose, onMessage }: BookingDialogProps) {
  const { gameDate, tableNumber, game } = target
  const { describeGame, factionsOf, findSystem } = useReferenceData()
  const account = useAccount()!
  const [systemId, setSystemId] = useState(game?.systemId ?? 'WH40K')
  const [points, setPoints] = useState(2000)
  const [chosenFormat, setChosenFormat] = useState(duel)
  const [hasOpponents, setHasOpponents] = useState(true)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)
  const { data: options = [] } = useQuery(playerOptionsQuery)
  const others = options.filter((option) => option.id !== account.id)

  const hosts = game?.players.filter((player) => player.side === 1) ?? []
  const factions = factionsOf(systemId)
  const system = findSystem(systemId)
  const hasPoints = system?.hasPoints ?? false
  const hasFormats = system?.hasTeams ?? false
  const format = hasFormats ? chosenFormat : duel
  const hasPartner = (game?.opponentsNeeded ?? format.hosts) === 2

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const factionId = String(form.get('meFaction') ?? '') || null

    let partner: PlayerRequest | null
    let opponents: PlayerRequest[]
    try {
      partner = hasPartner ? readPlayerRequest(form, 'partner', others) : null
      opponents = !game && hasOpponents ? opponentFields(format.opponents).map(({ id }) => readPlayerRequest(form, id, others)) : []
    } catch (error) {
      return setError((error as Error).message)
    }

    setError('')
    setIsSaving(true)
    try {
      if (game) await joinGame(game.id, { factionId, partner })
      else
        await bookGame({
          gameDate,
          tableNumber,
          systemId,
          points: hasPoints ? points : null,
          opponentsNeeded: format.opponents,
          factionId,
          partner,
          opponents,
        })
      onMessage(`Стол ${tableNumber}: Регистрация на ${weekdayAccusative(gameDate)}, ${dayAndMonth(gameDate)}`)
      onClose()
    } catch (error) {
      setIsSaving(false)
      if (!isOutdated(error)) return setError(describeRefusal(error))
      onMessage(describeRefusal(error))
      onClose()
    }
  }

  return (
    <Dialog
      title={game ? `Игра за столом ${tableNumber}` : `Стол ${tableNumber}`}
      subtitle={`${weekday(gameDate)}, ${dayAndMonth(gameDate)}`}
      onClose={onClose}
    >
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <PlayerList options={others} />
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
            <p className="flex min-h-11 items-center font-medium wrap-anywhere">{account.name}</p>
          </div>
          <FactionField id="me" label="Ваша фракция" factions={factions} />
        </div>
        {hasPartner && <PlayerFields id="partner" nameLabel="Имя или ник напарника" factionLabel="Фракция напарника" factions={factions} listId={playerListId} />}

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
            {hasOpponents && opponentFields(format.opponents).map((fields) => <PlayerFields key={fields.id} {...fields} factions={factions} listId={playerListId} />)}
          </>
        )}

        <p role="alert" className="text-accent empty:hidden">
          {error}
        </p>

        <button type="submit" disabled={isSaving} className="button-primary">
          {game ? 'Записаться на игру' : `Занять стол ${tableNumber}`}
        </button>
      </form>
    </Dialog>
  )
}
