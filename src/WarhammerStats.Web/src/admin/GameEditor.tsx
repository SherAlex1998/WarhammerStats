import { useSuspenseQuery } from '@tanstack/react-query'
import { useState, type FormEvent } from 'react'
import { playerOptionsQuery } from '../api/games'
import type { CorrectGameRequest, CorrectPlayerRequest, GameResponse, PlayerResponse } from '../api/generated'
import { AUTHOR, authorName, correctGame, describeReviewRefusal, isAuthor, isMessageChanged } from '../api/messages'
import { useReferenceData } from '../api/referenceData'
import type { ReviewMessage, SideSize } from '../api/types'
import { Dialog } from '../components/Dialog'
import { Field } from '../components/Field'
import { Choice, duel, FormatField, formats, opponentFields, PlayerFields, type PlayerLabels, PointsField, SystemField } from '../components/GameFields'
import { labelOf, PlayerList, playerListId, readPlayerRequest } from '../components/PlayerList'
import { dayAndMonth, weekday } from '../lib/dates'
import { useTables, useUpcomingDays } from '../store'

type GameEditorProps = {
  // Null when the bot has not found a game in the message.
  game: GameResponse | null
  message: ReviewMessage
  onClose: () => void
  onMessage: (text: string) => void
}

function hostFields(count: SideSize): PlayerLabels[] {
  const host = { id: 'host', nameLabel: 'Имя или ник игрока', factionLabel: 'Фракция игрока' }
  return count === 1 ? [host] : [host, { id: 'partner', nameLabel: 'Имя или ник напарника', factionLabel: 'Фракция напарника' }]
}

export function GameEditor({ game, message, onClose, onMessage }: GameEditorProps) {
  const { factionsOf, findSystem } = useReferenceData()
  const { data: options } = useSuspenseQuery(playerOptionsQuery)
  const hosts = game?.players.filter((player) => player.side === 1) ?? []
  const opponents = game?.players.filter((player) => player.side === 2) ?? []
  const opponentsNeeded = opponents.length || (game?.opponentsNeeded ?? 1)

  const upcomingDays = useUpcomingDays().map((day) => day.date)
  const tables = useTables().filter((table) => !table.isHidden || table.number === game?.tableNumber)
  const [gameDate, setGameDate] = useState(game?.gameDate ?? upcomingDays[0] ?? '')
  const [tableNumber, setTableNumber] = useState(tables.find((table) => table.number === game?.tableNumber)?.number ?? null)
  const [systemId, setSystemId] = useState(game ? game.systemId : 'WH40K')
  const [points, setPoints] = useState(game ? game.points : 2000)
  const [chosenFormat, setChosenFormat] = useState(
    formats.find((item) => item.hosts === hosts.length && item.opponents === opponentsNeeded) ?? duel,
  )
  const [hasOpponents, setHasOpponents] = useState(!game || opponents.length > 0)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  const factions = factionsOf(systemId ?? 'WH40K')
  const system = findSystem(systemId)
  const hasPoints = system?.hasPoints ?? true
  const hasFormats = system?.hasTeams ?? true
  const format = hasFormats ? chosenFormat : duel
  const days = upcomingDays.includes(gameDate) ? upcomingDays : [gameDate, ...upcomingDays]

  // A message may come without its author, for example from a channel.
  const author = message.authorTelegramId ? `${authorName(message)} (автор сообщения)` : undefined

  function findName(player: PlayerResponse): string {
    if (isAuthor(player)) return author ?? ''
    const option = options.find((item) => item.id === player.accountId)
    if (option) return labelOf(option)
    return player.name.startsWith('@') ? player.name : ''
  }

  // A plain name does not tell who it is, so the admin chooses the player.
  function describePlayer(player: PlayerResponse | undefined) {
    if (!player) return {}
    return { defaultName: findName(player), factionId: player.factionId, placeholder: `В сообщении: ${player.name}` }
  }

  function readPlayer(form: FormData, id: string): CorrectPlayerRequest {
    if (author && form.get(id) === author) return { name: AUTHOR, factionId: String(form.get(`${id}Faction`) ?? '') || null }
    const { accountId, nickname, factionId } = readPlayerRequest(form, id, options)
    return { accountId, name: nickname, factionId }
  }

  function readGame(form: FormData): CorrectGameRequest {
    return {
      gameDate,
      tableNumber: tableNumber ?? 0,
      systemId,
      points: hasPoints ? points : null,
      opponentsNeeded: format.opponents,
      hosts: hostFields(format.hosts).map(({ id }) => readPlayer(form, id)),
      opponents: hasOpponents ? opponentFields(format.opponents).map(({ id }) => readPlayer(form, id)) : [],
    }
  }

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    let request: CorrectGameRequest
    try {
      request = readGame(new FormData(event.currentTarget))
    } catch (error) {
      return setError((error as Error).message)
    }

    setError('')
    setIsSaving(true)
    try {
      await correctGame(message.id, game?.id, request)
      onClose()
    } catch (error) {
      setIsSaving(false)
      if (!isMessageChanged(error)) return setError(describeReviewRefusal(error))
      onMessage(describeReviewRefusal(error))
      onClose()
    }
  }

  return (
    <Dialog title={game ? 'Исправить игру' : 'Записать игру'} subtitle={message.text} onClose={onClose}>
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <PlayerList options={options} author={author} />
        <div className="grid grid-cols-[minmax(0,1fr)_6rem] gap-4 sm:grid-cols-2">
          <Field label="День" id="gameDate" isRequired>
            <select id="gameDate" value={gameDate} required onChange={(event) => setGameDate(event.target.value)} className="field">
              {days.map((day) => (
                <option key={day} value={day}>
                  {dayAndMonth(day)}, {weekday(day)}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Стол" id="tableNumber" isRequired>
            <select id="tableNumber" value={tableNumber ?? ''} required onChange={(event) => setTableNumber(Number(event.target.value))} className="field">
              {tableNumber === null && <option value="">Нет</option>}
              {tables.map((table) => (
                <option key={table.number} value={table.number}>
                  {table.number}
                </option>
              ))}
            </select>
          </Field>
          <SystemField value={systemId} onChange={setSystemId} canBeUnknown />
          {hasPoints && <PointsField value={points} onChange={setPoints} canBeUnknown />}
        </div>

        {hasFormats && <FormatField format={format} points={hasPoints ? points : null} onChange={setChosenFormat} />}

        {hostFields(format.hosts).map((fields, index) => (
          <PlayerFields key={fields.id} {...fields} factions={factions} listId={playerListId} {...describePlayer(hosts[index])} />
        ))}
        <fieldset>
          <legend className="mb-1.5 text-sm text-muted">{format.opponents === 2 ? 'Соперники' : 'Соперник'}</legend>
          <div className="grid grid-cols-2 gap-2">
            <Choice name="opponentMode" label="Уже есть" isChecked={hasOpponents} onChange={() => setHasOpponents(true)} />
            <Choice name="opponentMode" label="Ещё не найден" isChecked={!hasOpponents} onChange={() => setHasOpponents(false)} />
          </div>
        </fieldset>
        {hasOpponents &&
          opponentFields(format.opponents).map((fields, index) => (
            <PlayerFields key={fields.id} {...fields} factions={factions} listId={playerListId} {...describePlayer(opponents[index])} />
          ))}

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
