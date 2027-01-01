export type {
  AccountResponse as Account,
  AccountRole as Role,
  ClubTableResponse as ClubTable,
  FactionGroup,
  FactionResponse as Faction,
  PlayerOptionResponse as PlayerOption,
  PlayerResponse as Player,
  GameDayResponse as GameDay,
  GameResponse as Registration,
  MessageResponse as ReviewMessage,
  NewcomerResponse as Newcomer,
  Permission,
  PlayerProfileResponse as PlayerProfile,
  ProfileRequest as Profile,
  SignInResponse as SignIn,
  SystemResponse as GameSystem,
} from './generated'

export type SideSize = 1 | 2

export type NewsPost = {
  id: number
  date: string
  title: string
  text: string
  image: { url: string; alt: string } | null
}
