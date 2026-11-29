import { useMemo, type CSSProperties } from 'react'

/** Slowly falling snow — purely decorative. */
export function Snow({ count = 60 }: { count?: number }) {
  const flakes = useMemo(
    () =>
      Array.from({ length: count }, (_, i) => ({
        id: i,
        left: Math.random() * 100,
        delay: Math.random() * -20,
        duration: 10 + Math.random() * 14,
        size: 1.5 + Math.random() * 3,
        drift: (Math.random() - 0.5) * 140,
        opacity: 0.25 + Math.random() * 0.55,
      })),
    [count],
  )

  return (
    <div className="snow" aria-hidden="true">
      {flakes.map((f) => (
        <span
          key={f.id}
          className="flake"
          style={
            {
              left: `${f.left}%`,
              width: f.size,
              height: f.size,
              opacity: f.opacity,
              animationDelay: `${f.delay}s`,
              animationDuration: `${f.duration}s`,
              '--drift': `${f.drift}px`,
            } as CSSProperties
          }
        />
      ))}
    </div>
  )
}
