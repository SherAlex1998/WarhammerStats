import { addDays, gameDaysBetween, isSaturday, todayInTashkent } from '../lib/dates'
import paintingImage from '../assets/news/painting.svg'
import terrainImage from '../assets/news/terrain.svg'
import tournamentImage from '../assets/news/tournament.svg'
import table1 from '../assets/tables/1.webp'
import table2 from '../assets/tables/2.webp'
import table3 from '../assets/tables/3.webp'
import table4 from '../assets/tables/4.webp'
import table5 from '../assets/tables/5.webp'
import table6 from '../assets/tables/6.webp'
import table7 from '../assets/tables/7.webp'
import table8 from '../assets/tables/8.webp'
import { teamSystems } from './referenceData'
import type { Account, ClubTable, NewsPost, Player, Registration, SideSize } from './types'

export const tables: ClubTable[] = [table1, table2, table3, table4, table5, table6, table7, table8].map((imageUrl, index) => ({
  number: index + 1,
  imageUrl,
}))

// Everything below is invented data for the prototype. The same seed gives the same games after every reload.

const HISTORY_WEEKS = 26
const BOOKING_DAYS = 30

type MockPlayer = { name: string; factions: string[]; killTeam: string; race: string; activity: number }

const players: MockPlayer[] = [
  { name: 'Александр Ша', factions: ['orks'], killTeam: 'kt_kommandos', race: 'sc_terran', activity: 9 },
  { name: 'Николай', factions: ['space_marines', 'dark_angels'], killTeam: 'kt_angels_of_death', race: 'sc_zerg', activity: 9 },
  { name: 'Тимур', factions: ['necrons'], killTeam: 'kt_hierotek_circle', race: 'sc_protoss', activity: 8 },
  { name: 'Адлер', factions: ['death_guard'], killTeam: 'kt_plague_marines', race: 'sc_terran', activity: 7 },
  { name: 'Александр Ю', factions: ['space_marines'], killTeam: 'kt_phobos_strike_team', race: 'sc_zerg', activity: 7 },
  { name: 'Данил Ш', factions: ['adepta_sororitas'], killTeam: 'kt_novitiates', race: 'sc_protoss', activity: 7 },
  { name: 'Данил Д', factions: ['tyranids', 'genestealer_cults'], killTeam: 'kt_wyrmblade', race: 'sc_terran', activity: 6 },
  { name: 'Никита', factions: ['astra_militarum'], killTeam: 'kt_kasrkin', race: 'sc_zerg', activity: 6 },
  { name: 'Эмиль', factions: ['world_eaters', 'chaos_space_marines'], killTeam: 'kt_legionaries', race: 'sc_protoss', activity: 6 },
  { name: 'Таймаз', factions: ['tau_empire'], killTeam: 'kt_pathfinders', race: 'sc_terran', activity: 5 },
  { name: 'Али', factions: ['black_templars', 'space_marines'], killTeam: 'kt_scout_squad', race: 'sc_zerg', activity: 5 },
  { name: 'Александр О', factions: ['necrons', 'orks'], killTeam: 'kt_canoptek_circle', race: 'sc_protoss', activity: 5 },
  { name: 'Александр Ши', factions: ['aeldari', 'drukhari'], killTeam: 'kt_blades_of_khaine', race: 'sc_terran', activity: 5 },
  { name: 'Джасур', factions: ['space_wolves'], killTeam: 'kt_wolf_scouts', race: 'sc_zerg', activity: 4 },
  { name: 'Катя', factions: ['adeptus_custodes'], killTeam: 'kt_inquisitorial_agents', race: 'sc_protoss', activity: 4 },
  { name: 'Антон', factions: ['thousand_sons'], killTeam: 'kt_warpcoven', race: 'sc_terran', activity: 4 },
  { name: 'Далер', factions: ['blood_angels'], killTeam: 'kt_deathwatch', race: 'sc_zerg', activity: 3 },
  { name: 'Гриша', factions: ['leagues_of_votann'], killTeam: 'kt_hearthkyn_salvagers', race: 'sc_protoss', activity: 3 },
  { name: 'Ибрагим', factions: ['chaos_knights'], killTeam: 'kt_nemesis_claw', race: 'sc_terran', activity: 2 },
  { name: 'Эльёр', factions: ['grey_knights'], killTeam: 'kt_death_korps', race: 'sc_zerg', activity: 2 },
]

export const mockAccounts: Account[] = [
  ...players.map(
    ({ name, factions, killTeam, race }, index): Account => ({
      id: index + 1,
      name,
      role: 'player',
      favouriteFactions: { WH40K: factions[0]!, KillTeam: killTeam, StarCraft: race },
      signIns: [{ method: 'telegram', login: `@demo_player_${index + 1}` }],
    }),
  ),
  { id: 100, name: 'Администратор', role: 'admin', favouriteFactions: {}, signIns: [{ method: 'telegram', login: '@demo_admin' }] },
]

export const demoPlayer = mockAccounts.find((account) => account.name === 'Тимур')!
export const demoAdmin = mockAccounts.find((account) => account.role === 'admin')!

const systemWeights: [string, number][] = [
  ['WH40K', 73],
  ['KillTeam', 13],
  ['StarCraft', 6],
  ['AoS', 5],
  ['HorusHeresy', 3],
]

function createRandom(seed: number): () => number {
  let state = seed
  return () => {
    state = (state + 0x6d2b79f5) | 0
    let value = Math.imul(state ^ (state >>> 15), 1 | state)
    value = (value + Math.imul(value ^ (value >>> 7), 61 | value)) ^ value
    return ((value ^ (value >>> 14)) >>> 0) / 4294967296
  }
}

const random = createRandom(40_000)

function randomInt(min: number, max: number): number {
  return min + Math.floor(random() * (max - min + 1))
}

function pickWeighted<T>(items: T[], weightOf: (item: T) => number): T {
  const total = items.reduce((sum, item) => sum + weightOf(item), 0)
  let rest = random() * total
  for (const item of items) {
    rest -= weightOf(item)
    if (rest <= 0) return item
  }
  return items[items.length - 1]!
}

function pickTables(count: number): number[] {
  const numbers = tables.map((table) => table.number)
  for (let index = numbers.length - 1; index > 0; index--) {
    const other = randomInt(0, index)
    ;[numbers[index], numbers[other]] = [numbers[other]!, numbers[index]!]
  }
  return numbers.slice(0, count)
}

function pickFaction(systemId: string, player: MockPlayer): string | null {
  if (random() <= 0.12) return null
  if (systemId === 'WH40K') return pickWeighted(player.factions, (id) => (id === player.factions[0] ? 3 : 1))
  if (systemId === 'KillTeam') return player.killTeam
  if (systemId === 'StarCraft') return player.race
  return null
}

let nextId = 1

export function createId(): number {
  return nextId++
}

type Format = { hosts: SideSize; opponents: SideSize }

const duel: Format = { hosts: 1, opponents: 1 }
const teamFormats: Format[] = [
  { hosts: 2, opponents: 2 },
  { hosts: 1, opponents: 2 },
  { hosts: 2, opponents: 1 },
]

function pickFormat(systemId: string, spareSeats: number): Format {
  if (!teamSystems.includes(systemId) || spareSeats < 2 || random() > 0.12) return duel
  return pickWeighted(teamFormats, () => 1)
}

function createGame(gameDate: string, tableNumber: number, freePlayers: MockPlayer[], systemId: string, format: Format, isSeeking: boolean): Registration {
  const createSide = (side: 1 | 2, size: number): Player[] =>
    Array.from({ length: size }, () => {
      const player = pickWeighted(freePlayers, (item) => item.activity)
      freePlayers.splice(freePlayers.indexOf(player), 1)
      return { name: player.name, side, factionId: pickFaction(systemId, player), accountId: players.indexOf(player) + 1 }
    })
  const gamePlayers = [...createSide(1, format.hosts), ...createSide(2, isSeeking ? 0 : format.opponents)]

  const points = systemId === 'KillTeam' ? null : random() < 0.75 ? 2000 : 1000
  return { id: createId(), gameDate, tableNumber, systemId, points, opponentsNeeded: format.opponents, players: gamePlayers }
}

function createGameDay(gameDate: string, gameCount: number, seekingCount = 0, firstFormats: Format[] = []): Registration[] {
  const freePlayers = [...players]
  let spareSeats = players.length - gameCount * 2

  return pickTables(gameCount).map((table, index) => {
    const planned = firstFormats[index]
    const systemId = planned ? 'WH40K' : pickWeighted(systemWeights, ([, weight]) => weight)[0]
    const format = planned ?? pickFormat(systemId, spareSeats)
    spareSeats -= format.hosts + format.opponents - 2
    return createGame(gameDate, table, freePlayers, systemId, format, index < seekingCount)
  })
}

const today = todayInTashkent()

export const upcomingDays = gameDaysBetween(today, addDays(today, BOOKING_DAYS))

function createHistory(): Registration[] {
  return gameDaysBetween(addDays(today, -7 * HISTORY_WEEKS), addDays(today, -1)).flatMap((day) =>
    createGameDay(day, isSaturday(day) ? randomInt(4, tables.length) : randomInt(1, 4)),
  )
}

function createUpcoming(): Registration[] {
  const plan: { games: number; seeking: number; formats?: Format[] }[] = [
    { games: 6, seeking: 2, formats: [duel, ...teamFormats] },
    { games: 3, seeking: 1 },
    { games: 2, seeking: 1 },
    { games: 1, seeking: 0 },
    { games: 1, seeking: 1 },
  ]
  return plan.flatMap(({ games, seeking, formats }, index) => createGameDay(upcomingDays[index]!, games, seeking, formats))
}

export const history = createHistory()
export const upcoming = createUpcoming()

export const news: NewsPost[] = [
  {
    id: 12,
    date: addDays(today, -1),
    title: 'Новый террейн на столах 3 и 4',
    text: 'Собрали и покрасили два комплекта руин. Расстановка подходит для игр на 2000 очков. Если что-то отломалось, скажите администратору, починим.',
    image: { url: terrainImage, alt: 'Стол с руинами, контейнерами и бочками, вид сверху' },
  },
  {
    id: 11,
    date: addDays(today, -4),
    title: 'Вечер покраски в воскресенье',
    text: 'Приносите миниатюры, кисти и краски. Поможем новичкам с первым отрядом: грунт, базовые цвета, проливка.',
    image: { url: paintingImage, alt: 'Краски, палитра и кисти на деревянном столе' },
  },
  {
    id: 10,
    date: addDays(today, -8),
    title: 'Записаться на игру можно на сайте',
    text: 'Выберите день и свободный стол, укажите систему и соперника. Если соперника пока нет, оставьте место открытым: его увидят остальные. Запись в Telegram работает как раньше.',
    image: null,
  },
  {
    id: 9,
    date: addDays(today, -12),
    title: 'В январе играем турнир на 1000 очков',
    text: 'Системы и расстановки объявим заранее. Дату опубликуем после праздников.',
    image: { url: tournamentImage, alt: 'Кубики, рулетка и маркеры целей на игровом поле' },
  },
  {
    id: 8,
    date: addDays(today, -17),
    title: 'Собираем заявки на лигу',
    text: 'Лига идёт два месяца, одна игра в неделю в удобный вам день. Пары объявляем по понедельникам. Чтобы участвовать, напишите администратору.',
    image: null,
  },
  {
    id: 7,
    date: addDays(today, -24),
    title: 'Обновили правила клуба',
    text: 'Коротко: столы убираем за собой, о пропуске предупреждаем накануне, чужие миниатюры берём только с разрешения.',
    image: null,
  },
  {
    id: 6,
    date: addDays(today, -31),
    title: 'Kill Team по воскресеньям',
    text: 'Для маленьких отрядов выделили два стола. Партия занимает около двух часов, поэтому за день можно сыграть несколько раз.',
    image: { url: tournamentImage, alt: 'Кубики, рулетка и маркеры целей на игровом поле' },
  },
  {
    id: 5,
    date: addDays(today, -40),
    title: 'Привезли новые краски в общий набор',
    text: 'Добавили базовые цвета, металлики и проливки. Набором можно пользоваться бесплатно в любой игровой день, кисти приносите свои.',
    image: { url: paintingImage, alt: 'Краски, палитра и кисти на деревянном столе' },
  },
  {
    id: 4,
    date: addDays(today, -52),
    title: 'Ищем помощников для сборки террейна',
    text: 'Осталось собрать контейнеры и трубопроводы для двух столов. Опыт не нужен, инструменты есть в клубе.',
    image: { url: terrainImage, alt: 'Стол с руинами, контейнерами и бочками, вид сверху' },
  },
  {
    id: 3,
    date: addDays(today, -63),
    title: 'Учебные игры для новичков',
    text: 'Покажем основные правила на небольших армиях. Своих миниатюр не нужно, дадим клубные. Партия длится полтора часа.',
    image: null,
  },
  {
    id: 2,
    date: addDays(today, -77),
    title: 'Итоги осеннего турнира',
    text: 'Сыграли четыре раунда, до последней партии было неясно, кто победит. Спасибо всем, кто пришёл играть и смотреть.',
    image: { url: tournamentImage, alt: 'Кубики, рулетка и маркеры целей на игровом поле' },
  },
  {
    id: 1,
    date: addDays(today, -95),
    title: 'Клуб открывается после летнего перерыва',
    text: 'Играем по выходным, как и раньше. Расписание и свободные столы смотрите в записи.',
    image: null,
  },
]
