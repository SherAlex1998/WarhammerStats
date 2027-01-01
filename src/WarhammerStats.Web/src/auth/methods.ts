import type { ComponentType } from 'react'
import type { SignIn } from '../api/types'
import { TelegramSignIn } from './TelegramSignIn'
import { TestSignIn } from './TestSignIn'

type AuthMethod = { id: string; name: string; SignIn: ComponentType<{ next: string }> }

// The API says which of these methods work now.
export const authMethods: AuthMethod[] = [
  { id: 'telegram', name: 'Telegram', SignIn: TelegramSignIn },
  { id: 'test', name: 'Тестовый вход', SignIn: TestSignIn },
]

export function methodName({ method }: SignIn): string {
  return authMethods.find((item) => item.id === method)?.name ?? method
}

export function describeSignIn(signIn: SignIn): string {
  return `${methodName(signIn)}: ${signIn.nickname ? `@${signIn.nickname}` : 'ник не указан'}`
}
