import { Link } from 'react-router'
import { describeSignIn } from '../auth/methods'
import { displayName } from '../auth/names'
import { roles } from '../auth/roles'
import { useAccount } from '../auth/session'
import { MyProfile } from '../components/MyProfile'

export function AccountPage() {
  const account = useAccount()!

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <div className="flex flex-wrap items-start justify-between gap-x-8 gap-y-4">
        <div className="min-w-0">
          <h1 className="text-5xl wrap-anywhere md:text-6xl">{displayName(account)}</h1>
          <p className="mt-2 text-muted">
            {roles[account.role].name}. {account.signIns.map(describeSignIn).join(', ')}
          </p>
        </div>
        <Link to="/logout" className="button-quiet">
          Выйти
        </Link>
      </div>

      <MyProfile />
    </div>
  )
}
