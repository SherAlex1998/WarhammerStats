import { groupNames } from '../api/referenceData'
import type { Faction, FactionGroup } from '../api/types'

export function FactionOptions({ factions }: { factions: Faction[] }) {
  const groups = (Object.keys(groupNames) as FactionGroup[]).filter((group) => factions.some((faction) => faction.group === group))
  if (groups.length === 1) return <Options factions={factions} />

  return groups.map((group) => (
    <optgroup key={group} label={groupNames[group]}>
      <Options factions={factions.filter((faction) => faction.group === group)} />
    </optgroup>
  ))
}

function Options({ factions }: { factions: Faction[] }) {
  return factions.map((faction) => (
    <option key={faction.id} value={faction.id}>
      {faction.name}
    </option>
  ))
}
