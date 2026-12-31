import { Navigate, Outlet, useLocation } from 'react-router'
import type { Permission } from '../api/types'
import { NoAccess } from '../components/NoAccess'
import { can } from './roles'
import { useAccount } from './session'

export function RequirePermission({ permission }: { permission?: Permission }) {
  const account = useAccount()
  const { pathname, search } = useLocation()

  if (!account) return <Navigate to={`/login?${new URLSearchParams({ next: pathname + search })}`} replace />
  if (permission && !can(account, permission)) return <NoAccess />
  return <Outlet />
}
