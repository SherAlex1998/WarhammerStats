const paths = { left: 'M10 3 5 8l5 5', right: 'm6 3 5 5-5 5' }

export function Chevron({ to }: { to: keyof typeof paths }) {
  return (
    <svg viewBox="0 0 16 16" className="size-4" fill="none" stroke="currentColor" strokeWidth="1.75" aria-hidden="true">
      <path d={paths[to]} />
    </svg>
  )
}
