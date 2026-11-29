import type { DeathCause, VillagePhase, VillageRole } from './types'

export const roleInfo: Record<VillageRole, { name: string; as: string; goal: string; hint: string; night: string | null }> = {
  Villager: {
    name: 'Villager',
    as: 'a Villager',
    goal: 'Find the Hooded and hang them.',
    hint: 'You have no power at night — only your eyes, your voice and your vote. Watch who lies.',
    night: null,
  },
  Hooded: {
    name: 'Hooded',
    as: 'one of the Hooded',
    goal: 'Outnumber the honest village.',
    hint: 'Each night you and your brothers choose someone to kill. By day, lie well.',
    night: 'Choose who dies tonight.',
  },
  Healer: {
    name: 'Healer',
    as: 'the Healer',
    goal: 'Keep the village alive. Find the Hooded.',
    hint: 'Each night protect one person — never the same person two nights in a row.',
    night: 'Choose whom to protect tonight.',
  },
  Inquisitor: {
    name: 'Inquisitor',
    as: 'the Inquisitor',
    goal: 'Unmask the Hooded.',
    hint: 'Each night question one person and learn whether they wear the hood. Speak too soon and you die.',
    night: 'Choose whom to question tonight.',
  },
  Hunter: {
    name: 'Hunter',
    as: 'the Hunter',
    goal: 'Find the Hooded and hang them.',
    hint: 'If you die — by knife or by rope — you take one person with you.',
    night: null,
  },
}

export const phaseName: Record<VillagePhase, string> = {
  Night: 'Night',
  Dawn: 'Dawn',
  HunterShot: 'The Hunter’s shot',
  Discussion: 'The square',
  Vote: 'The vote',
  Verdict: 'Dusk',
  Finished: 'The end',
}

export const deathName: Record<DeathCause, string> = {
  Killed: 'killed',
  Hanged: 'hanged',
  Shot: 'shot',
}
