import { useMutation } from '@tanstack/react-query'
import { useState, type ChangeEvent, type FormEvent } from 'react'
import { addTable, changeTableImage, describeClubRefusal, hideTable } from '../api/club'
import { useGames } from '../api/games'
import type { ClubTable } from '../api/types'
import { Board } from '../components/Board'
import { Field } from '../components/Field'
import { plural } from '../lib/plural'
import { useTables } from '../store'

const IMAGE_TYPES = 'image/png,image/jpeg,image/webp'

export function TableManager() {
  const tables = useTables()
  return (
    <>
      <title>Столы | Warhammer Tashkent</title>
      <h2 className="mt-8 text-3xl">Столы</h2>
      <p className="mt-1 text-muted">Скрытый стол нельзя занять. Игры, которые на него уже записаны, остаются.</p>
      <ul className="mt-6 grid gap-x-4 gap-y-8 min-[22.5rem]:grid-cols-2 sm:gap-x-8 md:grid-cols-3 xl:grid-cols-4">
        {tables.map((table) => (
          <TableCard key={table.number} table={table} />
        ))}
      </ul>
      <NewTable tables={tables} />
    </>
  )
}

function TableCard({ table }: { table: ClubTable }) {
  const games = useGames().filter((game) => game.tableNumber === table.number).length

  const change = useMutation({ mutationFn: (action: () => Promise<void>) => action() })

  function changeImage(event: ChangeEvent<HTMLInputElement>) {
    const image = event.target.files?.[0]
    if (image) change.mutate(() => changeTableImage(table.number, image))
    // Lets the person choose the same file again after a mistake.
    event.target.value = ''
  }

  return (
    <li>
      <Board table={table} className={`w-full ${table.isHidden ? 'opacity-40' : ''}`} />
      <p className="mt-2 font-semibold">
        Стол {table.number}
        {table.isHidden && <span className="font-normal text-muted">, скрыт</span>}
      </p>
      <p className="text-sm text-muted">{games > 0 ? `Впереди ${plural(games, ['игра', 'игры', 'игр'])}` : 'Записей нет'}</p>
      <div className="mt-3 grid gap-2">
        <label className="button-quiet cursor-pointer px-3 text-sm has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent">
          Сменить картинку
          <input type="file" accept={IMAGE_TYPES} disabled={change.isPending} onChange={changeImage} aria-label={`Сменить картинку стола ${table.number}`} className="sr-only" />
        </label>
        <button
          type="button"
          disabled={change.isPending}
          onClick={() => change.mutate(() => hideTable(table.number, !table.isHidden))}
          aria-label={`${table.isHidden ? 'Вернуть' : 'Скрыть'} стол ${table.number}`}
          className="button-quiet px-3 text-sm"
        >
          {table.isHidden ? 'Вернуть' : 'Скрыть'}
        </button>
      </div>
      <p role="alert" className="mt-2 text-sm text-accent empty:hidden">
        {change.isError && describeClubRefusal(change.error)}
      </p>
    </li>
  )
}

function NewTable({ tables }: { tables: ClubTable[] }) {
  const nextNumber = Math.max(0, ...tables.map((table) => table.number)) + 1
  const [error, setError] = useState('')
  const [isSaving, setIsSaving] = useState(false)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    const form = event.currentTarget
    const data = new FormData(form)
    const number = Number(data.get('number'))
    const image = data.get('image') as File

    setError('')
    setIsSaving(true)
    let isAdded = false
    try {
      await addTable(number)
      isAdded = true
      form.reset()
      if (image.size > 0) await changeTableImage(number, image)
    } catch (error) {
      setError(`${isAdded ? `Стол ${number} добавлен. ` : ''}${describeClubRefusal(error)}`)
    }
    setIsSaving(false)
  }

  return (
    <form onSubmit={submit} className="mt-12 border-t-4 border-accent pt-4">
      <h3 className="text-3xl">Новый стол</h3>
      <div className="mt-5 grid items-end gap-5 sm:grid-cols-[8rem_minmax(0,1fr)_auto]">
        <Field label="Номер" id="number">
          <input key={nextNumber} id="number" name="number" type="number" min={1} max={99} required defaultValue={nextNumber} className="field" />
        </Field>
        <Field label="Картинка, вид сверху. Можно добавить позже" id="image">
          <input id="image" name="image" type="file" accept={IMAGE_TYPES} className="field py-2 text-muted file:mr-3 file:font-medium file:text-ink" />
        </Field>
        <button type="submit" disabled={isSaving} className="button-primary">
          Добавить стол
        </button>
      </div>
      <p role="alert" className="mt-2 text-accent empty:hidden">
        {error}
      </p>
    </form>
  )
}
