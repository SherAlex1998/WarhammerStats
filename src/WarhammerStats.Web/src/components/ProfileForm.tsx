import { useState, type FormEvent } from 'react'
import type { SignIn } from '../api/types'
import { methodName } from '../auth/methods'
import { displayName } from '../auth/names'
import { findAccountByName, type Profile } from '../auth/session'
import { Field } from './Field'

type ProfileFormProps = {
  profile: Profile
  signIns: SignIn[]
  accountId?: number
  submitLabel: string
  onSubmit: (profile: Profile) => void
}

export function ProfileForm({ profile, signIns, accountId, submitLabel, onSubmit }: ProfileFormProps) {
  const [firstName, setFirstName] = useState(profile.firstName)
  const [lastName, setLastName] = useState(profile.lastName)
  const [showsNick, setShowsNick] = useState(profile.showsNick)
  const [error, setError] = useState('')

  const names = { firstName: firstName.trim(), lastName: lastName.trim() }
  const shownName = displayName(names)

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!names.firstName) return setError('Введите имя.')

    const namesake = findAccountByName(shownName)
    if (namesake && namesake.id !== accountId) return setError(`Игрок «${shownName}» уже есть. Измените имя или фамилию.`)

    setError('')
    onSubmit({ ...names, showsNick })
  }

  return (
    <form onSubmit={submit} className="grid gap-5">
      {signIns.map((signIn) => (
        <div key={signIn.method}>
          <p className="text-sm text-muted">Ник в {methodName(signIn)}</p>
          <p className="mt-1 font-medium wrap-anywhere">{signIn.nick ?? 'Не указан'}</p>
        </div>
      ))}
      {signIns.some((signIn) => signIn.nick) && (
        <label className="flex cursor-pointer items-center gap-3">
          <input type="checkbox" checked={showsNick} onChange={(event) => setShowsNick(event.target.checked)} className="size-5 shrink-0 accent-accent" />
          Показывать мой ник другим игрокам
        </label>
      )}
      <Field label="Имя" id="firstName">
        <input
          id="firstName"
          value={firstName}
          onChange={(event) => setFirstName(event.target.value)}
          required
          maxLength={40}
          autoComplete="given-name"
          aria-describedby="name-error"
          className="field"
        />
      </Field>
      <Field label="Фамилия" id="lastName">
        <input
          id="lastName"
          value={lastName}
          onChange={(event) => setLastName(event.target.value)}
          maxLength={40}
          autoComplete="family-name"
          aria-describedby="name-error"
          className="field"
        />
      </Field>
      <div>
        <p className="text-sm text-muted">Отображаемое имя</p>
        <p className="mt-1 font-medium wrap-anywhere">{shownName || 'Не указано'}</p>
        <p id="name-error" role="alert" className="mt-1.5 text-sm text-accent empty:hidden">
          {error}
        </p>
      </div>
      <button type="submit" className="button-primary">
        {submitLabel}
      </button>
    </form>
  )
}
