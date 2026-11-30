import { useCallback, useEffect, useMemo, useState } from 'react'
import { api } from '../api'
import { Portrait } from '../components/Portrait'
import { Snow } from '../components/Snow'
import { useTypewriter } from '../components/useTypewriter'
import { roleGoal } from '../game/text'
import type { HostView, VillagerView, VillageView } from '../game/types'
import '../arrival.css'

type Step = { kind: 'road' } | { kind: 'host' } | { kind: 'villager'; index: number } | { kind: 'role' }

/** Long villages introduce only a handful of faces; the rest are met in the square. */
const MAX_MEETINGS = 6

/**
 * The arrival: the snowy road, the host, a few villagers, then the secret role.
 * Everything shown here is public except the player's own role.
 */
export default function Arrival({ match, onDone }: { match: VillageView; onDone: (v: VillageView) => void }) {
  const villagers = useMemo(() => match.players.filter((p) => !p.isMe && p.intro).slice(0, MAX_MEETINGS), [match.players])
  const [step, setStep] = useState<Step>({ kind: 'road' })
  const [busy, setBusy] = useState(false)

  const finishIntro = useCallback(async () => {
    if (busy) return
    setBusy(true)
    try {
      onDone(await api<VillageView>(`/api/village/matches/${match.id}/intro-complete`, { method: 'POST' }))
    } catch {
      setBusy(false)
    }
  }, [busy, match.id, onDone])

  const next = useCallback(() => {
    setStep((s) => {
      if (s.kind === 'road') return { kind: 'host' }
      if (s.kind === 'host') return villagers.length > 0 ? { kind: 'villager', index: 0 } : { kind: 'role' }
      if (s.kind === 'villager') return s.index + 1 < villagers.length ? { kind: 'villager', index: s.index + 1 } : { kind: 'role' }
      return s
    })
  }, [villagers.length])

  const met = step.kind === 'villager' ? villagers.slice(0, step.index) : step.kind === 'role' ? villagers : []

  return (
    <div className={`arrival arrival--${step.kind === 'road' ? 'door' : step.kind}`}>
      <div className="arrival__night" />
      <Snow count={step.kind === 'road' ? 110 : 50} />
      {step.kind !== 'road' && <div className="arrival__glow arrival__glow--cold" />}
      <div className="vignette" />

      <button className="arrival__skip link" onClick={finishIntro} disabled={busy}>
        Skip ›
      </button>

      {step.kind === 'road' && <Road match={match} onNext={next} />}
      {step.kind === 'host' && <HostGreeting host={match.host} onNext={next} />}
      {step.kind === 'villager' && (
        <Meeting key={step.index} host={match.host} villager={villagers[step.index]} onNext={next} last={step.index === villagers.length - 1} others={match.total - 1 - villagers.length} />
      )}
      {step.kind === 'role' && <RoleDeal match={match} onSit={finishIntro} busy={busy} />}

      {met.length > 0 && (
        <div className="arrival__seated" aria-label="Already met">
          {met.map((o) => (
            <div key={o.seat} className="arrival__seated-guest">
              <Portrait hue={o.portraitHue} code={o.code} hasImage={o.hasPortrait} />
              <span>{o.name}</span>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

/* ---------------------------------------------------------------------------------- */

/** Space / Enter / click: first completes the current line, then advances. */
function useAdvance(done: boolean, finish: () => void, onNext: (() => void) | null) {
  const advance = useCallback(() => {
    if (!done) finish()
    else onNext?.()
  }, [done, finish, onNext])

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if (e.key === ' ' || e.key === 'Enter') {
        e.preventDefault()
        advance()
      }
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  }, [advance])

  return advance
}

function Road({ match, onNext }: { match: VillageView; onNext: () => void }) {
  const text = `Snow closes the pass behind you. Ahead lies ${match.villageName} — ${match.total} souls, and no way out until the thaw.`
  const { shown, done, finish } = useTypewriter(text, 40)
  const advance = useAdvance(done, finish, onNext)

  return (
    <div className="door" onClick={advance}>
      <div className="road__lights" aria-hidden="true">
        {Array.from({ length: 7 }, (_, i) => <span key={i} style={{ animationDelay: `${i * 0.6}s` }} />)}
      </div>
      <p className="door__text">{shown}</p>
      {done && <span className="hint">click to walk into the village</span>}
    </div>
  )
}

function HostFigure({ host, small = false }: { host: HostView; small?: boolean }) {
  return (
    <div className={small ? 'host-figure host-figure--small' : 'host-figure'}>
      <div className="host-figure__candle" aria-hidden="true" />
      <Portrait hue={host.hue} host />
      <div className="nameplate nameplate--host">
        <strong>{host.name}</strong>
        <span>{host.title}</span>
      </div>
    </div>
  )
}

function HostGreeting({ host, onNext }: { host: HostView; onNext: () => void }) {
  const { shown, done, finish } = useTypewriter(host.greeting)
  const advance = useAdvance(done, finish, onNext)

  return (
    <div className="stage-center" onClick={advance}>
      <HostFigure host={host} />
      <Speech speaker={host.name} text={shown} />
      {done && <p className="gesture">*{host.style}*</p>}
      {done && <span className="hint">tonight your host is {host.title.toLowerCase()}</span>}
    </div>
  )
}

function Meeting({ host, villager, onNext, last, others }: { host: HostView; villager: VillagerView; onNext: () => void; last: boolean; others: number }) {
  const intro = villager.intro
  const { shown, done, finish } = useTypewriter(intro?.line ?? '…')
  const advance = useAdvance(done, finish, onNext)

  return (
    <div className="stage-center guest-stage" onClick={advance}>
      <HostFigure host={host} small />
      <div className="guest-card">
        <Portrait hue={villager.portraitHue} code={villager.code} hasImage={villager.hasPortrait} className="guest-card__portrait" />
        <div className="nameplate guest-card__plate">
          <strong>{villager.name}</strong>
          <span>{villager.title}</span>
        </div>
      </div>

      <Speech speaker={villager.name} text={shown} variant="guest" direction={done ? intro?.direction : null} />
      {done && <p className="gesture">{villager.look}</p>}
      {done && <span className="hint">{last ? (others > 0 ? `${others} more you will meet in the square` : 'night is falling') : 'next villager'}</span>}
    </div>
  )
}

function RoleDeal({ match, onSit, busy }: { match: VillageView; onSit: () => void; busy: boolean }) {
  const [flipped, setFlipped] = useState(false)
  const { shown, done, finish } = useTypewriter(`That night, a folded note is slipped under your door. “${match.host.roleNote}”`)
  useAdvance(done, finish, flipped ? onSit : () => setFlipped(true))

  return (
    <div className="stage-center role-stage">
      <p className="door__text door__text--small" onClick={finish}>{shown}</p>

      <button className={flipped ? 'role-flip role-flip--open' : 'role-flip'} onClick={() => setFlipped(true)} disabled={!done || flipped} aria-label="Unfold the note">
        <span className="role-flip__inner">
          <span className="role-flip__back">A sealed note</span>
          <span className={`role-flip__front role-flip__front--${match.me.role.toLowerCase()}`}>
            <small>You are</small>
            <strong>{match.me.role}</strong>
            <em>{roleGoal(match.me.role)}</em>
            <span>{match.me.description}</span>
            {match.me.manner && <span className="role-flip__partners">{match.me.manner}</span>}
          </span>
        </span>
      </button>

      {flipped ? (
        <button className="btn btn--primary" onClick={onSit} disabled={busy}>
          Burn the note
        </button>
      ) : (
        done && <span className="hint">unfold the note</span>
      )}
    </div>
  )
}

function Speech({ speaker, text, variant = 'host', direction }: { speaker: string; text: string; variant?: 'host' | 'guest'; direction?: string | null }) {
  return (
    <div className={`speech speech--${variant}`}>
      <span className="speech__speaker">{speaker}</span>
      <q className="speech__text">{text}</q>
      {direction && <span className="speech__direction">({direction})</span>}
    </div>
  )
}
