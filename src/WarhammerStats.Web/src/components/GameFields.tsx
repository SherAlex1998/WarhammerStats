import { useReferenceData } from '../api/referenceData'
import type { Faction, Player, SideSize } from '../api/types'
import { findAccountByName } from '../auth/session'
import { FactionOptions } from './FactionOptions'
import { Field } from './Field'

const pointOptions = [500, 1000, 1500, 2000, 2500, 3000]

export type Format = { label: string; hosts: SideSize; opponents: SideSize }

export const duel: Format = { label: '1 на 1', hosts: 1, opponents: 1 }

export const formats: Format[] = [
  duel,
  { label: '1 на 2', hosts: 1, opponents: 2 },
  { label: '2 на 1', hosts: 2, opponents: 1 },
  { label: '2 на 2', hosts: 2, opponents: 2 },
]

export function readPlayer(form: FormData, id: string, side: Player['side']): Player {
  const text = (name: string) => String(form.get(name) ?? '').trim()
  return { name: text(id), side, factionId: text(`${id}Faction`) || null, accountId: findAccountByName(text(id))?.id }
}

type SelectProps<T> = {
  value: T | null
  onChange: (value: T | null) => void
  // Shows the empty option: a message from Telegram may leave this out.
  canBeUnknown?: boolean
}

export function SystemField({ value, onChange, canBeUnknown = false }: SelectProps<string>) {
  const { systems } = useReferenceData()
  return (
    <Field label="Система" id="system">
      <select id="system" value={value ?? ''} onChange={(event) => onChange(event.target.value || null)} className="field">
        {canBeUnknown && <option value="">Не указана</option>}
        {systems.map((system) => (
          <option key={system.id} value={system.id}>
            {system.name}
          </option>
        ))}
      </select>
    </Field>
  )
}

export function PointsField({ value, onChange, canBeUnknown = false }: SelectProps<number>) {
  const options = value === null || pointOptions.includes(value) ? pointOptions : [...pointOptions, value].sort((a, b) => a - b)
  return (
    <Field label="Очки" id="points">
      <select id="points" value={value ?? ''} onChange={(event) => onChange(Number(event.target.value) || null)} className="field">
        {canBeUnknown && <option value="">Нет</option>}
        {options.map((option) => (
          <option key={option} value={option}>
            {option.toLocaleString('ru-RU')}
          </option>
        ))}
      </select>
    </Field>
  )
}

type FormatFieldProps = {
  format: Format
  points: number | null
  onChange: (format: Format) => void
}

export function FormatField({ format, points, onChange }: FormatFieldProps) {
  const isTeamGame = format.hosts > 1 || format.opponents > 1
  return (
    <fieldset>
      <legend className="mb-1.5 text-sm text-muted">Формат</legend>
      <div className="grid grid-cols-4 gap-2">
        {formats.map((item) => (
          <Choice key={item.label} name="format" label={item.label} isChecked={item === format} onChange={() => onChange(item)} />
        ))}
      </div>
      {isTeamGame && points !== null && (
        <p className="mt-2 text-sm text-muted">
          {points.toLocaleString('ru-RU')} очков на сторону, {format.hosts === format.opponents ? 'по' : 'в паре по'}{' '}
          {(points / 2).toLocaleString('ru-RU')} на игрока.
        </p>
      )}
    </fieldset>
  )
}

export type PlayerLabels = {
  id: string
  nameLabel: string
  factionLabel: string
}

export function opponentFields(count: SideSize): PlayerLabels[] {
  if (count === 1) return [{ id: 'opponent', nameLabel: 'Имя или ник соперника', factionLabel: 'Фракция соперника' }]
  return [
    { id: 'opponent', nameLabel: 'Первый соперник', factionLabel: 'Фракция первого соперника' },
    { id: 'secondOpponent', nameLabel: 'Второй соперник', factionLabel: 'Фракция второго соперника' },
  ]
}

type PlayerFieldsProps = PlayerLabels & {
  factions: Faction[]
  player?: Player
}

export function PlayerFields({ id, nameLabel, factionLabel, factions, player }: PlayerFieldsProps) {
  return (
    <div className="grid gap-4 sm:grid-cols-2">
      <Field label={nameLabel} id={id}>
        <input id={id} name={id} defaultValue={player?.name} required maxLength={40} autoComplete="off" className="field" />
      </Field>
      <FactionField id={id} label={factionLabel} factions={factions} factionId={player?.factionId} />
    </div>
  )
}

type FactionFieldProps = {
  id: string
  label: string
  factions: Faction[]
  factionId?: string | null
}

export function FactionField({ id, label, factions, factionId }: FactionFieldProps) {
  const fieldId = `${id}Faction`
  if (factions.length === 0) return null
  return (
    <Field label={label} id={fieldId}>
      <select id={fieldId} name={fieldId} defaultValue={factionId ?? ''} className="field">
        <option value="">Не выбрана</option>
        <FactionOptions factions={factions} />
      </select>
    </Field>
  )
}

export function Choice({ name, label, isChecked, onChange }: { name: string; label: string; isChecked: boolean; onChange: () => void }) {
  return (
    <label className="choice flex cursor-pointer items-center justify-center px-2 text-center has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent">
      <input type="radio" name={name} checked={isChecked} onChange={onChange} className="sr-only" />
      {label}
    </label>
  )
}
