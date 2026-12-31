import { queryOptions, useSuspenseQuery } from '@tanstack/react-query'
import { getJson } from './client'
import type { GetApiFactionsResponse, GetApiSystemsResponse } from './generated'
import type { Faction, FactionGroup, GameSystem, Registration } from './types'

export const groupNames: Record<FactionGroup, string> = {
  Imperium: 'Империум',
  Chaos: 'Хаос',
  Xenos: 'Ксеносы',
  StarCraft: 'StarCraft',
}

export const teamSystems = ['WH40K', 'KillTeam']

export type ReferenceData = ReturnType<typeof createReferenceData>

function createReferenceData(factions: Faction[], systems: GameSystem[]) {
  const factionsById = new Map(factions.map((faction) => [faction.id, faction]))
  const systemsById = new Map(systems.map((system) => [system.id, system]))

  function findFaction(id: string | null): Faction | undefined {
    return id === null ? undefined : factionsById.get(id)
  }

  function factionsOf(systemId: string): Faction[] {
    return factions.filter((faction) => faction.systemId === systemId)
  }

  function systemName(id: string): string {
    return systemsById.get(id)?.name ?? id
  }

  function describeGame({ systemId, points, opponentsNeeded, players }: Registration): string {
    const hosts = players.filter((player) => player.side === 1).length
    const isTeamGame = hosts > 1 || opponentsNeeded > 1
    const parts = [systemId ? systemName(systemId) : 'Игра не указана']
    if (isTeamGame) parts.push(`${hosts}\u00a0на\u00a0${opponentsNeeded}`)
    if (points !== null) parts.push(`${points.toLocaleString('ru-RU')}\u00a0очков${isTeamGame ? ' на сторону' : ''}`)
    return parts.join(', ')
  }

  return { factions, systems, findFaction, factionsOf, systemName, describeGame }
}

export const referenceDataQuery = queryOptions({
  queryKey: ['referenceData'],
  queryFn: async () => {
    const [factions, systems] = await Promise.all([
      getJson<GetApiFactionsResponse>('/api/factions'),
      getJson<GetApiSystemsResponse>('/api/systems'),
    ])
    return createReferenceData(factions, systems)
  },
  // The lists change only with a new version of the server, so one request per visit is enough.
  staleTime: Infinity,
  gcTime: Infinity,
})

export function useReferenceData(): ReferenceData {
  return useSuspenseQuery(referenceDataQuery).data
}
