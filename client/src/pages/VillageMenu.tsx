import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../api'
import { useAuth } from '../auth'
import { Snow } from '../components/Snow'
import { roleInfo } from '../game/text'
import type { VillageSummary, VillageView } from '../game/types'
import '../village.css'

const sizes = [
  { players: 7, label: 'A hamlet', note: '7 souls · 2 Hooded' },
  { players: 9, label: 'A village', note: '9 souls · 2 Hooded · a Hunter' },
  { players: 11, label: 'A town', note: '11 souls · 3 Hooded · a Hunter' },
]

export default function VillageMenu() {
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const [size, setSize] = useState(9)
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
        <p className="tagline">A village cut off by snow. Some of your neighbours wear black hoods at night.</p>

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
              <small>day {unfinished.day} · you are {roleInfo[unfinished.role].name.toLowerCase()}</small>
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
                    <span>{r.players} souls · {roleInfo[r.role].name} · day {r.day}</span>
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
        Everyone gets a secret role. <strong>The Hooded</strong> know each other and kill one person every night. Everyone else is the village, and
        wins by hanging every Hooded. The Hooded win when they are as many as the honest folk.
      </p>
      <ul>
        <li><strong>Night</strong> — the Hooded choose a victim, the <em>Healer</em> protects someone, the <em>Inquisitor</em> questions someone.</li>
        <li><strong>Dawn</strong> — the village learns who died. The dead show their true role.</li>
        <li><strong>The square</strong> — two rounds of talk: accuse, agree, defend, claim a role, reveal an inquiry — or keep quiet. Anyone may lie.</li>
        <li><strong>The vote</strong> — the most votes hangs at dusk. A tie hangs nobody.</li>
        <li><strong>The Hunter</strong> — when they die, they shoot one person.</li>
      </ul>
      <p>Watch the faces: a liar sometimes betrays themselves with a gesture.</p>
    </div>
  )
}
