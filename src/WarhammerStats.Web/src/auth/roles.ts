import type { Account, Permission, Role } from '../api/types'

export const roleNames: Record<Role, string> = {
  User: 'Пользователь',
  Admin: 'Администратор',
}

export const roleIds = Object.keys(roleNames) as Role[]

// The API decides what a role may do and checks it. Here it only hides pages and buttons.
export function can(account: Account | null, permission: Permission): boolean {
  return account?.permissions.includes(permission) ?? false
}
