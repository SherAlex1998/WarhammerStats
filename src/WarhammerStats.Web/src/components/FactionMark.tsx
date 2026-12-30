import type { FactionGroup } from '../api/types'
import { groupColors } from './Board'

export function FactionMark({ group }: { group: FactionGroup | undefined }) {
  return (
    <span
      className={`h-3.5 w-1.5 shrink-0 ${group ? '' : 'hatched'}`}
      style={group && { background: groupColors[group] }}
    />
  )
}
