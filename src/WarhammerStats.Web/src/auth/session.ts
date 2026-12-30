import { mockAccounts } from '../api/mock'
import type { Account, SignIn } from '../api/types'
import { createStore } from '../lib/createStore'
import type { Identity } from './methods'
import { displayName } from './names'

type State = { accounts: Account[]; currentId: number | null }

export type Profile = Pick<Account, 'firstName' | 'lastName' | 'showsNick'>

// Until the site talks to the API, accounts live in the browser tab and survive a reload.
const STORAGE_KEY = 'prototype-session-3'

function restore(): State {
  try {
    const saved = sessionStorage.getItem(STORAGE_KEY)
    if (saved) return JSON.parse(saved)
  } catch {
    sessionStorage.removeItem(STORAGE_KEY)
  }
  return { accounts: mockAccounts, currentId: null }
}

const store = createStore(restore())

function update(next: State) {
  store.set(next)
  sessionStorage.setItem(STORAGE_KEY, JSON.stringify(next))
}

export function useAccounts(): Account[] {
  return store.use().accounts
}

export function useAccount(): Account | null {
  const { accounts, currentId } = store.use()
  return accounts.find((account) => account.id === currentId) ?? null
}

export function findAccountByName(name: string): Account | undefined {
  const wanted = name.trim().toLocaleLowerCase('ru-RU')
  return store.get().accounts.find((account) => displayName(account).toLocaleLowerCase('ru-RU') === wanted)
}

// Returns false for a person without an account: they have to register first.
export function signIn({ method, externalId, nick }: Identity): boolean {
  const isSame = (item: SignIn) => item.method === method && item.externalId === externalId
  const account = store.get().accounts.find(({ signIns }) => signIns.some(isSame))
  if (!account) return false

  const signIns = account.signIns.map((item) => (isSame(item) ? { ...item, nick } : item))
  update({ accounts: withChanges(account.id, { signIns }), currentId: account.id })
  return true
}

export function register({ method, externalId, nick }: Identity, profile: Profile) {
  const id = Math.max(...store.get().accounts.map((account) => account.id)) + 1
  const account: Account = { id, ...profile, role: 'user', signIns: [{ method, externalId, nick }] }
  update({ accounts: [...store.get().accounts, account], currentId: id })
}

export function signOut() {
  update({ ...store.get(), currentId: null })
}

function withChanges(id: number, changes: Partial<Account>): Account[] {
  return store.get().accounts.map((account) => (account.id === id ? { ...account, ...changes } : account))
}

export function updateAccount(id: number, changes: Partial<Account>) {
  update({ ...store.get(), accounts: withChanges(id, changes) })
}
