import { groupNames } from '../api/referenceData'
import type { Faction, FactionGroup } from '../api/types'

// Options for a <select>, grouped by side.
export function FactionOptions({ factions }: { factions: Faction[] }) {
  return (Object.keys(groupNames) as FactionGroup[]).map((group) => {
    const members = factions.filter((faction) => faction.group === group)
    if (members.length === 0) return null
    return (
      <optgroup key={group} label={groupNames[group]}>
        {members.map((faction) => (
          <option key={faction.id} value={faction.id}>
            {faction.name}
          </option>
        ))}
      </optgroup>
    )
  })
}
