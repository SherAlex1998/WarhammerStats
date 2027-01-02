import { queryOptions, useMutation, useSuspenseQuery } from '@tanstack/react-query'
import { getJson, sendJson } from '../api/client'
import type { GetApiAccountsResponse } from '../api/generated'
import { queryClient } from '../api/queryClient'
import type { Account, Role } from '../api/types'
import { describeSignIn } from '../auth/methods'
import { roleIds, roleNames } from '../auth/roles'
import { useAccount } from '../auth/session'
import { Pager, useRequestedPage } from '../components/Pager'
import { PlayerLink } from '../components/PlayerLink'
import { SearchField, useSearch } from '../components/SearchField'
import { plural } from '../lib/plural'

const PLAYERS_PER_PAGE = 20

function accountsQuery(query: string, page: number) {
  const params = new URLSearchParams({ page: String(page), pageSize: String(PLAYERS_PER_PAGE) })
  if (query) params.set('query', query)
  return queryOptions({
    queryKey: ['accounts', params.toString()],
    queryFn: () => getJson<GetApiAccountsResponse>(`/api/accounts?${params}`),
  })
}

export function PlayerRoles() {
  const me = useAccount()!
  const { query, search } = useSearch()
  const { page: requestedPage, startOfList } = useRequestedPage()
  const { data } = useSuspenseQuery(accountsQuery(query, requestedPage))
  const changeRole = useMutation({
    mutationFn: ({ id, role }: Pick<Account, 'id' | 'role'>) => sendJson('PUT', `/api/accounts/${id}/role`, { role }),
    onSettled: () => queryClient.invalidateQueries({ queryKey: ['accounts'] }),
  })

  return (
    <>
      <title>Игроки и роли | Warhammer Tashkent</title>
      <h2 ref={startOfList} tabIndex={-1} className="mt-8 text-3xl">
        Игроки и роли
      </h2>
      <p className="mt-1 text-muted">Администратору открыта эта панель, ещё он может отменить любую игру. Свою роль изменить нельзя.</p>
      <p role="alert" className="mt-3 text-accent empty:hidden">
        {changeRole.isError && 'Не удалось изменить роль. Попробуйте ещё раз.'}
      </p>
      <div className="mt-6 flex flex-wrap items-center justify-between gap-x-8 gap-y-3">
        <SearchField query={query} label="Найти игрока" placeholder="Имя или ник" onSearch={search} />
        <p role="status" className="text-muted">
          {plural(data.totalCount, ['игрок', 'игрока', 'игроков'])}
        </p>
      </div>
      {data.totalCount === 0 && <p className="mt-10 text-muted">Таких игроков нет. Проверьте имя или ник.</p>}
      <ul className="mt-4">
        {data.items.map((account) => (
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
      <Pager label="Страницы списка игроков" page={data.page} pageCount={data.totalPages} previous="Назад" next="Вперёд" />
    </>
  )
}
