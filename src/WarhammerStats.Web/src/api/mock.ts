import { addDays, endOfNextMonth, gameDaysBetween, isSaturday, todayInTashkent } from '../lib/dates'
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
import type { Account, ClubTable, GameDay, NewsPost, Player, Registration, ReviewMessage, SideSize } from './types'

export const mockTables: ClubTable[] = [table1, table2, table3, table4, table5, table6, table7, table8].map((imageUrl, index) => ({
  number: index + 1,
  imageUrl,
  isHidden: false,
}))

// Everything below is invented data for the prototype. The same seed gives the same games after every reload.

const HISTORY_WEEKS = 26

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
  ...players.map(({ name }, index): Account => {
    const [firstName = '', lastName = ''] = name.split(' ')
    const hasNick = name !== 'Гриша'
    return {
      id: index + 1,
      firstName,
      lastName,
      showsNick: hasNick && index % 2 === 0,
      role: 'user',
      signIns: [{ method: 'telegram', externalId: `demo-${index + 1}`, nick: hasNick ? `@demo_player_${index + 1}` : null }],
    }
  }),
  {
    id: 100,
    firstName: 'Администратор',
    lastName: '',
    showsNick: false,
    role: 'admin',
    signIns: [{ method: 'telegram', externalId: 'demo-admin', nick: '@demo_admin' }],
  },
]

export const demoPlayer = mockAccounts.find((account) => account.firstName === 'Тимур')!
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
  const numbers = mockTables.map((table) => table.number)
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

export function plainGameDay(date: string): GameDay {
  return { date, isCancelled: false, comment: null, title: null, description: null, isBookingOpen: true }
}

const upcomingDays = gameDaysBetween(today, endOfNextMonth(today))

function createGameDays(): GameDay[] {
  const special: Record<number, Partial<GameDay>> = {
    3: {
      title: 'Вечер покраски',
      description: 'Приносите миниатюры, кисти и краски. Поможем новичкам с первым отрядом. Столы для игр тоже свободны.',
    },
    6: {
      title: 'Турнир',
      description: 'Warhammer 40,000, 2 000 очков, три игры за день. Начало в 11:00. Все столы заняты турниром.',
      isBookingOpen: false,
    },
    7: { isCancelled: true, comment: 'Помещение занято' },
  }
  return upcomingDays.map((date, index) => ({ ...plainGameDay(date), ...special[index] }))
}

export const mockGameDays = createGameDays()

function createHistory(): Registration[] {
  return gameDaysBetween(addDays(today, -7 * HISTORY_WEEKS), addDays(today, -1)).flatMap((day) =>
    createGameDay(day, isSaturday(day) ? randomInt(4, mockTables.length) : randomInt(1, 4)),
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

function mockPlayer(name: string, side: 1 | 2, factionId: string | null = null): Player {
  return { name, side, factionId, accountId: players.findIndex((player) => player.name === name) + 1 }
}

function createReviewMessages(): ReviewMessage[] {
  const [firstDay = '', secondDay = '', thirdDay = ''] = upcomingDays
  const takenOn = (day: string) => upcoming.filter((game) => game.gameDate === day).map((game) => game.tableNumber)
  const freeOn = (day: string) => mockTables.map((table) => table.number).filter((number) => !takenOn(day).includes(number))
  const killTeamTable = freeOn(firstDay)[0]!
  const takenTable = takenOn(secondDay)[0]!
  const [teamTable = 1, unclearTable = 2] = freeOn(thirdDay)

  return [
    {
      id: 501,
      authorName: 'Александр Ша',
      authorUsername: '@demo_player_1',
      sentAt: addDays(today, -1),
      text: `Стол ${killTeamTable} Александр Ша vs Тимур килтим, орки vs некроны`,
      problems: ['faction_of_other_game:orks|necrons'],
      registrations: [
        { id: createId(), gameDate: firstDay, tableNumber: killTeamTable, systemId: 'KillTeam', points: null, opponentsNeeded: 1, players: [mockPlayer('Александр Ша', 1), mockPlayer('Тимур', 2)] },
      ],
    },
    {
      id: 502,
      authorName: 'Адлер',
      authorUsername: '@demo_player_4',
      sentAt: addDays(today, -1),
      text: `Стол ${takenTable} Адлер vs Эмиль Death Guard - World Eaters 40к 2000`,
      problems: ['dict_sees_more:world_eaters'],
      registrations: [
        { id: createId(), gameDate: secondDay, tableNumber: takenTable, systemId: 'WH40K', points: 2000, opponentsNeeded: 1, players: [mockPlayer('Адлер', 1), mockPlayer('Эмиль', 2, 'death_guard')] },
      ],
    },
    {
      id: 503,
      authorName: 'Катя',
      authorUsername: null,
      sentAt: addDays(today, -2),
      text: `${teamTable} стол: Катя и Антон vs Далер и Ибрагим 2х2, ваха`,
      problems: ['points_not_in_text:2000'],
      registrations: [
        {
          id: createId(),
          gameDate: thirdDay,
          tableNumber: teamTable,
          systemId: 'WH40K',
          points: 2000,
          opponentsNeeded: 2,
          players: [mockPlayer('Катя', 1), mockPlayer('Антон', 1), mockPlayer('Далер', 2), mockPlayer('Ибрагим', 2)],
        },
      ],
    },
    {
      id: 504,
      authorName: 'Джасур',
      authorUsername: '@demo_player_14',
      sentAt: addDays(today, -2),
      text: `Стол ${unclearTable} Джасур (Space Wolves) vs Таймаз (тау), в субботу или в воскресенье`,
      problems: ['several_days:Saturday|Sunday', 'votes_disagree:2/3'],
      registrations: [
        { id: createId(), gameDate: thirdDay, tableNumber: unclearTable, systemId: null, points: null, opponentsNeeded: 1, players: [mockPlayer('Джасур', 1, 'space_wolves'), mockPlayer('Таймаз', 2, 'tau_empire')] },
      ],
    },
    {
      id: 505,
      authorName: 'Гриша',
      authorUsername: null,
      sentAt: addDays(today, -3),
      text: 'Ребят, а стол 4 кто-нибудь уже занимал?',
      problems: ['empty_but_looks_like_registration'],
      registrations: [],
    },
  ]
}

export const reviewMessages = createReviewMessages()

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
