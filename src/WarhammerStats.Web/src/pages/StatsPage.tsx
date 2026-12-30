import { NavLink, Outlet, useSearchParams } from 'react-router'
import { history } from '../api/mock'
import { PeriodPicker } from '../components/PeriodPicker'
import { todayInTashkent } from '../lib/dates'
import { isInPeriod, type Period, readPeriod, writePeriod } from '../lib/period'

const views = [
  { to: '/stats', label: 'Сводка' },
  { to: '/stats/games', label: 'Все игры' },
]

// The period belongs to both views, so it lives in the address and survives switching between them.
export function StatsPage() {
  const [params, setParams] = useSearchParams()
  const today = todayInTashkent()
  const period = readPeriod(params, today)
  const games = history.filter((game) => isInPeriod(game.gameDate, period))

  function changePeriod(next: Period) {
    const address = writePeriod(next)
    const query = params.get('q')
    if (query) address.set('q', query)
    setParams(address, { replace: true })
  }

  return (
    <div className="page pt-8 pb-16 md:pt-12">
      <div className="flex flex-wrap items-start justify-between gap-x-8 gap-y-4">
        <h1 className="text-5xl md:text-6xl">Статистика клуба</h1>
        <PeriodPicker period={period} firstDay={history[0]?.gameDate ?? today} lastDay={today} onChange={changePeriod} />
      </div>

      <nav aria-label="Вид статистики" className="mt-6 flex border-b-4 border-accent">
        {views.map((view) => (
          <NavLink
            key={view.to}
            end
            to={{ pathname: view.to, search: writePeriod(period).toString() }}
            className="flex min-h-12 items-center border-b-4 border-transparent px-4 text-lg font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink"
          >
            {view.label}
          </NavLink>
        ))}
      </nav>

      <Outlet context={games} />
    </div>
  )
}
