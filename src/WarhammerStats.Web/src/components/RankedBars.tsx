type RankedBarsProps = {
  rows: { id: string; label: string; count: number }[]
  formatCount: (count: number) => string
  // Splits a long list in two on wide screens. Both halves keep one scale.
  twoColumns?: boolean
}

export function RankedBars({ rows, formatCount, twoColumns = false }: RankedBarsProps) {
  const max = Math.max(...rows.map((row) => row.count), 1)

  return (
    <ul className={twoColumns ? 'gap-x-16 lg:columns-2' : ''}>
      {rows.map((row) => (
        <li key={row.id} title={`${row.label}: ${formatCount(row.count)}`} className="group grid break-inside-avoid grid-cols-[9.5rem_minmax(0,1fr)] items-center gap-3 pb-1 sm:grid-cols-[11rem_minmax(0,1fr)]">
          <span className="text-sm sm:text-base">{row.label}</span>
          <span className="flex items-center gap-2 py-1">
            <span
              className="h-4 bg-mark group-hover:bg-accent"
              style={{ width: `calc((100% - 3rem) * ${row.count / max})` }}
            />
            <span className="text-sm tabular-nums">{row.count}</span>
          </span>
        </li>
      ))}
    </ul>
  )
}
