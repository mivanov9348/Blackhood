// Mirrors Blackhood.Engine.Village.VillageView (enums arrive as strings).

export type VillageRole =
  | 'Villager' | 'Killer' | 'Confessor' | 'Healer' | 'Hunter' | 'Gravedigger' | 'Watchman' | 'Beggar' | 'Tracker'
  | 'Innkeeper' | 'Witness' | 'Herbalist' | 'Knight' | 'Blacksmith' | 'Mayor' | 'Judge' | 'Bellringer' | 'Apprentice'
  | 'Twin' | 'Matchmaker' | 'Elder' | 'Monk'
export type Team = 'Village' | 'Killer'
export type VillagePhase = 'Night' | 'Dawn' | 'HunterShot' | 'Discussion' | 'Vote' | 'Verdict' | 'Finished'
export type DeathCause = 'Killed' | 'Poisoned' | 'Hanged' | 'Shot' | 'Grief'
export type StatementKind = 'Accuse' | 'Agree' | 'Defend' | 'ClaimRole' | 'Reveal' | 'Saw' | 'Silent'
export type TownEvent = 'None' | 'Blizzard' | 'FullMoon' | 'Fog' | 'Feast' | 'WitchHunt' | 'PlagueMark' | 'MarketDay'
export type PendingKind =
  | 'kill' | 'heal' | 'guard' | 'watch' | 'track' | 'drunk' | 'shield' | 'ring' | 'potion' | 'bind'
  | 'confess' | 'speak' | 'vote' | 'shoot' | 'continue'

export interface VillagerIntro {
  line: string
  direction: string | null
  gesture: string
}

export interface VillagerView {
  seat: number
  code: string
  name: string
  title: string
  portraitHue: number
  hasPortrait: boolean
  isMe: boolean
  alive: boolean
  deathCause: DeathCause | null
  /** Only your own role — and everyone's at the end. */
  role: VillageRole | null
  /** What you know for certain about them. */
  knownRole: VillageRole | null
  claimedRole: VillageRole | null
  hasVoted: boolean
  look: string
  boundTo: number | null
  intro: VillagerIntro | null
}

export interface Statement {
  day: number
  round: number
  speaker: number
  kind: StatementKind
  target: number | null
  target2: number | null
  role: VillageRole | null
  text: string
}

export interface VillageEvent {
  day: number
  kind: string
  text: string
  seat: number | null
  target: number | null
}

export interface VillageNote {
  day: number
  seat: number
  text: string
}

export interface PendingAction {
  kind: PendingKind
  targets: number[]
  picks: number
  optional: boolean
  info: string | null
  canPardon: boolean
}

export interface HostView {
  name: string
  title: string
  hue: number
  style: string
  greeting: string
  roleNote: string
}

export interface VillageView {
  id: string
  villageName: string
  day: number
  maxDays: number
  phase: VillagePhase
  introDone: boolean
  host: HostView
  me: { seat: number; name: string; role: VillageRole; alive: boolean; lastHealed: number | null; description: string; abilityUsed: boolean; manner: string | null }
  players: VillagerView[]
  pending: PendingAction | null
  today: Statement[]
  events: VillageEvent[]
  notes: VillageNote[]
  dawn: { day: number; dead: number[]; survived: number[]; clue: string | null; event: TownEvent } | null
  verdict: { day: number; votes: Record<string, number>; tally: Record<string, number>; hanged: number[]; pardon: string | null } | null
  todayEvent: TownEvent
  todayEventText: string | null
  clues: string[]
  mayorRevealed: boolean
  powersLost: boolean
  sickSeat: number | null
  winner: Team | null
  killerManner: string | null
  total: number
}

export interface VillageSummary {
  id: string
  villageName: string
  players: number
  day: number
  phase: VillagePhase
  role: VillageRole
  winner: Team | null
  won: boolean | null
  startedAt: string
}

export interface VillageAction {
  type: 'night' | 'confess' | 'continue' | 'speak' | 'vote' | 'pardon' | 'shoot' | 'watch'
  target?: number | null
  target2?: number | null
  statement?: StatementKind
  role?: VillageRole
}
