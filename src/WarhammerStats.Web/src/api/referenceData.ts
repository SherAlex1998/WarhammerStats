import type { Faction, FactionGroup, GameSystem } from './types'

// A copy of ReferenceDataSeed.cs. Replace it with GET /api/factions when the site is connected to the API.
export const factions: Faction[] = [
  { id: 'space_marines', name: 'Space Marines', group: 'Imperium' },
  { id: 'blood_angels', name: 'Blood Angels', group: 'Imperium' },
  { id: 'dark_angels', name: 'Dark Angels', group: 'Imperium' },
  { id: 'space_wolves', name: 'Space Wolves', group: 'Imperium' },
  { id: 'black_templars', name: 'Black Templars', group: 'Imperium' },
  { id: 'deathwatch', name: 'Deathwatch', group: 'Imperium' },
  { id: 'grey_knights', name: 'Grey Knights', group: 'Imperium' },
  { id: 'adeptus_custodes', name: 'Adeptus Custodes', group: 'Imperium' },
  { id: 'adepta_sororitas', name: 'Adepta Sororitas', group: 'Imperium' },
  { id: 'adeptus_mechanicus', name: 'Adeptus Mechanicus', group: 'Imperium' },
  { id: 'astra_militarum', name: 'Astra Militarum', group: 'Imperium' },
  { id: 'imperial_knights', name: 'Imperial Knights', group: 'Imperium' },
  { id: 'imperial_agents', name: 'Imperial Agents', group: 'Imperium' },
  { id: 'chaos_space_marines', name: 'Chaos Space Marines', group: 'Chaos' },
  { id: 'death_guard', name: 'Death Guard', group: 'Chaos' },
  { id: 'thousand_sons', name: 'Thousand Sons', group: 'Chaos' },
  { id: 'world_eaters', name: 'World Eaters', group: 'Chaos' },
  { id: 'emperors_children', name: "Emperor's Children", group: 'Chaos' },
  { id: 'chaos_daemons', name: 'Chaos Daemons', group: 'Chaos' },
  { id: 'chaos_knights', name: 'Chaos Knights', group: 'Chaos' },
  { id: 'aeldari', name: 'Aeldari', group: 'Xenos' },
  { id: 'drukhari', name: 'Drukhari', group: 'Xenos' },
  { id: 'necrons', name: 'Necrons', group: 'Xenos' },
  { id: 'orks', name: 'Orks', group: 'Xenos' },
  { id: 'tau_empire', name: "T'au Empire", group: 'Xenos' },
  { id: 'tyranids', name: 'Tyranids', group: 'Xenos' },
  { id: 'genestealer_cults', name: 'Genestealer Cults', group: 'Xenos' },
  { id: 'leagues_of_votann', name: 'Leagues of Votann', group: 'Xenos' },
]

export const systems: GameSystem[] = [
  { id: 'WH40K', name: 'Warhammer 40,000' },
  { id: 'KillTeam', name: 'Kill Team' },
  { id: 'AoS', name: 'Age of Sigmar' },
  { id: 'HorusHeresy', name: 'Horus Heresy' },
  { id: 'Other', name: 'Другая игра' },
]

export const groupNames: Record<FactionGroup, string> = {
  Imperium: 'Империум',
  Chaos: 'Хаос',
  Xenos: 'Ксеносы',
}

// The reference data has factions of Warhammer 40,000 only.
export const systemsWithFactions = ['WH40K', 'KillTeam', 'HorusHeresy']

const factionsById = new Map(factions.map((faction) => [faction.id, faction]))
const systemsById = new Map(systems.map((system) => [system.id, system]))

export function findFaction(id: string | null): Faction | undefined {
  return id === null ? undefined : factionsById.get(id)
}

export function describeSystem(systemId: string, points: number | null): string {
  return points === null ? systemName(systemId) : `${systemName(systemId)}, ${points.toLocaleString('ru-RU')}\u00a0очков`
}

export function systemName(id: string): string {
  return systemsById.get(id)?.name ?? id
}
