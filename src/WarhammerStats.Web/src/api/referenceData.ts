import type { Faction, FactionGroup, GameSystem, Registration } from './types'

// A copy of ReferenceDataSeed*.cs. Replace it with GET /api/factions and GET /api/systems when the site is connected to the API.
export const factions: Faction[] = [
  { id: 'space_marines', systemId: 'WH40K', name: 'Space Marines', group: 'Imperium' },
  { id: 'blood_angels', systemId: 'WH40K', name: 'Blood Angels', group: 'Imperium' },
  { id: 'dark_angels', systemId: 'WH40K', name: 'Dark Angels', group: 'Imperium' },
  { id: 'space_wolves', systemId: 'WH40K', name: 'Space Wolves', group: 'Imperium' },
  { id: 'black_templars', systemId: 'WH40K', name: 'Black Templars', group: 'Imperium' },
  { id: 'deathwatch', systemId: 'WH40K', name: 'Deathwatch', group: 'Imperium' },
  { id: 'grey_knights', systemId: 'WH40K', name: 'Grey Knights', group: 'Imperium' },
  { id: 'adeptus_custodes', systemId: 'WH40K', name: 'Adeptus Custodes', group: 'Imperium' },
  { id: 'adepta_sororitas', systemId: 'WH40K', name: 'Adepta Sororitas', group: 'Imperium' },
  { id: 'adeptus_mechanicus', systemId: 'WH40K', name: 'Adeptus Mechanicus', group: 'Imperium' },
  { id: 'astra_militarum', systemId: 'WH40K', name: 'Astra Militarum', group: 'Imperium' },
  { id: 'imperial_knights', systemId: 'WH40K', name: 'Imperial Knights', group: 'Imperium' },
  { id: 'imperial_agents', systemId: 'WH40K', name: 'Imperial Agents', group: 'Imperium' },
  { id: 'chaos_space_marines', systemId: 'WH40K', name: 'Chaos Space Marines', group: 'Chaos' },
  { id: 'death_guard', systemId: 'WH40K', name: 'Death Guard', group: 'Chaos' },
  { id: 'thousand_sons', systemId: 'WH40K', name: 'Thousand Sons', group: 'Chaos' },
  { id: 'world_eaters', systemId: 'WH40K', name: 'World Eaters', group: 'Chaos' },
  { id: 'emperors_children', systemId: 'WH40K', name: "Emperor's Children", group: 'Chaos' },
  { id: 'chaos_daemons', systemId: 'WH40K', name: 'Chaos Daemons', group: 'Chaos' },
  { id: 'chaos_knights', systemId: 'WH40K', name: 'Chaos Knights', group: 'Chaos' },
  { id: 'aeldari', systemId: 'WH40K', name: 'Aeldari', group: 'Xenos' },
  { id: 'drukhari', systemId: 'WH40K', name: 'Drukhari', group: 'Xenos' },
  { id: 'necrons', systemId: 'WH40K', name: 'Necrons', group: 'Xenos' },
  { id: 'orks', systemId: 'WH40K', name: 'Orks', group: 'Xenos' },
  { id: 'tau_empire', systemId: 'WH40K', name: "T'au Empire", group: 'Xenos' },
  { id: 'tyranids', systemId: 'WH40K', name: 'Tyranids', group: 'Xenos' },
  { id: 'genestealer_cults', systemId: 'WH40K', name: 'Genestealer Cults', group: 'Xenos' },
  { id: 'leagues_of_votann', systemId: 'WH40K', name: 'Leagues of Votann', group: 'Xenos' },
  { id: 'kt_angels_of_death', systemId: 'KillTeam', name: 'Angels of Death', group: 'Imperium' },
  { id: 'kt_battleclade', systemId: 'KillTeam', name: 'Battleclade', group: 'Imperium' },
  { id: 'kt_celestian_insidiants', systemId: 'KillTeam', name: 'Celestian Insidiants', group: 'Imperium' },
  { id: 'kt_death_korps', systemId: 'KillTeam', name: 'Death Korps', group: 'Imperium' },
  { id: 'kt_deathwatch', systemId: 'KillTeam', name: 'Deathwatch', group: 'Imperium' },
  { id: 'kt_elucidian_starstriders', systemId: 'KillTeam', name: 'Elucidian Starstriders', group: 'Imperium' },
  { id: 'kt_exaction_squad', systemId: 'KillTeam', name: 'Exaction Squad', group: 'Imperium' },
  { id: 'kt_hunter_clade', systemId: 'KillTeam', name: 'Hunter Clade', group: 'Imperium' },
  { id: 'kt_imperial_navy_breachers', systemId: 'KillTeam', name: 'Imperial Navy Breachers', group: 'Imperium' },
  { id: 'kt_inquisitorial_agents', systemId: 'KillTeam', name: 'Inquisitorial Agents', group: 'Imperium' },
  { id: 'kt_kasrkin', systemId: 'KillTeam', name: 'Kasrkin', group: 'Imperium' },
  { id: 'kt_legion_of_the_damned', systemId: 'KillTeam', name: 'Legion of the Damned', group: 'Imperium' },
  { id: 'kt_novitiates', systemId: 'KillTeam', name: 'Novitiates', group: 'Imperium' },
  { id: 'kt_phobos_strike_team', systemId: 'KillTeam', name: 'Phobos Strike Team', group: 'Imperium' },
  { id: 'kt_ratlings', systemId: 'KillTeam', name: 'Ratlings', group: 'Imperium' },
  { id: 'kt_sanctifiers', systemId: 'KillTeam', name: 'Sanctifiers', group: 'Imperium' },
  { id: 'kt_scout_squad', systemId: 'KillTeam', name: 'Scout Squad', group: 'Imperium' },
  { id: 'kt_spectre_squad', systemId: 'KillTeam', name: 'Spectre Squad', group: 'Imperium' },
  { id: 'kt_tempestus_aquilons', systemId: 'KillTeam', name: 'Tempestus Aquilons', group: 'Imperium' },
  { id: 'kt_wolf_scouts', systemId: 'KillTeam', name: 'Wolf Scouts', group: 'Imperium' },
  { id: 'kt_blooded', systemId: 'KillTeam', name: 'Blooded', group: 'Chaos' },
  { id: 'kt_chaos_cult', systemId: 'KillTeam', name: 'Chaos Cult', group: 'Chaos' },
  { id: 'kt_fellgor_ravagers', systemId: 'KillTeam', name: 'Fellgor Ravagers', group: 'Chaos' },
  { id: 'kt_gellerpox_infected', systemId: 'KillTeam', name: 'Gellerpox Infected', group: 'Chaos' },
  { id: 'kt_goremongers', systemId: 'KillTeam', name: 'Goremongers', group: 'Chaos' },
  { id: 'kt_legionaries', systemId: 'KillTeam', name: 'Legionaries', group: 'Chaos' },
  { id: 'kt_murderwing', systemId: 'KillTeam', name: 'Murderwing', group: 'Chaos' },
  { id: 'kt_nemesis_claw', systemId: 'KillTeam', name: 'Nemesis Claw', group: 'Chaos' },
  { id: 'kt_plague_marines', systemId: 'KillTeam', name: 'Plague Marines', group: 'Chaos' },
  { id: 'kt_warpcoven', systemId: 'KillTeam', name: 'Warpcoven', group: 'Chaos' },
  { id: 'kt_blades_of_khaine', systemId: 'KillTeam', name: 'Blades of Khaine', group: 'Xenos' },
  { id: 'kt_corsair_voidscarred', systemId: 'KillTeam', name: 'Corsair Voidscarred', group: 'Xenos' },
  { id: 'kt_exodite_dragon_masters', systemId: 'KillTeam', name: 'Exodite Dragon Masters', group: 'Xenos' },
  { id: 'kt_hand_of_the_archon', systemId: 'KillTeam', name: 'Hand of the Archon', group: 'Xenos' },
  { id: 'kt_mandrakes', systemId: 'KillTeam', name: 'Mandrakes', group: 'Xenos' },
  { id: 'kt_void_dancer_troupe', systemId: 'KillTeam', name: 'Void-Dancer Troupe', group: 'Xenos' },
  { id: 'kt_brood_brothers', systemId: 'KillTeam', name: 'Brood Brothers', group: 'Xenos' },
  { id: 'kt_wyrmblade', systemId: 'KillTeam', name: 'Wyrmblade', group: 'Xenos' },
  { id: 'kt_hearthkyn_salvagers', systemId: 'KillTeam', name: 'Hearthkyn Salvagers', group: 'Xenos' },
  { id: 'kt_hernkyn_yaegirs', systemId: 'KillTeam', name: 'Hernkyn Yaegirs', group: 'Xenos' },
  { id: 'kt_canoptek_circle', systemId: 'KillTeam', name: 'Canoptek Circle', group: 'Xenos' },
  { id: 'kt_hierotek_circle', systemId: 'KillTeam', name: 'Hierotek Circle', group: 'Xenos' },
  { id: 'kt_kommandos', systemId: 'KillTeam', name: 'Kommandos', group: 'Xenos' },
  { id: 'kt_nobz_mob', systemId: 'KillTeam', name: 'Nobz Mob', group: 'Xenos' },
  { id: 'kt_wrecka_krew', systemId: 'KillTeam', name: 'Wrecka Krew', group: 'Xenos' },
  { id: 'kt_farstalker_kinband', systemId: 'KillTeam', name: 'Farstalker Kinband', group: 'Xenos' },
  { id: 'kt_pathfinders', systemId: 'KillTeam', name: 'Pathfinders', group: 'Xenos' },
  { id: 'kt_vespid_stingwings', systemId: 'KillTeam', name: 'Vespid Stingwings', group: 'Xenos' },
  { id: 'kt_xv26_stealth_battlesuits', systemId: 'KillTeam', name: 'XV26 Stealth Battlesuits', group: 'Xenos' },
  { id: 'kt_raveners', systemId: 'KillTeam', name: 'Raveners', group: 'Xenos' },
  { id: 'sc_terran', systemId: 'StarCraft', name: 'Terran', group: 'StarCraft' },
  { id: 'sc_zerg', systemId: 'StarCraft', name: 'Zerg', group: 'StarCraft' },
  { id: 'sc_protoss', systemId: 'StarCraft', name: 'Protoss', group: 'StarCraft' },
]

export const systems: GameSystem[] = [
  { id: 'WH40K', name: 'Warhammer 40,000' },
  { id: 'KillTeam', name: 'Kill Team' },
  { id: 'AoS', name: 'Age of Sigmar' },
  { id: 'HorusHeresy', name: 'Horus Heresy' },
  { id: 'StarCraft', name: 'StarCraft' },
  { id: 'Other', name: 'Другая игра' },
]

export const groupNames: Record<FactionGroup, string> = {
  Imperium: 'Империум',
  Chaos: 'Хаос',
  Xenos: 'Ксеносы',
  StarCraft: 'StarCraft',
}

export const teamSystems = ['WH40K', 'KillTeam']

const factionsById = new Map(factions.map((faction) => [faction.id, faction]))
const systemsById = new Map(systems.map((system) => [system.id, system]))

export function findFaction(id: string | null): Faction | undefined {
  return id === null ? undefined : factionsById.get(id)
}

export function factionsOf(systemId: string): Faction[] {
  return factions.filter((faction) => faction.systemId === systemId)
}

export function describeGame({ systemId, points, opponentsNeeded, players }: Registration): string {
  const hosts = players.filter((player) => player.side === 1).length
  const isTeamGame = hosts > 1 || opponentsNeeded > 1
  const parts = [systemId ? systemName(systemId) : 'Игра не указана']
  if (isTeamGame) parts.push(`${hosts}\u00a0на\u00a0${opponentsNeeded}`)
  if (points !== null) parts.push(`${points.toLocaleString('ru-RU')}\u00a0очков${isTeamGame ? ' на сторону' : ''}`)
  return parts.join(', ')
}

export function systemName(id: string): string {
  return systemsById.get(id)?.name ?? id
}
