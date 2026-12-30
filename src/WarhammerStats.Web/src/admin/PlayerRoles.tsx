import { describeSignIn } from '../auth/methods'
import { displayName } from '../auth/names'
import { type Role, roleIds, roles } from '../auth/roles'
import { updateAccount, useAccount, useAccounts } from '../auth/session'
import { PlayerLink } from '../components/PlayerLink'

export function PlayerRoles() {
  const me = useAccount()!
  const accounts = [...useAccounts()].sort((a, b) => displayName(a).localeCompare(displayName(b), 'ru-RU'))

  return (
    <>
      <title>Игроки и роли | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Игроки и роли</h2>
      <p className="mt-1 text-muted">Администратору открыта эта панель, ещё он может отменить любую игру. Свою роль изменить нельзя.</p>
      <ul className="mt-6">
        {accounts.map((account) => (
          <li key={account.id} className="flex items-center justify-between gap-4 px-3 py-2.5 odd:bg-raised">
            <div className="min-w-0">
              <p className="font-medium wrap-anywhere">
                <PlayerLink player={{ name: displayName(account), accountId: account.id }} />
              </p>
              <p className="text-sm text-muted wrap-anywhere">{account.signIns.map(describeSignIn).join(', ')}</p>
            </div>
            <select
              value={account.role}
              disabled={account.id === me.id}
              onChange={(event) => updateAccount(account.id, { role: event.target.value as Role })}
              aria-label={`Роль: ${displayName(account)}`}
              className="field w-44 shrink-0 disabled:opacity-60"
            >
              {roleIds.map((role) => (
                <option key={role} value={role}>
                  {roles[role].name}
                </option>
              ))}
            </select>
          </li>
        ))}
      </ul>
    </>
  )
}
