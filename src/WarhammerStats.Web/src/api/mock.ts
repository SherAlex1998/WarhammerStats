import { addDays, isSaturday, nextGameDays, todayInTashkent } from '../lib/dates'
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
import type { ClubTable, NewsPost, Player, Registration } from './types'

// The pictures show the real tables of the club.
export const tables: ClubTable[] = [table1, table2, table3, table4, table5, table6, table7, table8].map((imageUrl, index) => ({
  number: index + 1,
  imageUrl,
}))

// Everything below is invented data for the prototype. The same seed gives the same games after every reload.

const HISTORY_WEEKS = 26

type MockPlayer = { name: string; factions: string[]; activity: number }

const players: MockPlayer[] = [
  { name: 'Александр Ша', factions: ['orks'], activity: 9 },
  { name: 'Николай', factions: ['space_marines', 'dark_angels'], activity: 9 },
  { name: 'Тимур', factions: ['necrons'], activity: 8 },
  { name: 'Адлер', factions: ['death_guard'], activity: 7 },
  { name: 'Александр Ю', factions: ['space_marines'], activity: 7 },
  { name: 'Данил Ш', factions: ['adepta_sororitas'], activity: 7 },
  { name: 'Данил Д', factions: ['tyranids', 'genestealer_cults'], activity: 6 },
  { name: 'Никита', factions: ['astra_militarum'], activity: 6 },
  { name: 'Эмиль', factions: ['world_eaters', 'chaos_space_marines'], activity: 6 },
  { name: 'Таймаз', factions: ['tau_empire'], activity: 5 },
  { name: 'Али', factions: ['black_templars', 'space_marines'], activity: 5 },
  { name: 'Александр О', factions: ['necrons', 'orks'], activity: 5 },
  { name: 'Александр Ши', factions: ['aeldari', 'drukhari'], activity: 5 },
  { name: 'Джасур', factions: ['space_wolves'], activity: 4 },
  { name: 'Катя', factions: ['adeptus_custodes'], activity: 4 },
  { name: 'Антон', factions: ['thousand_sons'], activity: 4 },
  { name: 'Далер', factions: ['blood_angels'], activity: 3 },
  { name: 'Гриша', factions: ['leagues_of_votann'], activity: 3 },
  { name: 'Ибрагим', factions: ['chaos_knights'], activity: 2 },
  { name: 'Эльёр', factions: ['grey_knights'], activity: 2 },
]

const systemWeights: [string, number][] = [
  ['WH40K', 77],
  ['KillTeam', 13],
  ['AoS', 6],
  ['HorusHeresy', 4],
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

let nextId = 1

export function createId(): number {
  return nextId++
}

function createGame(gameDate: string, tableNumber: number, freePlayers: MockPlayer[], seats: 1 | 2): Registration {
  const systemId = pickWeighted(systemWeights, ([, weight]) => weight)[0]
  const gamePlayers: Player[] = []

  for (let side = 1; side <= seats; side++) {
    const player = pickWeighted(freePlayers, (item) => item.activity)
    freePlayers.splice(freePlayers.indexOf(player), 1)

    const isFactionKnown = systemId !== 'AoS' && random() > 0.12
    gamePlayers.push({
      name: player.name,
      side: side as 1 | 2,
      factionId: isFactionKnown ? pickWeighted(player.factions, (id) => (id === player.factions[0] ? 3 : 1)) : null,
    })
  }

  const points = systemId === 'KillTeam' ? null : random() < 0.75 ? 2000 : 1000
  return { id: createId(), gameDate, tableNumber, systemId, points, players: gamePlayers }
}

function createGameDay(gameDate: string, gameCount: number, seekingCount = 0): Registration[] {
  const freePlayers = [...players]
  return pickTables(gameCount).map((table, index) =>
    createGame(gameDate, table, freePlayers, index < seekingCount ? 1 : 2),
  )
}

const today = todayInTashkent()

export const upcomingDays = nextGameDays(today, 4)

function createHistory(): Registration[] {
  return nextGameDays(addDays(today, -7 * HISTORY_WEEKS), 2 * HISTORY_WEEKS + 2)
    .filter((day) => day < today)
    .flatMap((day) => createGameDay(day, isSaturday(day) ? randomInt(4, tables.length) : randomInt(1, 4)))
}

function createUpcoming(): Registration[] {
  const plan = [
    { games: 5, seeking: 2 },
    { games: 3, seeking: 1 },
    { games: 2, seeking: 1 },
    { games: 1, seeking: 0 },
  ]
  return upcomingDays.flatMap((day, index) => createGameDay(day, plan[index]!.games, plan[index]!.seeking))
}

export const history = createHistory()
export const upcoming = createUpcoming()

// Newest first. The pictures are placeholders of different proportions, like photos from real posts.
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
