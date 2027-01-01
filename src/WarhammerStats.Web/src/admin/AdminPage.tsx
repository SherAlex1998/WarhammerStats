import { useQuery } from '@tanstack/react-query'
import { Navigate, Outlet, useMatch } from 'react-router'
import { reviewMessagesQuery } from '../api/messages'
import { can } from '../auth/roles'
import { useAccount } from '../auth/session'
import { NoAccess } from '../components/NoAccess'
import { Tabs } from '../components/Tabs'
import { adminSections } from './sections'

export function AdminPage() {
  const account = useAccount()
  const { data: waiting } = useQuery({ ...reviewMessagesQuery, enabled: can(account, 'ReviewMessages') })
  const isIndex = useMatch('/admin')

  const available = adminSections.filter(({ permission }) => can(account, permission))
  const [first] = available
  if (!first) return <NoAccess />
  if (isIndex) return <Navigate to={`/admin/${first.path}`} replace />

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <h1 className="text-5xl md:text-6xl">Административная панель</h1>
      <Tabs
        label="Разделы административной панели"
        tabs={available.map(({ path, label }) => ({ to: `/admin/${path}`, label, count: path === 'review' ? waiting?.totalCount : undefined }))}
      />
      <Outlet />
    </div>
  )
}
