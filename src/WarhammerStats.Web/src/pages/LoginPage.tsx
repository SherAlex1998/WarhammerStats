import { useState } from 'react'
import { Navigate, useSearchParams } from 'react-router'
import { authMethods, type Identity } from '../auth/methods'
import { register, signIn, useAccount } from '../auth/session'
import { ProfileForm } from '../components/ProfileForm'

export function LoginPage() {
  const account = useAccount()
  const [params] = useSearchParams()
  const [newcomer, setNewcomer] = useState<Identity | null>(null)

  const requested = params.get('next') ?? ''
  const next = /^\/(?!\/)/.test(requested) ? requested : '/profile'
  if (account) return <Navigate to={next} replace />

  if (newcomer) {
    return (
      <div className="page py-8 md:py-12">
        <title>Регистрация | Warhammer Tashkent</title>
        <div className="mx-auto max-w-md">
          <h1 className="text-5xl">Регистрация</h1>
          <p className="mt-3 mb-6 text-muted">Создайте профиль для возможности использовать сайт</p>
          <ProfileForm
            profile={{ firstName: newcomer.firstName, lastName: newcomer.lastName, showsNick: false }}
            signIns={[newcomer]}
            submitLabel="Зарегистрироваться"
            onSubmit={(profile) => register(newcomer, profile)}
          />
        </div>
      </div>
    )
  }

  return (
    <div className="page py-8 md:py-12">
      <title>Вход и регистрация | Warhammer Tashkent</title>
      <div className="mx-auto max-w-md">
        <h1 className="text-5xl">Вход и регистрация</h1>
        <p className="mt-3 mb-6 text-muted">
          {next.startsWith('/booking')
            ? 'Для записи необходимо авторизоваться'
            : 'Для использования всех возможностей сайта необходимо авторизоваться'}
        </p>
        <div className="grid gap-3">
          {authMethods.map(({ id, SignIn }) => (
            <SignIn key={id} onSignedIn={(identity) => !signIn(identity) && setNewcomer(identity)} />
          ))}
        </div>
      </div>
    </div>
  )
}
