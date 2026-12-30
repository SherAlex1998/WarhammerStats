import { Link, NavLink, Outlet } from 'react-router'
import { describeSignIn } from '../auth/methods'
import { can, roleNames } from '../auth/roles'
import { useAccount } from '../auth/session'

const views = [
  { to: '/profile', label: 'Мой профиль' },
  { to: '/profile/players', label: 'Игроки и роли' },
]

export function AccountPage() {
  const account = useAccount()!

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <div className="flex flex-wrap items-start justify-between gap-x-8 gap-y-4">
        <div className="min-w-0">
          <h1 className="text-5xl wrap-anywhere md:text-6xl">{account.name}</h1>
          <p className="mt-2 text-muted">
            {roleNames[account.role]}. {account.signIns.map(describeSignIn).join(', ')}
          </p>
        </div>
        <Link to="/logout" className="button-quiet">
          Выйти
        </Link>
      </div>

      {can(account, 'manageRoles') && (
        <nav aria-label="Разделы кабинета" className="mt-6 flex border-b-4 border-accent">
          {views.map((view) => (
            <NavLink
              key={view.to}
              end
              to={view.to}
              className="flex min-h-12 items-center border-b-4 border-transparent px-4 text-lg font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink"
            >
              {view.label}
            </NavLink>
          ))}
        </nav>
      )}

      <Outlet />
    </div>
  )
}
