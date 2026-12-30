import type { FactionGroup } from '../api/types'
import { groupColors } from './Board'

// The small colored bar next to a player or a legend label. No group means the faction is unknown.
export function FactionMark({ group }: { group: FactionGroup | undefined }) {
  return (
    <span
      className={`h-3.5 w-1.5 shrink-0 ${group ? '' : 'hatched'}`}
      style={group && { background: groupColors[group] }}
    />
  )
}
