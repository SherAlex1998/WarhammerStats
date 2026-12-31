import { groupNames, useReferenceData } from '../api/referenceData'
import type { FactionGroup, Registration } from '../api/types'
import { FactionMark } from './FactionMark'

const mainGroups: FactionGroup[] = ['Imperium', 'Chaos', 'Xenos']

// The sides of minor games appear only when somebody plays these games.
export function BoardLegend({ games }: { games: Registration[] }) {
  const { factionsOf } = useReferenceData()
  const isPlayed = (group: FactionGroup) =>
    games.some(({ systemId }) => systemId && factionsOf(systemId).some((faction) => faction.group === group))
  const groups = (Object.keys(groupNames) as FactionGroup[]).filter((group) => mainGroups.includes(group) || isPlayed(group))
  return (
    <ul className="flex flex-wrap gap-x-4 gap-y-1 text-sm text-muted">
      {groups.map((group) => (
        <LegendItem key={group} group={group} label={groupNames[group]} />
      ))}
      <LegendItem group={undefined} label="Фракция не указана" />
    </ul>
  )
}

function LegendItem({ group, label }: { group: FactionGroup | undefined; label: string }) {
  return (
    <li className="flex items-center gap-1.5">
      <FactionMark group={group} />
      {label}
    </li>
  )
}
