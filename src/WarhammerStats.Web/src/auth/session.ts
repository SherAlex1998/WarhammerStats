import { useSyncExternalStore } from 'react'
import { mockAccounts } from '../api/mock'
import type { Account } from '../api/types'
import type { Identity } from './methods'

type State = { accounts: Account[]; currentId: number | null }

export type Profile = Pick<Account, 'name' | 'favouriteFactions'>

// Until the site talks to the API, accounts live in the browser tab and survive a reload.
const STORAGE_KEY = 'prototype-session'

let state = restore()
const listeners = new Set<() => void>()

function restore(): State {
  try {
    const saved = sessionStorage.getItem(STORAGE_KEY)
    if (saved) return JSON.parse(saved)
  } catch {
    sessionStorage.removeItem(STORAGE_KEY)
  }
  return { accounts: mockAccounts, currentId: null }
}

function update(next: State) {
  state = next
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(state))
  listeners.forEach((listener) => listener())
}

function subscribe(listener: () => void) {
  listeners.add(listener)
  return () => listeners.delete(listener)
}

function useSession(): State {
  return useSyncExternalStore(subscribe, () => state)
}

export function useAccounts(): Account[] {
  return useSession().accounts
}

export function useAccount(): Account | null {
  const { accounts, currentId } = useSession()
  return accounts.find((account) => account.id === currentId) ?? null
}

export function findAccountByName(name: string): Account | undefined {
  const wanted = name.trim().toLocaleLowerCase('ru-RU')
  return state.accounts.find((account) => account.name.toLocaleLowerCase('ru-RU') === wanted)
}

// Returns false for a person without an account: they have to register first.
export function signIn(identity: Identity): boolean {
  const account = state.accounts.find(({ signIns }) =>
    signIns.some((item) => item.method === identity.method && item.login === identity.login),
  )
  if (!account) return false

  update({ ...state, currentId: account.id })
  return true
}

export function register({ method, login }: Identity, profile: Profile) {
  const id = Math.max(...state.accounts.map((account) => account.id)) + 1
  const account: Account = { id, ...profile, role: 'player', signIns: [{ method, login }] }
  update({ accounts: [...state.accounts, account], currentId: id })
}

export function signOut() {
  update({ ...state, currentId: null })
}

export function updateAccount(id: number, changes: Partial<Account>) {
  update({ ...state, accounts: state.accounts.map((account) => (account.id === id ? { ...account, ...changes } : account)) })
}
