import { groupNames } from '../api/referenceData'
import type { FactionGroup } from '../api/types'
import { FactionMark } from './FactionMark'

const groups: FactionGroup[] = ['Imperium', 'Chaos', 'Xenos', 'StarCraft']

export function BoardLegend() {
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
