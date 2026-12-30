import { useState, type FormEvent } from 'react'
import { factionsOf, systems } from '../api/referenceData'
import { findAccountByName, type Profile } from '../auth/session'
import { FactionOptions } from './FactionOptions'
import { Field } from './Field'

const systemsWithFactions = systems.filter((system) => factionsOf(system.id).length > 0)

type ProfileFormProps = {
  profile: Profile
  accountId?: number
  submitLabel: string
  onSubmit: (profile: Profile) => void
}

export function ProfileForm({ profile, accountId, submitLabel, onSubmit }: ProfileFormProps) {
  const [error, setError] = useState('')

  function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    const name = String(form.get('name')).trim()
    if (!name) return setError('Введите имя.')

    const namesake = findAccountByName(name)
    if (namesake && namesake.id !== accountId) return setError('Это имя уже занято. Добавьте букву фамилии, например «Данил Ш».')

    const favourites = systemsWithFactions.map(({ id }) => [id, String(form.get(id))]).filter(([, factionId]) => factionId)
    setError('')
    onSubmit({ name, favouriteFactions: Object.fromEntries(favourites) })
  }

  return (
    <form onSubmit={submit} className="grid gap-5">
      <Field label="Имя, под которым вас знают в клубе" id="name">
        <input
          id="name"
          name="name"
          defaultValue={profile.name}
          required
          maxLength={40}
          autoComplete="nickname"
          aria-invalid={error !== ''}
          aria-describedby="name-error"
          className="field"
        />
        <p id="name-error" role="alert" className="mt-1.5 text-sm text-accent empty:hidden">
          {error}
        </p>
      </Field>
      <fieldset className="grid gap-5">
        <legend className="mb-4">Любимые фракции. Подставим их при записи на игру.</legend>
        {systemsWithFactions.map(({ id, name }) => (
          <Field key={id} label={name} id={id}>
            <select id={id} name={id} defaultValue={profile.favouriteFactions[id] ?? ''} className="field">
              <option value="">Не выбрана</option>
              <FactionOptions factions={factionsOf(id)} />
            </select>
          </Field>
        ))}
      </fieldset>
      <button type="submit" className="button-primary">
        {submitLabel}
      </button>
    </form>
  )
}
