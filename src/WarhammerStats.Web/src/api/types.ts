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
}

export type SideSize = 1 | 2

export type Player = {
  name: string
  side: 1 | 2
  factionId: string | null
  // Absent when the name was typed by hand and belongs to nobody on the site.
  accountId?: number
}

export type Role = 'player' | 'admin'

export type SignIn = { method: string; login: string }

export type Account = {
  id: number
  name: string
  role: Role
  // The key is a system id.
  favouriteFactions: Record<string, string>
  signIns: SignIn[]
}

export type Registration = {
  // The API does not return it yet.
  id: number
  gameDate: string
  tableNumber: number
  systemId: string
  // Per side, not per player.
  points: number | null
  opponentsNeeded: SideSize
  players: Player[]
}

export type NewsPost = {
  id: number
  date: string
  title: string
  text: string
  image: { url: string; alt: string } | null
}
