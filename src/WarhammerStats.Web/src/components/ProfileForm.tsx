import { useState, type FormEvent } from 'react'
import { ApiError } from '../api/client'
import type { Profile, SignIn } from '../api/types'
import { methodName } from '../auth/methods'
import { Field } from './Field'

// The API refuses longer names. A name from Telegram can be longer.
const NAME_LIMIT = 64

type ProfileFormProps = {
  profile: Profile
  signIns: SignIn[]
  submitLabel: string
  onSubmit: (profile: Profile) => Promise<void>
}

export function ProfileForm({ profile, signIns, submitLabel, onSubmit }: ProfileFormProps) {
  const [name, setName] = useState(profile.name)
  const [showsNickname, setShowsNickname] = useState(profile.showsNickname)
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const newName = name.trim()
    if (!newName) return setError('Введите имя.')
    if (newName.length > NAME_LIMIT) return setError(`Имя длиннее ${NAME_LIMIT} символов. Сократите его.`)

    setError('')
    setIsSaving(true)
    try {
      await onSubmit({ name: newName, showsNickname })
    } catch (error) {
      const isNameTaken = error instanceof ApiError && error.status === 409
      setError(isNameTaken ? `Игрок «${newName}» уже есть. Выберите другое имя.` : 'Не удалось сохранить. Попробуйте ещё раз.')
    }
    setIsSaving(false)
  }

  return (
    <form onSubmit={submit} className="grid gap-5">
      {signIns.map((signIn) => (
        <div key={signIn.method}>
          <p className="text-sm text-muted">Ник в {methodName(signIn)}</p>
          <p className="mt-1 font-medium wrap-anywhere">{signIn.nickname ? `@${signIn.nickname}` : 'Не указан'}</p>
        </div>
      ))}
      {signIns.some((signIn) => signIn.nickname) && (
        <label className="flex cursor-pointer items-center gap-3">
          <input type="checkbox" checked={showsNickname} onChange={(event) => setShowsNickname(event.target.checked)} className="size-5 shrink-0 accent-accent" />
          Показывать мой ник другим игрокам
        </label>
      )}
      <div>
        <Field label="Имя, его видят другие игроки" id="name" isRequired>
          <input
            id="name"
            value={name}
            onChange={(event) => setName(event.target.value)}
            required
            maxLength={NAME_LIMIT}
            autoComplete="name"
            aria-describedby="name-error"
            className="field"
          />
        </Field>
        <p id="name-error" role="alert" className="mt-1.5 text-sm text-accent empty:hidden">
          {error}
        </p>
      </div>
      <button type="submit" disabled={isSaving} className="button-primary">
        {submitLabel}
      </button>
    </form>
  )
}
