import type { Account, Role } from '../api/types'

export type Permission = 'book' | 'cancelAnyGame' | 'manageRoles'

const permissions: Record<Role, Permission[]> = {
  player: ['book'],
  admin: ['book', 'cancelAnyGame', 'manageRoles'],
}

export const roleNames: Record<Role, string> = {
  player: 'Игрок',
  admin: 'Администратор',
}

export function can(account: Account | null, permission: Permission): boolean {
  return account !== null && permissions[account.role].includes(permission)
}
