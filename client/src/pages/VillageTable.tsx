import { useCallback, useEffect, useMemo, useRef, useState, type CSSProperties } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api'
import { Portrait } from '../components/Portrait'
import { Snow } from '../components/Snow'
import { allRoles, deathName, nightText, phaseName, roleAs, roleGoal } from '../game/text'
import type { PendingAction, StatementKind, VillageAction, VillageEvent, VillagerView, VillageRole, VillageView } from '../game/types'
import Arrival from './Arrival'
import '../village.css'

/** How long each chronicle line lingers before the next one appears (ms). */
const pace: Record<string, number> = {
  say: 1000, reply: 800, tell: 1200, death: 1600, line: 1200, hang: 1300, shot: 1300, hunter: 1200, end: 1500, reveal: 200,
  clue: 1800, event: 1600, mayor: 1200, elder: 1600, bell: 1200, silent: 250,
}

export default function VillageTable() {
  const { matchId } = useParams()
  const navigate = useNavigate()
  const [view, setView] = useState<VillageView | null>(null)
  const [shown, setShown] = useState(0)
  const [error, setError] = useState<string | null>(null)
  const [busy, setBusy] = useState(false)

  useEffect(() => {
    api<VillageView>(`/api/village/matches/${matchId}`)
      .then((v) => {
        setView(v)
        setShown(v.events.length)
      })
      .catch((e) => setError(e.message))
  }, [matchId])

  // Reveal new chronicle lines one at a time.
  const total = view?.events.length ?? 0
  useEffect(() => {
    if (!view || shown >= total) return
    const e = view.events[shown]
    const id = window.setTimeout(() => setShown((n) => n + 1), pace[e.kind] ?? 650)
    return () => window.clearTimeout(id)
  }, [view, shown, total])

  const act = useCallback(
    async (action: VillageAction) => {
      if (!view) return
      setBusy(true)
      setError(null)
      try {
        const v = await api<VillageView>(`/api/village/matches/${view.id}/act`, { method: 'POST', body: action })
        setShown((n) => Math.min(n, v.events.length))
        setView(v)
      } catch (e) {
        setError(e instanceof Error ? e.message : 'Something went wrong.')
      } finally {
        setBusy(false)
      }
    },
    [view],
  )

  if (!view)
    return (
      <div className="screen screen--center">
        <Snow />
        {error ? <p className="form-error">{error}</p> : <p className="loading">The village wakes…</p>}
        <Link className="link" to="/">Back</Link>
      </div>
    )

  if (!view.introDone)
    return (
      <Arrival
        match={view}
        onDone={(v) => {
          setView(v)
          setShown(firstNight(v.events))
        }}
      />
    )

  return <Village view={view} shown={shown} caughtUp={shown >= total} busy={busy} error={error} act={act} skip={() => setShown(total)} onMenu={() => navigate('/')} />
}

/** After the arrival, replay the first night (everything after the intro lines). */
function firstNight(events: VillageEvent[]) {
  const i = events.findIndex((e) => e.kind === 'intro')
  return i < 0 ? 0 : i + 1
}

/* ================================================================================== */

interface VillageProps {
  view: VillageView
  shown: number
  caughtUp: boolean
  busy: boolean
  error: string | null
  act: (a: VillageAction) => void
  skip: () => void
  onMenu: () => void
}

function Village({ view, shown, caughtUp, busy, error, act, skip, onMenu }: VillageProps) {
  const visible = useMemo(() => view.events.slice(0, shown), [view.events, shown])
  const deathsShown = useMemo(() => new Set(visible.filter((e) => e.kind === 'death' && e.seat != null).map((e) => e.seat!)), [visible])
  const last = visible[visible.length - 1]
  const speaking = last && ['say', 'reply', 'tell', 'line'].includes(last.kind) ? last.seat : null
  const dying = last && (last.kind === 'death' || last.kind === 'line') ? last.seat : null
  const pending = caughtUp ? view.pending : null
  const finished = view.phase === 'Finished' && caughtUp
  const night = caughtUp ? view.phase === 'Night' : last?.kind === 'night'

  const [selected, setSelected] = useState<number[]>([])
  const [speech, setSpeech] = useState<StatementKind | null>(null)
  const [looks, setLooks] = useState(false)
  useEffect(() => {
    setSelected([])
    setSpeech(null)
  }, [view.phase, view.day, pending?.kind])

  // Who may be clicked right now, and how many.
  const pick = targetsFor(view, pending, speech)
  const toggle = (seat: number) => {
    if (!pick.targets.includes(seat)) return
    setSelected((s) => (s.includes(seat) ? s.filter((x) => x !== seat) : pick.picks === 1 ? [seat] : [...s, seat].slice(-pick.picks)))
  }

  const votes = caughtUp && view.verdict && view.phase === 'Verdict' ? view.verdict.tally : null

  return (
    <div className={`village village--${night ? 'night' : 'day'} ${finished ? 'village--over' : ''} ${view.players.length > 12 ? 'village--crowd' : ''}`}>
      <Snow count={night ? 70 : 35} />
      <div className="vignette" />

      <header className="village__bar">
        <button className="link" onClick={onMenu}>‹ Menu</button>
        <span className="village__name">{view.villageName}</span>
        <span>
          Day {view.day} · <strong>{phaseName[view.phase]}</strong>
          {!finished && <small className="village__thaw"> · thaw after day {view.maxDays}</small>}
        </span>
        <span className="village__host" title={view.host.style}>
          Host: {view.host.name}, {view.host.title}
        </span>
        <button className="link" onClick={() => setLooks((l) => !l)}>{looks ? 'Hide looks' : 'Show looks'}</button>
      </header>

      <aside className="village__side">
        <RoleCard view={view} />
        {view.todayEventText && (
          <div className="village__event">
            <span>Today</span>
            {view.todayEventText}
          </div>
        )}
        {view.clues.length > 0 && (
          <>
            <h3 className="panel__title">Clues</h3>
            <ul className="notes notes--clues">
              {view.clues.map((c, i) => <li key={i}>{c}</li>)}
            </ul>
          </>
        )}
        <h3 className="panel__title">Your notes</h3>
        <ul className="notes">
          {[...view.notes].reverse().map((n, i) => (
            <li key={i}>
              <span>Day {n.day}</span>
              {n.text}
            </li>
          ))}
        </ul>
      </aside>

      <main className="square">
        <div className="square__ground" />
        <div className="square__centre">
          {view.phase === 'Vote' || view.phase === 'Verdict' ? <span className="gallows">⛌</span> : <span className="well">◯</span>}
          <span className="square__phase">{night ? 'Night' : phaseName[view.phase]}</span>
        </div>
        {view.players.map((p, i) => (
          <Seat
            key={p.seat}
            p={p}
            index={i}
            count={view.players.length}
            dead={!p.alive && deathsShown.has(p.seat)}
            speaking={speaking === p.seat}
            dying={dying === p.seat}
            target={pick.targets.includes(p.seat)}
            selected={selected.includes(p.seat)}
            votes={votes?.[p.seat] ?? 0}
            sick={view.sickSeat === p.seat}
            showLook={looks}
            onPick={() => toggle(p.seat)}
          />
        ))}
      </main>

      <section className="chronicle">
        <h3 className="panel__title">Chronicle</h3>
        <Chronicle events={visible} />
        {!caughtUp && <button className="link chronicle__skip" onClick={skip}>show all ›</button>}
      </section>

      <footer className="actions">
        {error && <p className="form-error">{error}</p>}
        {finished ? (
          <Ending view={view} onMenu={onMenu} />
        ) : !caughtUp ? (
          <p className="actions__wait">…</p>
        ) : pending ? (
          <Pending view={view} pending={pending} selected={selected} speech={speech} setSpeech={setSpeech} setSelected={setSelected} busy={busy} act={act} />
        ) : !view.me.alive ? (
          <div className="actions__row">
            <p className="actions__hint">You are dead. The village goes on without you.</p>
            <button className="btn" onClick={() => act({ type: 'watch' })} disabled={busy}>Skip to the end</button>
          </div>
        ) : (
          <p className="actions__wait">The others are deciding…</p>
        )}
      </footer>
    </div>
  )
}

/** Clickable seats for the current action. */
function targetsFor(view: VillageView, pending: PendingAction | null, speech: StatementKind | null): { targets: number[]; picks: number } {
  if (!pending) return { targets: [], picks: 0 }
  switch (pending.kind) {
    case 'continue':
    case 'ring':
      return { targets: [], picks: 0 }
    case 'speak':
      if (!speech || speech === 'ClaimRole' || speech === 'Silent') return { targets: [], picks: 0 }
      if (speech === 'Agree') return { targets: accusedToday(view), picks: 1 }
      if (speech === 'Saw') return { targets: view.players.filter((p) => p.alive && !p.isMe || !p.alive && view.dawn?.dead.includes(p.seat)).map((p) => p.seat), picks: 2 }
      return { targets: pending.targets, picks: 1 }
    default:
      return { targets: pending.targets, picks: pending.picks }
  }
}

function accusedToday(view: VillageView) {
  const set = new Set<number>()
  for (const s of view.today)
    if (s.target != null && (s.kind === 'Accuse' || s.kind === 'Agree' || s.kind === 'Saw' || (s.kind === 'Reveal' && s.role === 'Killer'))) set.add(s.target)
  set.delete(view.me.seat)
  return [...set].filter((t) => view.players[t].alive)
}

/* ---------------------------------------------------------------------------------- */

function Seat(props: {
  p: VillagerView
  index: number
  count: number
  dead: boolean
  speaking: boolean
  dying: boolean
  target: boolean
  selected: boolean
  votes: number
  sick: boolean
  showLook: boolean
  onPick: () => void
}) {
  const { p, index, count, dead, speaking, dying, target, selected, votes, sick, showLook, onPick } = props
  // The human sits at the bottom of the ring; the rest go round.
  const angle = Math.PI / 2 + (index / count) * Math.PI * 2
  const style = { left: `${50 + 43 * Math.cos(angle)}%`, top: `${50 + 41 * Math.sin(angle)}%` } as CSSProperties
  const cls = ['seat-v', p.isMe && 'seat-v--me', dead && 'seat-v--dead', speaking && 'seat-v--speaking', dying && 'seat-v--dying', target && 'seat-v--target', selected && 'seat-v--selected']
    .filter(Boolean)
    .join(' ')
  const role = p.alive || dead ? p.role : null

  return (
    <button className={cls} style={style} onClick={onPick} disabled={!target} aria-label={p.name} title={`${p.name} — ${p.look}`}>
      <Portrait hue={p.portraitHue} code={p.code} hasImage={p.hasPortrait} />
      <span className="seat-v__name">{p.isMe ? 'You' : p.name}</span>
      {!p.isMe && <span className="seat-v__title">{p.title}</span>}
      {showLook && <span className="seat-v__look">{p.look}</span>}
      <span className="seat-v__chips">
        {role && <span className={`chip chip--${role.toLowerCase()}`}>{role}</span>}
        {!role && p.knownRole && <span className={`chip chip--known chip--${p.knownRole.toLowerCase()}`}>{p.knownRole}</span>}
        {!dead && !p.isMe && p.claimedRole && <span className="chip chip--claim">claims {p.claimedRole}</span>}
        {p.boundTo != null && <span className="chip chip--bound" title="Bound by the Matchmaker">♥</span>}
        {sick && !dead && <span className="chip chip--muted">plague mark</span>}
        {dead && p.deathCause && <span className="chip chip--muted">{deathName[p.deathCause]}</span>}
        {votes > 0 && <span className="chip chip--votes">{votes} vote{votes === 1 ? '' : 's'}</span>}
      </span>
    </button>
  )
}

function RoleCard({ view }: { view: VillageView }) {
  const role = view.me.role
  return (
    <div className={`vrole vrole--${role.toLowerCase()}`}>
      <small>You are</small>
      <strong>{role}</strong>
      <em>{roleGoal(role)}</em>
      <p>{view.me.description}</p>
      {view.me.manner && <p className="vrole__manner">{view.me.manner}</p>}
      {view.powersLost && role !== 'Killer' && <span className="chip chip--muted">your gift is gone</span>}
      {!view.me.alive && <span className="chip chip--muted">dead</span>}
    </div>
  )
}

function Chronicle({ events }: { events: VillageEvent[] }) {
  const ref = useRef<HTMLOListElement>(null)
  useEffect(() => {
    const el = ref.current
    if (el) el.scrollTop = el.scrollHeight
  }, [events.length])

  return (
    <ol className="chron" ref={ref}>
      {events.map((e, i) => (
        <li key={i} className={`chron__line chron__line--${e.kind}`}>
          {(i === 0 || events[i - 1].day !== e.day) && <span className="chron__day">Day {e.day}</span>}
          {e.kind === 'tell' ? <em>{e.text}</em> : e.text}
        </li>
      ))}
    </ol>
  )
}

/* ---------------------------------------------------------------------------------- */

interface PendingProps {
  view: VillageView
  pending: PendingAction
  selected: number[]
  speech: StatementKind | null
  setSpeech: (s: StatementKind | null) => void
  setSelected: (s: number[]) => void
  busy: boolean
  act: (a: VillageAction) => void
}

function Pending({ view, pending, selected, speech, setSpeech, setSelected, busy, act }: PendingProps) {
  const name = (seat: number | undefined) => (seat == null ? '…' : view.players[seat].isMe ? 'yourself' : view.players[seat].name)
  const ready = selected.length === pending.picks

  switch (pending.kind) {
    case 'ring':
      return (
        <div className="actions__row">
          <p className="actions__hint">Ring the bell tonight? Nothing will happen in the village — once a game.</p>
          <button className="btn btn--primary" disabled={busy} onClick={() => act({ type: 'night', target: view.me.seat })}>Ring the bell</button>
          <button className="btn" disabled={busy} onClick={() => act({ type: 'night', target: null })}>Let it be</button>
        </div>
      )
    case 'confess':
      return (
        <div className="actions__row">
          <p className="actions__hint">Whose confession will you hear today? <span>Click a villager.</span></p>
          <button className="btn btn--primary" disabled={!ready || busy} onClick={() => act({ type: 'confess', target: selected[0] })}>Hear {name(selected[0])}</button>
        </div>
      )
    case 'continue':
      return (
        <div className="actions__row">
          <p className="actions__hint">{view.phase === 'Dawn' ? summaryDawn(view) : summaryVerdict(view)}</p>
          <button className="btn btn--primary" disabled={busy} onClick={() => act({ type: 'continue' })}>
            {view.phase === 'Dawn' ? 'Go to the square' : 'Go to bed'}
          </button>
        </div>
      )
    case 'shoot':
      return (
        <div className="actions__row">
          <p className="actions__hint">You are dying. Your crossbow is still loaded. <span>Click a villager.</span></p>
          <button className="btn btn--primary" disabled={!ready || busy} onClick={() => act({ type: 'shoot', target: selected[0] })}>Shoot {name(selected[0])}</button>
        </div>
      )
    case 'vote':
      return (
        <div className="actions__row actions__row--wrap">
          <p className="actions__hint">Before bed: who is the Killer? <span>Click a villager.</span></p>
          <button className="btn btn--primary" disabled={!ready || busy} onClick={() => act({ type: 'vote', target: selected[0] })}>Vote for {name(selected[0])}</button>
          {pending.optional && <button className="btn" disabled={busy} onClick={() => act({ type: 'vote', target: -1 })}>Abstain</button>}
          {pending.canPardon && <button className="btn" disabled={busy} onClick={() => act({ type: 'pardon' })}>Cancel today’s hanging (Judge, once)</button>}
        </div>
      )
    case 'speak':
      return <Speak view={view} pending={pending} selected={selected} speech={speech} setSpeech={setSpeech} setSelected={setSelected} busy={busy} act={act} />
    default: {
      const text = nightText[pending.kind]
      const names = selected.map((s) => name(s)).join(' and ')
      return (
        <div className="actions__row actions__row--wrap">
          <p className="actions__hint">
            {pending.info && <strong>{pending.info} </strong>}
            {text?.prompt}
            {pending.picks === 2 ? <span> Click two villagers.</span> : <span> Click a villager.</span>}
          </p>
          <button className={pending.kind === 'kill' ? 'btn btn--primary' : 'btn'} disabled={!ready || busy} onClick={() => act({ type: 'night', target: selected[0], target2: selected[1] })}>
            {text?.verb} {names || '…'}
          </button>
          {pending.optional && <button className="btn" disabled={busy} onClick={() => act({ type: 'night', target: null })}>Not tonight</button>}
        </div>
      )
    }
  }
}

function Speak({ view, selected, speech, setSpeech, setSelected, busy, act }: PendingProps) {
  const [reveal, setReveal] = useState<number | null>(null)
  const name = (seat: number | undefined) => (seat == null ? '…' : view.players[seat].isMe ? 'you' : view.players[seat].name)
  const say = (a: Omit<VillageAction, 'type'>) => act({ type: 'speak', ...a })
  const choose = (kind: StatementKind) => {
    setSelected([])
    setReveal(null)
    setSpeech(kind)
  }
  const back = <button className="link" onClick={() => setSpeech(null)}>‹ back</button>

  if (view.me.role === 'Monk' && !view.powersLost)
    return (
      <div className="actions__row">
        <p className="actions__hint">You have taken a vow of silence.</p>
        <button className="btn" disabled={busy} onClick={() => say({ statement: 'Silent' })}>Keep silent</button>
      </div>
    )

  if (!speech)
    return (
      <div className="actions__row actions__row--wrap">
        <p className="actions__hint">Your turn to speak.</p>
        <button className="btn" onClick={() => choose('Accuse')}>Accuse…</button>
        <button className="btn" onClick={() => choose('Agree')} disabled={accusedToday(view).length === 0}>Agree with…</button>
        <button className="btn" onClick={() => choose('Defend')}>Defend…</button>
        <button className="btn" onClick={() => choose('ClaimRole')}>“I am…”</button>
        <button className="btn" onClick={() => choose('Reveal')}>“I am the Confessor: X is…”</button>
        <button className="btn" onClick={() => choose('Saw')}>“I saw X at Y’s door”</button>
        <button className="btn" disabled={busy} onClick={() => say({ statement: 'Silent' })}>Keep quiet</button>
      </div>
    )

  if (speech === 'ClaimRole')
    return (
      <div className="actions__row actions__row--wrap actions__row--roles">
        {back}
        <p className="actions__hint">“I am…”</p>
        {allRoles.filter((r) => r !== 'Killer').map((r) => (
          <button key={r} className="btn btn--small" disabled={busy} onClick={() => say({ statement: 'ClaimRole', role: r })}>{r}</button>
        ))}
      </div>
    )

  if (speech === 'Reveal')
    return (
      <div className="actions__row actions__row--wrap actions__row--roles">
        {back}
        <p className="actions__hint">“I am the Confessor. {name(selected[0])} confessed to me: they are…” {selected.length === 0 && <span>Click a villager first.</span>}</p>
        {selected.length > 0 && allRoles.map((r: VillageRole) => (
          <button key={r} className={r === 'Killer' ? 'btn btn--small btn--primary' : 'btn btn--small'} disabled={busy || reveal !== null}
            onClick={() => { setReveal(selected[0]); say({ statement: 'Reveal', target: selected[0], role: r }) }}>
            {r === 'Killer' ? 'the Killer!' : roleAs(r)}
          </button>
        ))}
      </div>
    )

  if (speech === 'Saw')
    return (
      <div className="actions__row">
        {back}
        <p className="actions__hint">“Last night I saw {name(selected[0])} at {name(selected[1])}’s door.” <span>Click who, then whose door.</span></p>
        <button className="btn btn--primary" disabled={selected.length < 2 || busy} onClick={() => say({ statement: 'Saw', target: selected[0], target2: selected[1] })}>Say it</button>
      </div>
    )

  const verb = speech === 'Accuse' ? 'Accuse' : speech === 'Agree' ? 'Agree — it’s' : 'Defend'
  return (
    <div className="actions__row">
      {back}
      <p className="actions__hint">{speech === 'Agree' ? 'Join an accusation already made today.' : 'Choose someone.'} <span>Click a villager.</span></p>
      <button className={speech === 'Defend' ? 'btn' : 'btn btn--primary'} disabled={selected.length === 0 || busy} onClick={() => say({ statement: speech, target: selected[0] })}>
        {verb} {name(selected[0])}
      </button>
    </div>
  )
}

function summaryDawn(view: VillageView) {
  const d = view.dawn
  if (!d) return 'Morning comes.'
  const dead = d.dead.map((s) => (view.players[s].isMe ? 'you' : view.players[s].name))
  const parts = [dead.length === 0 ? 'Nobody died in the night.' : `Found dead: ${dead.join(', ')}.`]
  if (d.survived.length > 0) parts.push('Someone was attacked and lived.')
  if (d.clue) parts.push(`Clue: ${d.clue}`)
  return parts.join(' ')
}

function summaryVerdict(view: VillageView) {
  const v = view.verdict
  if (!v) return 'Night is coming.'
  if (v.pardon) return v.pardon
  if (v.hanged.length === 0) return 'Nobody hangs tonight.'
  if (v.hanged.includes(view.me.seat)) return 'They hanged you. The killings will go on without you.'
  return `${v.hanged.map((s) => view.players[s].name).join(' and ')} hanged — and the killings go on.`
}

function Ending({ view, onMenu }: { view: VillageView; onMenu: () => void }) {
  const myTeam = view.me.role === 'Killer' ? 'Killer' : 'Village'
  const won = view.winner === myTeam
  return (
    <div className="actions__row">
      <p className={won ? 'ending ending--won' : 'ending ending--lost'}>
        <strong>{view.winner === 'Village' ? 'The Killer is dead.' : 'The Killer wins.'}</strong>
        <span>{won ? 'You won.' : 'You lost.'}{view.killerManner && ` The Killer killed as ${view.killerManner}.`}</span>
      </p>
      <button className="btn btn--primary" onClick={onMenu}>Back to the menu</button>
    </div>
  )
}
