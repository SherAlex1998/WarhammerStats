import type { ComponentType } from 'react'
import type { Permission } from '../auth/roles'
import { GameDayManager } from './GameDayManager'
import { MessageReview } from './MessageReview'
import { PlayerRoles } from './PlayerRoles'
import { TableManager } from './TableManager'

type AdminSection = { path: string; label: string; permission: Permission; Page: ComponentType }

export const adminSections: AdminSection[] = [
  { path: 'review', label: 'Проверка', permission: 'reviewMessages', Page: MessageReview },
  { path: 'days', label: 'Игродни', permission: 'manageGameDays', Page: GameDayManager },
  { path: 'tables', label: 'Столы', permission: 'manageTables', Page: TableManager },
  { path: 'players', label: 'Игроки', permission: 'manageRoles', Page: PlayerRoles },
]
