import type { GameDay } from '../api/types'

export function EventText({ day, className }: { day: GameDay; className: string }) {
  if (!day.title && !day.description) return null
  return (
    <div className={className}>
      {day.title && <h2 className="text-3xl wrap-anywhere">{day.title}</h2>}
      {day.description && <p className="mt-2 text-lg wrap-anywhere whitespace-pre-line">{day.description}</p>}
    </div>
  )
}
