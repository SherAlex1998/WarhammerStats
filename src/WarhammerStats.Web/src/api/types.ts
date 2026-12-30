import type { Role } from '../auth/roles'

// Field names match the JSON of WarhammerStats.Api (RegistrationResponse, PlayerResponse).

export type FactionGroup = 'Imperium' | 'Chaos' | 'Xenos' | 'StarCraft'

export type Faction = {
  id: string
  systemId: string
  name: string
  group: FactionGroup
}

export type GameSystem = {
  id: string
  name: string
}

export type ClubTable = {
  number: number
  imageUrl: string | null
  isHidden: boolean
}

export type GameDay = {
  date: string
  isCancelled: boolean
  // Why the day is cancelled.
  comment: string | null
  // A day with a title is a special event.
  title: string | null
  description: string | null
  isBookingOpen: boolean
}

export type SideSize = 1 | 2

export type Player = {
  name: string
  side: 1 | 2
  factionId: string | null
  // Absent when the name was typed by hand and belongs to nobody on the site.
  accountId?: number
}

export type SignIn = {
  method: string
  // Never changes, unlike the nick.
  externalId: string
  nick: string | null
}

export type Account = {
  id: number
  firstName: string
  lastName: string
  showsNick: boolean
  role: Role
  signIns: SignIn[]
}

export type Registration = {
  // The API does not return it yet.
  id: number
  gameDate: string
  tableNumber: number
  // Null when a message does not name the game.
  systemId: string | null
  // Per side, not per player.
  points: number | null
  opponentsNeeded: SideSize
  players: Player[]
}

// A message from Telegram that the bot is not sure about.
export type ReviewMessage = {
  id: number
  authorName: string
  authorUsername: string | null
  sentAt: string
  text: string
  problems: string[]
  registrations: Registration[]
  isCorrected?: boolean
}

export type NewsPost = {
  id: number
  date: string
  title: string
  text: string
  image: { url: string; alt: string } | null
}
