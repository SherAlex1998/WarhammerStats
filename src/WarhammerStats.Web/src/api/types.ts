// Field names match the JSON of WarhammerStats.Api (RegistrationResponse, PlayerResponse).

export type FactionGroup = 'Imperium' | 'Chaos' | 'Xenos'

export type Faction = {
  id: string
  name: string
  group: FactionGroup
}

export type GameSystem = {
  id: string
  name: string
}

export type ClubTable = {
  number: number
  // The tabletop from above, 60×44 inches.
  imageUrl: string | null
}

export type Player = {
  name: string
  side: 1 | 2
  factionId: string | null
  isMine?: boolean
}

export type Registration = {
  // The API does not return an id yet. The site needs one to join or cancel a game.
  id: number
  gameDate: string
  tableNumber: number
  systemId: string
  points: number | null
  players: Player[]
}

export type NewsPost = {
  id: number
  date: string
  title: string
  text: string
  image: { url: string; alt: string } | null
}
