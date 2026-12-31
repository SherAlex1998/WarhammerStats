import { useState, type FormEvent } from 'react'
import { createId } from '../api/mock'
import { teamSystems, useReferenceData } from '../api/referenceData'
import type { Registration, SideSize } from '../api/types'
import { Dialog } from '../components/Dialog'
import { Field } from '../components/Field'
import { duel, FormatField, formats, opponentFields, PlayerFields, type PlayerLabels, PointsField, readPlayer, SystemField } from '../components/GameFields'
import { dayAndMonth, weekday } from '../lib/dates'
import { useTables, useUpcomingDays } from '../store'

type GameEditorProps = {
  // Null when the bot has not found a game in the message.
  game: Registration | null
  messageText: string
  onClose: () => void
  onSave: (game: Registration) => void
}

function hostFields(count: SideSize): PlayerLabels[] {
  const host = { id: 'host', nameLabel: 'Имя или ник игрока', factionLabel: 'Фракция игрока' }
  return count === 1 ? [host] : [host, { id: 'partner', nameLabel: 'Имя или ник напарника', factionLabel: 'Фракция напарника' }]
}

export function GameEditor({ game, messageText, onClose, onSave }: GameEditorProps) {
  const { factionsOf } = useReferenceData()
  const sideOf = (side: 1 | 2) => game?.players.filter((player) => player.side === side) ?? []
  const hosts = sideOf(1)
  const opponents = sideOf(2)

  const upcomingDays = useUpcomingDays().map((day) => day.date)
  const [gameDate, setGameDate] = useState(game?.gameDate ?? upcomingDays[0] ?? '')
  const [systemId, setSystemId] = useState(game ? game.systemId : 'WH40K')
  const [points, setPoints] = useState(game ? game.points : 2000)
  const [chosenFormat, setChosenFormat] = useState(
    formats.find((item) => item.hosts === hosts.length && item.opponents === opponents.length) ?? duel,
  )
  const tables = useTables().filter((table) => !table.isHidden || table.number === game?.tableNumber)
  const [tableNumber, setTableNumber] = useState(game?.tableNumber ?? tables[0]!.number)

  const factions = factionsOf(systemId ?? 'WH40K')
  const hasPoints = systemId !== 'KillTeam'
  const hasFormats = systemId === null || teamSystems.includes(systemId)
  const format = hasFormats ? chosenFormat : duel
  const days = upcomingDays.includes(gameDate) ? upcomingDays : [gameDate, ...upcomingDays]

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    onSave({
      id: game?.id ?? createId(),
      gameDate,
      tableNumber,
      systemId,
      points: hasPoints ? points : null,
      opponentsNeeded: format.opponents,
      players: [
        ...hostFields(format.hosts).map(({ id }) => readPlayer(form, id, 1)),
        ...opponentFields(format.opponents).map(({ id }) => readPlayer(form, id, 2)),
      ],
    })
    onClose()
  }

  return (
    <Dialog title={game ? 'Исправить игру' : 'Записать игру'} subtitle={messageText} onClose={onClose}>
      <form onSubmit={submit} className="grid gap-5 p-5 sm:p-6">
        <div className="grid grid-cols-[minmax(0,1fr)_6rem] gap-4 sm:grid-cols-2">
          <Field label="День" id="gameDate">
            <select id="gameDate" value={gameDate} onChange={(event) => setGameDate(event.target.value)} className="field">
              {days.map((day) => (
                <option key={day} value={day}>
                  {dayAndMonth(day)}, {weekday(day)}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Стол" id="tableNumber">
            <select id="tableNumber" value={tableNumber} onChange={(event) => setTableNumber(Number(event.target.value))} className="field">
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
          <PlayerFields key={fields.id} {...fields} factions={factions} player={hosts[index]} />
        ))}
        {opponentFields(format.opponents).map((fields, index) => (
          <PlayerFields key={fields.id} {...fields} factions={factions} player={opponents[index]} />
        ))}

        <button type="submit" className="button-primary">
          Сохранить
        </button>
      </form>
    </Dialog>
  )
}
