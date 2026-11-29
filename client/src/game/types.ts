// Mirrors Blackhood.Engine.Village.VillageView (enums arrive as strings).

export type VillageRole = 'Villager' | 'Hooded' | 'Healer' | 'Inquisitor' | 'Hunter'
export type Team = 'Village' | 'Hooded'
export type VillagePhase = 'Night' | 'Dawn' | 'HunterShot' | 'Discussion' | 'Vote' | 'Verdict' | 'Finished'
export type DeathCause = 'Killed' | 'Hanged' | 'Shot'
export type StatementKind = 'Accuse' | 'Agree' | 'Defend' | 'ClaimRole' | 'Investigation' | 'Silent'
export type PendingKind = 'kill' | 'heal' | 'investigate' | 'speak' | 'vote' | 'shoot' | 'continue'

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
  /** Known only for yourself, the dead, your fellow Hooded, and everyone once the game is over. */
  role: VillageRole | null
  claimedRole: VillageRole | null
  /** Your own Inquisitor results. */
  checkedHooded: boolean | null
  hasVoted: boolean
  intro: VillagerIntro | null
}

export interface Statement {
  day: number
  round: number
  speaker: number
  kind: StatementKind
  target: number | null
  role: VillageRole | null
  hooded: boolean | null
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
}

export interface VillageView {
  id: string
  villageName: string
  day: number
  phase: VillagePhase
  introDone: boolean
  me: { seat: number; name: string; role: VillageRole; alive: boolean; lastHealed: number | null }
  players: VillagerView[]
  pending: PendingAction | null
  today: Statement[]
  events: VillageEvent[]
  notes: VillageNote[]
  dawn: { day: number; victim: number | null; saved: boolean } | null
  verdict: { day: number; votes: Record<string, number>; hanged: number | null } | null
  winner: Team | null
  hoodedLeft: number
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
  type: 'night' | 'continue' | 'speak' | 'vote' | 'shoot' | 'watch'
  target?: number | null
  statement?: StatementKind
  role?: VillageRole
  hooded?: boolean
}
