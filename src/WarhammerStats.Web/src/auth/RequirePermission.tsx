import { Navigate, Outlet, useLocation } from 'react-router'
import { can, type Permission } from './roles'
import { useAccount } from './session'

export function RequirePermission({ permission }: { permission?: Permission }) {
  const account = useAccount()
  const { pathname, search } = useLocation()

  if (!account) return <Navigate to={`/login?${new URLSearchParams({ next: pathname + search })}`} replace />
  if (permission && !can(account, permission)) {
    return (
      <div className="page py-16">
        <h1 className="text-5xl">Нет доступа</h1>
        <p className="mt-4 text-muted">Эта страница не для вашей роли.</p>
      </div>
    )
  }
  return <Outlet />
}
