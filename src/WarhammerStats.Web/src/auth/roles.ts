import type { Account } from '../api/types'

export type Permission = 'book' | 'cancelAnyGame' | 'reviewMessages' | 'manageGameDays' | 'manageTables' | 'manageRoles'

function defineRoles<Id extends string>(roles: Record<Id, { name: string; permissions: Permission[] }>) {
  return roles
}

export const roles = defineRoles({
  user: { name: 'Пользователь', permissions: ['book'] },
  admin: { name: 'Администратор', permissions: ['book', 'cancelAnyGame', 'reviewMessages', 'manageGameDays', 'manageTables', 'manageRoles'] },
})

export type Role = keyof typeof roles

export const roleIds = Object.keys(roles) as Role[]

export function can(account: Account | null, permission: Permission): boolean {
  return account !== null && roles[account.role].permissions.includes(permission)
}
