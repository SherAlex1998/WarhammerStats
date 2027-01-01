import { useSuspenseQueries } from '@tanstack/react-query'
import { Navigate, useSearchParams } from 'react-router'
import { authMethods } from '../auth/methods'
import { newcomerQuery, register, signInMethodsQuery, signOut, useAccount } from '../auth/session'
import { ProfileForm } from '../components/ProfileForm'

export function LoginPage() {
  const account = useAccount()
  const [{ data: newcomer }, { data: workingMethods }] = useSuspenseQueries({ queries: [newcomerQuery, signInMethodsQuery] })
  const [params] = useSearchParams()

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
            profile={{ name: newcomer.name, showsNickname: false }}
            signIns={[newcomer.signIn]}
            submitLabel="Зарегистрироваться"
            onSubmit={register}
          />
          <button type="button" onClick={() => void signOut()} className="button-quiet mt-3 w-full">
            Войти по-другому
          </button>
        </div>
      </div>
    )
  }

  const methods = authMethods.filter(({ id }) => workingMethods.includes(id))
  return (
    <div className="page py-8 md:py-12">
      <title>Вход и регистрация | Warhammer Tashkent</title>
      <div className="mx-auto max-w-md">
        <h1 className="text-5xl">Вход и регистрация</h1>
        {params.has('failed') && (
          <p role="alert" className="mt-3 text-accent">
            Не получилось войти. Попробуйте ещё раз.
          </p>
        )}
        <p className="mt-3 mb-6 text-muted">
          {next.startsWith('/booking')
            ? 'Для записи необходимо авторизоваться'
            : 'Для использования всех возможностей сайта необходимо авторизоваться'}
        </p>
        <div className="grid gap-6">
          {methods.map(({ id, SignIn }) => (
            <SignIn key={id} next={next} />
          ))}
          {methods.length === 0 && <p>Вход пока не работает, скоро он появится.</p>}
        </div>
      </div>
    </div>
  )
}
