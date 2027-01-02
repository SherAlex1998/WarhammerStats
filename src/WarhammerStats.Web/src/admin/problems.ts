import type { ReferenceData } from '../api/referenceData'

type FindFaction = ReferenceData['findFaction']

function factionNames(ids: string, findFaction: FindFaction): string {
  return ids.split('|').map((id) => findFaction(id)?.name ?? id).join(', ')
}

function quoted(detail: string): string {
  return detail.match(/«(.*?)»/)?.[0] ?? `«${detail}»`
}

const descriptions: Record<string, (detail: string, findFaction: FindFaction) => string> = {
  votes_disagree: () => 'Несколько попыток разбора дали разные ответы',
  invalid_json: () => 'Модель ответила неразборчиво',
  empty_but_looks_like_registration: () => 'Похоже на запись, но игры в сообщении не нашлось',
  no_table: () => 'Стол не указан',
  unknown_table: (table) => `Стола ${table} в клубе нет, или он скрыт`,
  same_table_twice: (table) => `Две игры на столе ${table}`,
  table_taken: (table) => `Стол ${table} уже занят другой игрой`,
  day_cancelled: () => 'Этот день отменён',
  booking_closed: () => 'Запись на этот день закрыта',
  table_not_in_text: (table) => `Бот указал стол ${table}, в сообщении его нет`,
  points_not_in_text: (points) => `Бот указал ${points} очков, в сообщении такого числа нет`,
  players: () => 'Не получилось разделить игроков на две стороны',
  name_not_in_text: (name) => `Бот указал игрока ${quoted(name)}, в сообщении его нет`,
  player_is_faction: (name) => `${quoted(name)} похоже на фракцию, а не на игрока`,
  player_without_nickname: (name) => `У игрока ${quoted(name)} не указан ник, выберите игрока`,
  no_quote: (name) => `Непонятно, откуда взялась фракция игрока ${quoted(name)}`,
  quote_not_in_text: (quote) => `Слов ${quoted(quote)} в сообщении нет`,
  unknown_alias: (quote) => `Фракции ${quoted(quote)} нет в словаре`,
  dict_conflict: (quote) => `${quoted(quote)} может быть другой фракцией`,
  dict_sees_more: (ids, findFaction) => `Пропущена фракция: ${factionNames(ids, findFaction)}`,
  faction_of_other_game: (ids, findFaction) => `Фракции из другой игры: ${factionNames(ids, findFaction)}`,
  several_days: () => 'Названо несколько дней',
}

// The codes come from AnswerChecker.cs, RegistrationParser.cs, BookingChecker.cs and PostgresMessageStore.cs.
export function describeProblem(problem: string, findFaction: FindFaction): string {
  const [code = '', ...detail] = problem.split(':')
  return descriptions[code]?.(detail.join(':'), findFaction) ?? problem
}
