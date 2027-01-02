import { queryOptions, useSuspenseQuery } from '@tanstack/react-query'
import { getJson, sendJson } from '../api/client'
import type { GetApiSignInMethodsResponse } from '../api/generated'
import { queryClient } from '../api/queryClient'
import type { Account, Newcomer, Profile } from '../api/types'

export const accountQuery = queryOptions({
  queryKey: ['account'],
  queryFn: () => getJson<Account | null>('/api/account'),
  staleTime: 60_000,
})

// Somebody who has signed in for the first time and has not registered yet.
export const newcomerQuery = queryOptions({
  queryKey: ['newcomer'],
  queryFn: () => getJson<Newcomer | null>('/api/sign-in/newcomer'),
})

export const signInMethodsQuery = queryOptions({
  queryKey: ['signInMethods'],
  queryFn: () => getJson<GetApiSignInMethodsResponse>('/api/sign-in/methods'),
  staleTime: Infinity,
})

export function useAccount(): Account | null {
  return useSuspenseQuery(accountQuery).data
}

export async function register(profile: Profile) {
  queryClient.setQueryData(accountQuery.queryKey, await sendJson<Account>('POST', '/api/account', profile))
  queryClient.setQueryData(newcomerQuery.queryKey, null)
}

export async function updateProfile(profile: Profile) {
  queryClient.setQueryData(accountQuery.queryKey, await sendJson<Account>('PUT', '/api/account', profile))
}

export async function signOut() {
  await sendJson('POST', '/api/sign-out')
  queryClient.setQueryData(accountQuery.queryKey, null)
  queryClient.setQueryData(newcomerQuery.queryKey, null)
}
