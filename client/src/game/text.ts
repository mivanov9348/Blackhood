import type { DeathCause, PendingKind, VillagePhase, VillageRole } from './types'

export const allRoles: VillageRole[] = [
  'Villager', 'Confessor', 'Healer', 'Hunter', 'Gravedigger', 'Watchman', 'Beggar', 'Tracker', 'Innkeeper', 'Witness',
  'Herbalist', 'Knight', 'Blacksmith', 'Mayor', 'Judge', 'Bellringer', 'Apprentice', 'Twin', 'Matchmaker', 'Elder', 'Monk', 'Killer',
]

/** "the Healer", "a Villager"… */
export function roleAs(r: VillageRole) {
  return r === 'Villager' ? 'a Villager' : r === 'Twin' ? 'a Twin' : `the ${r}`
}

export const roleGoal = (r: VillageRole) => (r === 'Killer' ? 'Kill until nobody can stop you — or until the thaw.' : 'Find the Killer and hang them.')

export const phaseName: Record<VillagePhase, string> = {
  Night: 'Night',
  Dawn: 'Morning',
  HunterShot: 'The Hunter’s shot',
  Discussion: 'The square',
  Vote: 'Evening vote',
  Verdict: 'Dusk',
  Finished: 'The end',
}

export const deathName: Record<DeathCause, string> = {
  Killed: 'killed',
  Poisoned: 'poisoned',
  Hanged: 'hanged',
  Shot: 'shot',
  Grief: 'grief',
}

/** Night prompts and button verbs. */
export const nightText: Partial<Record<PendingKind, { prompt: string; verb: string }>> = {
  kill: { prompt: 'Choose who dies tonight.', verb: 'Kill' },
  heal: { prompt: 'Choose whom to protect tonight.', verb: 'Protect' },
  guard: { prompt: 'Choose whose door you guard with your body.', verb: 'Guard' },
  watch: { prompt: 'Choose whose house you watch from the snow.', verb: 'Watch' },
  track: { prompt: 'Choose whom you follow into the dark.', verb: 'Follow' },
  drunk: { prompt: 'Choose whom you get drunk tonight.', verb: 'Pour for' },
  shield: { prompt: 'Forge your one shield tonight?', verb: 'Shield' },
  potion: { prompt: 'Use your one potion of life?', verb: 'Save' },
  bind: { prompt: 'Choose two people to bind together.', verb: 'Bind' },
}
