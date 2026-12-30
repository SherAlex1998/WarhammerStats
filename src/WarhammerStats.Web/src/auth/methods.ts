import type { ComponentType } from 'react'
import type { Account, SignIn } from '../api/types'
import { TelegramSignIn } from './TelegramSignIn'

// All that the site learns from a sign-in method. A new method needs only a new entry in the list below.
export type Identity = SignIn & Pick<Account, 'firstName' | 'lastName'>

export type SignInProps = { onSignedIn: (identity: Identity) => void }

type AuthMethod = { id: string; name: string; SignIn: ComponentType<SignInProps> }

export const authMethods: AuthMethod[] = [{ id: 'telegram', name: 'Telegram', SignIn: TelegramSignIn }]

export function methodName({ method }: SignIn): string {
  return authMethods.find((item) => item.id === method)?.name ?? method
}

export function describeSignIn(signIn: SignIn): string {
  return `${methodName(signIn)}: ${signIn.nick ?? 'ник не указан'}`
}
