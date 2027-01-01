import { queryOptions, useMutation, useSuspenseQuery } from '@tanstack/react-query'
import { getJson, sendJson } from '../api/client'
import { queryClient } from '../api/queryClient'
import type { Account, Role } from '../api/types'
import { describeSignIn } from '../auth/methods'
import { roleIds, roleNames } from '../auth/roles'
import { useAccount } from '../auth/session'
import { PlayerLink } from '../components/PlayerLink'

const accountsQuery = queryOptions({
  queryKey: ['accounts'],
  queryFn: () => getJson<Account[]>('/api/accounts'),
})

export function PlayerRoles() {
  const me = useAccount()!
  const { data: accounts } = useSuspenseQuery(accountsQuery)
  const changeRole = useMutation({
    mutationFn: ({ id, role }: Pick<Account, 'id' | 'role'>) => sendJson('PUT', `/api/accounts/${id}/role`, { role }),
    onSettled: () => queryClient.invalidateQueries({ queryKey: accountsQuery.queryKey }),
  })

  return (
    <>
      <title>Игроки и роли | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Игроки и роли</h2>
      <p className="mt-1 text-muted">Администратору открыта эта панель, ещё он может отменить любую игру. Свою роль изменить нельзя.</p>
      <p role="alert" className="mt-3 text-accent empty:hidden">
        {changeRole.isError && 'Не удалось изменить роль. Попробуйте ещё раз.'}
      </p>
      <ul className="mt-6">
        {accounts.map((account) => (
          <li key={account.id} className="flex items-center justify-between gap-4 px-3 py-2.5 odd:bg-raised">
            <div className="min-w-0">
              <p className="font-medium wrap-anywhere">
                <PlayerLink player={{ name: account.name, accountId: account.id, isRegistered: true }} />
              </p>
              <p className="text-sm text-muted wrap-anywhere">{account.signIns.map(describeSignIn).join(', ')}</p>
            </div>
            <select
              value={account.role}
              disabled={account.id === me.id || changeRole.isPending}
              onChange={(event) => changeRole.mutate({ id: account.id, role: event.target.value as Role })}
              aria-label={`Роль: ${account.name}`}
              className="field w-44 shrink-0 disabled:opacity-60"
            >
              {roleIds.map((role) => (
                <option key={role} value={role}>
                  {roleNames[role]}
                </option>
              ))}
            </select>
          </li>
        ))}
      </ul>
    </>
  )
}
