import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../api'
import { useAuth } from '../auth'
import { Snow } from '../components/Snow'
import { roleAs } from '../game/text'
import type { VillageSummary, VillageView } from '../game/types'
import '../village.css'

const sizes = [
  { players: 8, label: 'A hamlet', note: '8 souls · thaw on day 3' },
  { players: 12, label: 'A village', note: '12 souls · thaw on day 4' },
  { players: 16, label: 'A large village', note: '16 souls · thaw on day 5' },
  { players: 20, label: 'A town', note: '20 souls · thaw on day 5' },
]

export default function VillageMenu() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [size, setSize] = useState(12)
  const [recent, setRecent] = useState<VillageSummary[]>([])
  const [busy, setBusy] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [rules, setRules] = useState(false)

  useEffect(() => {
    api<VillageSummary[]>('/api/village/matches').then(setRecent).catch(() => setRecent([]))
  }, [])

  const unfinished = recent.find((r) => r.phase !== 'Finished')

  async function enter() {
    setBusy(true)
    setError(null)
    try {
      const v = await api<VillageView>('/api/village/matches', { method: 'POST', body: { players: size } })
      navigate(`/village/${v.id}`)
    } catch (e) {
      setError(e instanceof Error ? e.message : 'The road is snowed in.')
      setBusy(false)
    }
  }

  return (
    <div className="screen screen--center menu">
      <Snow />
      <div className="menu__moon" />
      <div className="vignette" />

      <div className="menu__user">
        <span>{user?.userName}</span>
        {user?.isAdmin && <Link className="link" to="/admin">Characters</Link>}
        <button className="link" onClick={logout}>Leave</button>
      </div>

      <main className="menu__main">
        <h1 className="logo">Blackhood</h1>
        <p className="tagline">A village cut off by snow. One of your neighbours is a killer.</p>

        <section className="menu__nav">
          <h2 className="menu__heading">Singleplayer</h2>
          <div className="sizes" role="radiogroup" aria-label="Village size">
            {sizes.map((s) => (
              <button key={s.players} role="radio" aria-checked={size === s.players} className={size === s.players ? 'size size--on' : 'size'} onClick={() => setSize(s.players)}>
                <strong>{s.label}</strong>
                <small>{s.note}</small>
              </button>
            ))}
          </div>
          <button className="btn btn--primary btn--wide" onClick={enter} disabled={busy}>
            {busy ? 'Walking the snowy road…' : 'Enter the village'}
          </button>
          {unfinished && (
            <button className="btn btn--wide" onClick={() => navigate(`/village/${unfinished.id}`)}>
              Return to {unfinished.villageName}
              <small>day {unfinished.day} · you are {roleAs(unfinished.role)}</small>
            </button>
          )}
          {error && <p className="form-error">{error}</p>}

          <h2 className="menu__heading">Multiplayer</h2>
          <div className="menu__row">
            <button className="btn" disabled>Host a village<small>coming later</small></button>
            <button className="btn" disabled>Join a village<small>coming later</small></button>
          </div>

          <button className="link" onClick={() => setRules((r) => !r)}>{rules ? 'Hide the rules' : 'How is it played?'}</button>
          {rules && <Rules />}

          {recent.some((r) => r.phase === 'Finished') && (
            <div className="recent">
              <h2 className="menu__heading">Past villages</h2>
              <ul>
                {recent.filter((r) => r.phase === 'Finished').map((r) => (
                  <li key={r.id}>
                    <Link className="link" to={`/village/${r.id}`}>{r.villageName}</Link>
                    <span>{r.players} souls · {r.role} · day {r.day}</span>
                    <strong className={r.won ? 'won' : 'lost'}>{r.won ? 'won' : 'lost'}</strong>
                  </li>
                ))}
              </ul>
            </div>
          )}
        </section>
      </main>
    </div>
  )
}

function Rules() {
  return (
    <div className="rules">
      <p>
        Up to 20 people are snowed in. Among them is <strong>one Killer</strong>. Everyone has a secret role; everyone else wants the Killer
        dead. The dead never reveal who they were — and anyone may lie about their role.
      </p>
      <ul>
        <li><strong>Night</strong> — the Killer murders someone; the night roles act (Healer, Watchman, Beggar, Tracker…).</li>
        <li><strong>Morning</strong> — the host announces the dead (never their role), sometimes a clue about the Killer, sometimes an event. The Confessor learns one person’s exact role.</li>
        <li><strong>The square</strong> — accuse, agree, defend, claim a role, reveal what you know, say what you saw — or keep quiet.</li>
        <li><strong>Evening</strong> — before bed everyone votes: <em>who is the Killer?</em> The most votes hangs; a tie hangs nobody.</li>
      </ul>
      <p>The village wins when the Killer dies. The Killer wins when only two are left — or when the thaw opens the pass.</p>
      <p>Each game one of five hosts tells the story, each with their own manner.</p>
    </div>
  )
}
