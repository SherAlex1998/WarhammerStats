import type { PlayerRequest } from '../api/generated'
import type { PlayerOption } from '../api/types'

export const playerListId = 'players'

export function labelOf({ name, isRegistered }: PlayerOption): string {
  return isRegistered ? name : `${name} (из Telegram)`
}

// Suggestions for the fields with players.
export function PlayerList({ options, author }: { options: PlayerOption[]; author?: string }) {
  return (
    <datalist id={playerListId}>
      {author && <option value={author} />}
      {options.map((option) => (
        <option key={option.id} value={labelOf(option)} />
      ))}
    </datalist>
  )
}

// Throws an error with a text for the person when it is not clear who is meant.
export function readPlayerRequest(form: FormData, id: string, options: PlayerOption[]): PlayerRequest {
  const text = String(form.get(id) ?? '').trim()
  const factionId = String(form.get(`${id}Faction`) ?? '') || null

  const wanted = text.toLocaleLowerCase('ru-RU')
  const matches = options.filter((option) => labelOf(option).toLocaleLowerCase('ru-RU') === wanted)
  if (matches.length > 1) throw new Error(`Игроков «${text}» несколько. Впишите ник в Telegram, например @ivan.`)
  if (matches[0]) return { accountId: matches[0].id, factionId }

  if (/^@[A-Za-z0-9_]{3,32}$/.test(text)) return { nickname: text, factionId }
  throw new Error(`Игрока «${text}» нет в списке. Выберите его из подсказок или впишите ник в Telegram, например @ivan.`)
}
