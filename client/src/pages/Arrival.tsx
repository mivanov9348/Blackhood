import { useCallback, useEffect, useMemo, useState } from 'react'
import { api } from '../api'
import { Portrait } from '../components/Portrait'
import { Snow } from '../components/Snow'
import { useTypewriter } from '../components/useTypewriter'
import { roleInfo } from '../game/text'
import type { VillagerView, VillageView } from '../game/types'
import '../arrival.css'

type Step = { kind: 'road' } | { kind: 'villager'; index: number } | { kind: 'role' }

/**
 * The arrival: the snowy road, the villagers one by one, then the secret role.
 * Everything shown here is public except the player's own role.
 */
export default function Arrival({ match, onDone }: { match: VillageView; onDone: (v: VillageView) => void }) {
  const villagers = useMemo(() => match.players.filter((p) => !p.isMe), [match.players])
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
      if (s.kind === 'road') return { kind: 'villager', index: 0 }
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
      {step.kind === 'villager' && <Meeting key={step.index} villager={villagers[step.index]} onNext={next} last={step.index === villagers.length - 1} />}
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

function Meeting({ villager, onNext, last }: { villager: VillagerView; onNext: () => void; last: boolean }) {
  const intro = villager.intro
  const { shown, done, finish } = useTypewriter(intro?.line ?? '…')
  const advance = useAdvance(done, finish, onNext)

  return (
    <div className="stage-center guest-stage" onClick={advance}>
      <div className="guest-card">
        <Portrait hue={villager.portraitHue} code={villager.code} hasImage={villager.hasPortrait} className="guest-card__portrait" />
        <div className="nameplate guest-card__plate">
          <strong>{villager.name}</strong>
          <span>{villager.title}</span>
        </div>
      </div>

      <div className="speech speech--guest">
        <span className="speech__speaker">{villager.name}</span>
        <q className="speech__text">{shown}</q>
        {done && intro?.direction && <span className="speech__direction">({intro.direction})</span>}
      </div>
      {done && intro?.gesture && <p className="gesture">*{intro.gesture.charAt(0).toLowerCase() + intro.gesture.slice(1)}*</p>}
      {done && <span className="hint">{last ? 'night is falling' : 'next villager'}</span>}
    </div>
  )
}

function RoleDeal({ match, onSit, busy }: { match: VillageView; onSit: () => void; busy: boolean }) {
  const [flipped, setFlipped] = useState(false)
  const { shown, done, finish } = useTypewriter('That night, a folded note is slipped under your door.')
  const role = roleInfo[match.me.role]
  useAdvance(done, finish, flipped ? onSit : () => setFlipped(true))
  const partners = match.players.filter((p) => !p.isMe && p.role === 'Hooded')

  return (
    <div className="stage-center role-stage">
      <p className="door__text door__text--small" onClick={finish}>{shown}</p>

      <button className={flipped ? 'role-flip role-flip--open' : 'role-flip'} onClick={() => setFlipped(true)} disabled={!done || flipped} aria-label="Unfold the note">
        <span className="role-flip__inner">
          <span className="role-flip__back">A sealed note</span>
          <span className={`role-flip__front role-flip__front--${match.me.role.toLowerCase()}`}>
            <small>You are</small>
            <strong>{role.name}</strong>
            <em>{role.goal}</em>
            <span>{role.hint}</span>
            {partners.length > 0 && <span className="role-flip__partners">Your brothers: {partners.map((p) => p.name).join(', ')}</span>}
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
