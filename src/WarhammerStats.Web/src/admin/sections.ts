import type { ComponentType } from 'react'
import type { Permission } from '../api/types'
import { GameDayManager } from './GameDayManager'
import { MessageReview } from './MessageReview'
import { PlayerRoles } from './PlayerRoles'
import { TableManager } from './TableManager'

type AdminSection = { path: string; label: string; permission: Permission; Page: ComponentType }

export const adminSections: AdminSection[] = [
  { path: 'review', label: 'Проверка', permission: 'ReviewMessages', Page: MessageReview },
  { path: 'days', label: 'Игродни', permission: 'ManageGameDays', Page: GameDayManager },
  { path: 'tables', label: 'Столы', permission: 'ManageTables', Page: TableManager },
  { path: 'players', label: 'Игроки', permission: 'ManageRoles', Page: PlayerRoles },
]
