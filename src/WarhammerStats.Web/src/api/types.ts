import type { GameResponse, PlayerResponse } from './generated'

export type {
  AccountResponse as Account,
  AccountRole as Role,
  ClubTableResponse as ClubTable,
  FactionGroup,
  FactionResponse as Faction,
  PlayerOptionResponse as PlayerOption,
  GameDayResponse as GameDay,
  MessageResponse as ReviewMessage,
  NewcomerResponse as Newcomer,
  Permission,
  PlayerProfileResponse as PlayerProfile,
  ProfileRequest as Profile,
  SignInResponse as SignIn,
  SystemResponse as GameSystem,
} from './generated'

export type SideSize = 1 | 2

// The played games are still invented and have only a part of what the API sends.
export type Player = Pick<PlayerResponse, 'name' | 'side' | 'factionId'> & {
  accountId?: number | null
  // Only registered players have their own page.
  isRegistered?: boolean
}

export type Registration = Omit<GameResponse, 'players' | 'systemName' | 'createdByAccountId'> & {
  createdByAccountId?: number | null
  players: Player[]
}

export type NewsPost = {
  id: number
  date: string
  title: string
  text: string
  image: { url: string; alt: string } | null
}
