import type { Role } from '../api/types'
import { describeSignIn } from '../auth/methods'
import { roleNames } from '../auth/roles'
import { updateAccount, useAccount, useAccounts } from '../auth/session'

export function PlayerRoles() {
  const me = useAccount()!
  const accounts = [...useAccounts()].sort((a, b) => a.name.localeCompare(b.name, 'ru-RU'))

  return (
    <>
      <title>Игроки и роли | Warhammer Tashkent</title>
      <p className="mt-6 text-muted">Администратор может отменить любую игру и менять роли. Свою роль изменить нельзя.</p>
      <ul className="mt-6">
        {accounts.map((account) => (
          <li key={account.id} className="flex items-center justify-between gap-4 px-3 py-2.5 odd:bg-raised">
            <div className="min-w-0">
              <p className="font-medium wrap-anywhere">{account.name}</p>
              <p className="text-sm text-muted wrap-anywhere">{account.signIns.map(describeSignIn).join(', ')}</p>
            </div>
            <select
              value={account.role}
              disabled={account.id === me.id}
              onChange={(event) => updateAccount(account.id, { role: event.target.value as Role })}
              aria-label={`Роль: ${account.name}`}
              className="field w-44 shrink-0 disabled:opacity-60"
            >
              {(Object.keys(roleNames) as Role[]).map((role) => (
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
