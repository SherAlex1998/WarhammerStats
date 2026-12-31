export type {
  AccountResponse as Account,
  AccountRole as Role,
  ClubTableResponse as ClubTable,
  FactionGroup,
  FactionResponse as Faction,
  GameDayResponse as GameDay,
  NewcomerResponse as Newcomer,
  Permission,
  PlayerProfileResponse as PlayerProfile,
  ProfileRequest as Profile,
  SignInResponse as SignIn,
  SystemResponse as GameSystem,
} from './generated'

// The types below are written by hand until their sections of the site work with the API.
// Field names match the JSON of WarhammerStats.Api (RegistrationResponse, PlayerResponse).

export type SideSize = 1 | 2

export type Player = {
  name: string
  side: 1 | 2
  factionId: string | null
  // Absent when the name was typed by hand and belongs to nobody on the site.
  accountId?: number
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
