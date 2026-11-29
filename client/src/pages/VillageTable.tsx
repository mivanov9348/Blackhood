import { useCallback, useEffect, useMemo, useRef, useState, type CSSProperties } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { api } from '../api'
import { Portrait } from '../components/Portrait'
import { Snow } from '../components/Snow'
import { deathName, phaseName, roleInfo } from '../game/text'
import type { StatementKind, VillageAction, VillageEvent, VillagerView, VillageRole, VillageView } from '../game/types'
import Arrival from './Arrival'
import '../village.css'

/** How long each chronicle line lingers before the next one appears (ms). */
const pace: Record<string, number> = { say: 1100, reply: 900, tell: 1300, death: 1700, line: 1300, hang: 1400, shot: 1400, hunter: 1300, end: 1500, reveal: 250 }

type Choice = { kind: StatementKind; target?: number; role?: VillageRole; hooded?: boolean }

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
    const id = window.setTimeout(() => setShown((n) => n + 1), pace[e.kind] ?? 700)
    return () => window.clearTimeout(id)
  }, [view, shown, total])

  const caughtUp = shown >= total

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
          setShown(v.events.length - countTail(v.events))
        }}
      />
    )

  return <Village view={view} shown={shown} caughtUp={caughtUp} busy={busy} error={error} act={act} skip={() => setShown(total)} onMenu={() => navigate('/')} />
}

/** After the arrival, replay what happened on the first night (everything after the intro line). */
function countTail(events: VillageEvent[]) {
  const i = events.findIndex((e) => e.kind === 'intro')
  return i < 0 ? 0 : events.length - (i + 1)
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
  const visible = view.events.slice(0, shown)
  const deathsShown = useMemo(() => new Set(visible.filter((e) => e.kind === 'death' && e.seat != null).map((e) => e.seat!)), [visible])
  const last = visible[visible.length - 1]
  const speaking = last && (last.kind === 'say' || last.kind === 'reply' || last.kind === 'tell' || last.kind === 'line') ? last.seat : null
  const dying = last && (last.kind === 'death' || last.kind === 'line') ? last.seat : null
  const pending = caughtUp ? view.pending : null
  const finished = view.phase === 'Finished' && caughtUp
  const night = caughtUp ? view.phase === 'Night' : last?.kind === 'night' || (last?.day === view.day && view.phase === 'Night')

  const [selected, setSelected] = useState<number | null>(null)
  const [choice, setChoice] = useState<Choice | null>(null)
  useEffect(() => {
    setSelected(null)
    setChoice(null)
  }, [view.phase, view.day, pending?.kind])

  const targeting = pending && pending.kind !== 'continue' && (pending.kind !== 'speak' || (choice && needsTarget(choice.kind)))
  const targets = targeting ? (pending!.kind === 'speak' && choice?.kind === 'Agree' ? accusedToday(view) : pending!.targets) : []

  const pick = (seat: number) => {
    if (!targets.includes(seat)) return
    setSelected(seat)
  }

  return (
    <div className={`village village--${night ? 'night' : 'day'} ${finished ? 'village--over' : ''}`}>
      <Snow count={night ? 70 : 35} />
      <div className="vignette" />

      <header className="village__bar">
        <button className="link" onClick={onMenu}>‹ Menu</button>
        <span className="village__name">{view.villageName}</span>
        <span>Day {view.day} · <strong>{phaseName[view.phase]}</strong></span>
        <span title="Hooded still alive">{finished ? '' : `🜲 ${view.hoodedLeft} hooded remain`}</span>
      </header>

      <aside className="village__side">
        <RoleCard view={view} />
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
            target={targets.includes(p.seat)}
            selected={selected === p.seat}
            votes={caughtUp && view.verdict && view.phase === 'Verdict' ? Object.values(view.verdict.votes).filter((t) => t === p.seat).length : 0}
            onPick={() => pick(p.seat)}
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
          <Pending view={view} kind={pending.kind} selected={selected} choice={choice} setChoice={setChoice} setSelected={setSelected} busy={busy} act={act} />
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

function needsTarget(kind: StatementKind) {
  return kind === 'Accuse' || kind === 'Agree' || kind === 'Defend' || kind === 'Investigation'
}

function accusedToday(view: VillageView) {
  const set = new Set<number>()
  for (const s of view.today)
    if (s.target != null && (s.kind === 'Accuse' || s.kind === 'Agree' || (s.kind === 'Investigation' && s.hooded))) set.add(s.target)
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
  onPick: () => void
}) {
  const { p, index, count, dead, speaking, dying, target, selected, votes, onPick } = props
  // The human sits at the bottom of the ring; the rest go round.
  const angle = Math.PI / 2 + (index / count) * Math.PI * 2
  const style = { left: `${50 + 41 * Math.cos(angle)}%`, top: `${50 + 38 * Math.sin(angle)}%` } as CSSProperties
  const cls = ['seat-v', p.isMe && 'seat-v--me', dead && 'seat-v--dead', speaking && 'seat-v--speaking', dying && 'seat-v--dying', target && 'seat-v--target', selected && 'seat-v--selected']
    .filter(Boolean)
    .join(' ')
  // The server only sends roles this seat may know; a death is shown once its line is read.
  const role = p.alive || dead ? p.role : null

  return (
    <button className={cls} style={style} onClick={onPick} disabled={!target} aria-label={p.name}>
      <Portrait hue={p.portraitHue} code={p.code} hasImage={p.hasPortrait} />
      <span className="seat-v__name">{p.isMe ? 'You' : p.name}</span>
      {!p.isMe && <span className="seat-v__title">{p.title}</span>}
      <span className="seat-v__chips">
        {role && <span className={`chip chip--${role.toLowerCase()}`}>{roleInfo[role].name}</span>}
        {!dead && !p.isMe && p.claimedRole && <span className="chip chip--claim">claims {roleInfo[p.claimedRole].name}</span>}
        {!dead && p.checkedHooded != null && <span className={p.checkedHooded ? 'chip chip--hooded' : 'chip chip--clean'}>{p.checkedHooded ? 'hooded!' : 'clean'}</span>}
        {dead && p.deathCause && <span className="chip chip--muted">{deathName[p.deathCause]}</span>}
        {votes > 0 && <span className="chip chip--votes">{votes} vote{votes > 1 ? 's' : ''}</span>}
      </span>
    </button>
  )
}

function RoleCard({ view }: { view: VillageView }) {
  const r = roleInfo[view.me.role]
  return (
    <div className={`vrole vrole--${view.me.role.toLowerCase()}`}>
      <small>You are</small>
      <strong>{r.name}</strong>
      <em>{r.goal}</em>
      <p>{r.hint}</p>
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
  kind: string
  selected: number | null
  choice: Choice | null
  setChoice: (c: Choice | null) => void
  setSelected: (s: number | null) => void
  busy: boolean
  act: (a: VillageAction) => void
}

function Pending({ view, kind, selected, choice, setChoice, setSelected, busy, act }: PendingProps) {
  const name = (seat: number | null) => (seat == null ? '…' : view.players[seat].isMe ? 'yourself' : view.players[seat].name)

  switch (kind) {
    case 'kill':
    case 'heal':
    case 'investigate': {
      const verb = kind === 'kill' ? 'Kill' : kind === 'heal' ? 'Protect' : 'Question'
      return (
        <div className="actions__row">
          <p className="actions__hint">{roleInfo[view.me.role].night} <span>Click a villager.</span></p>
          <button className={kind === 'kill' ? 'btn btn--primary' : 'btn'} disabled={selected == null || busy} onClick={() => act({ type: 'night', target: selected })}>
            {verb} {name(selected)}
          </button>
        </div>
      )
    }
    case 'continue':
      return (
        <div className="actions__row">
          <p className="actions__hint">{view.phase === 'Dawn' ? summaryDawn(view) : summaryVerdict(view)}</p>
          <button className="btn btn--primary" disabled={busy} onClick={() => act({ type: 'continue' })}>
            {view.phase === 'Dawn' ? 'Go to the square' : 'Night falls…'}
          </button>
        </div>
      )
    case 'shoot':
      return (
        <div className="actions__row">
          <p className="actions__hint">You are dying. Your crossbow is still loaded. <span>Click a villager.</span></p>
          <button className="btn btn--primary" disabled={selected == null || busy} onClick={() => act({ type: 'shoot', target: selected })}>
            Shoot {name(selected)}
          </button>
        </div>
      )
    case 'vote':
      return (
        <div className="actions__row">
          <p className="actions__hint">Who hangs at dusk? <span>Click a villager.</span></p>
          <button className="btn btn--primary" disabled={selected == null || busy} onClick={() => act({ type: 'vote', target: selected })}>
            Vote for {name(selected)}
          </button>
          <button className="btn" disabled={busy} onClick={() => act({ type: 'vote', target: -1 })}>Abstain</button>
        </div>
      )
    case 'speak':
      return <Speak view={view} selected={selected} choice={choice} setChoice={setChoice} setSelected={setSelected} busy={busy} act={act} name={name} />
    default:
      return null
  }
}

function Speak({ view, selected, choice, setChoice, setSelected, busy, act, name }: Omit<PendingProps, 'kind'> & { name: (s: number | null) => string }) {
  const agreeable = accusedToday(view).length > 0
  const say = (c: Choice) => act({ type: 'speak', statement: c.kind, target: c.target, role: c.role, hooded: c.hooded })
  const choose = (kind: StatementKind) => {
    setSelected(null)
    setChoice({ kind })
  }

  if (!choice)
    return (
      <div className="actions__row actions__row--wrap">
        <p className="actions__hint">Your turn to speak.</p>
        <button className="btn" onClick={() => choose('Accuse')}>Accuse…</button>
        <button className="btn" onClick={() => choose('Agree')} disabled={!agreeable}>Agree with…</button>
        <button className="btn" onClick={() => choose('Defend')}>Defend…</button>
        <button className="btn" onClick={() => choose('ClaimRole')}>Claim a role…</button>
        <button className="btn" onClick={() => choose('Investigation')}>“I questioned…”</button>
        <button className="btn" disabled={busy} onClick={() => say({ kind: 'Silent' })}>Keep quiet</button>
      </div>
    )

  const back = <button className="link" onClick={() => setChoice(null)}>‹ back</button>

  if (choice.kind === 'ClaimRole')
    return (
      <div className="actions__row actions__row--wrap">
        {back}
        <p className="actions__hint">“I am…”</p>
        {(['Villager', 'Healer', 'Inquisitor', 'Hunter'] as VillageRole[]).map((r) => (
          <button key={r} className="btn" disabled={busy} onClick={() => say({ kind: 'ClaimRole', role: r })}>
            {roleInfo[r].name}
          </button>
        ))}
      </div>
    )

  if (choice.kind === 'Investigation')
    return (
      <div className="actions__row actions__row--wrap">
        {back}
        <p className="actions__hint">“I am the Inquisitor. Last night I questioned {name(selected)}…” <span>Click a villager.</span></p>
        <button className="btn btn--primary" disabled={selected == null || busy} onClick={() => say({ kind: 'Investigation', target: selected!, hooded: true })}>…they are Hooded</button>
        <button className="btn" disabled={selected == null || busy} onClick={() => say({ kind: 'Investigation', target: selected!, hooded: false })}>…they are clean</button>
      </div>
    )

  const verb = choice.kind === 'Accuse' ? 'Accuse' : choice.kind === 'Agree' ? 'Agree — it’s' : 'Defend'
  return (
    <div className="actions__row">
      {back}
      <p className="actions__hint">{choice.kind === 'Agree' ? 'Join an accusation already made today.' : 'Choose someone.'} <span>Click a villager.</span></p>
      <button className={choice.kind === 'Defend' ? 'btn' : 'btn btn--primary'} disabled={selected == null || busy} onClick={() => say({ kind: choice.kind, target: selected! })}>
        {verb} {name(selected)}
      </button>
    </div>
  )
}

function summaryDawn(view: VillageView) {
  const d = view.dawn
  if (!d || d.victim == null) return d?.saved ? 'Someone was attacked — and lived.' : 'Nobody died in the night.'
  const v = view.players[d.victim]
  return v.isMe ? 'You did not live to see the dawn.' : `${v.name} is dead. They were ${roleInfo[v.role ?? 'Villager'].as}.`
}

function summaryVerdict(view: VillageView) {
  const h = view.verdict?.hanged
  if (h == null) return 'The village could not agree. Nobody hangs today.'
  const v = view.players[h]
  return v.isMe ? 'They hanged you.' : `${v.name} was hanged. They were ${roleInfo[v.role ?? 'Villager'].as}.`
}

function Ending({ view, onMenu }: { view: VillageView; onMenu: () => void }) {
  const myTeam = view.me.role === 'Hooded' ? 'Hooded' : 'Village'
  const won = view.winner === myTeam
  return (
    <div className="actions__row">
      <p className={won ? 'ending ending--won' : 'ending ending--lost'}>
        <strong>{view.winner === 'Village' ? 'The village survives.' : 'The Hooded take the village.'}</strong>
        <span>{won ? 'You won.' : 'You lost.'}</span>
      </p>
      <button className="btn btn--primary" onClick={onMenu}>Back to the menu</button>
    </div>
  )
}
