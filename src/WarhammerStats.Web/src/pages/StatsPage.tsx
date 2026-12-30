import { Outlet, useSearchParams } from 'react-router'
import { PeriodPicker } from '../components/PeriodPicker'
import { Tabs } from '../components/Tabs'
import { todayInTashkent } from '../lib/dates'
import { isInPeriod, type Period, readPeriod, writePeriod } from '../lib/period'
import { useHistory } from '../store'

const views = [
  { to: '/stats', label: 'Сводка Wh40k' },
  { to: '/stats/games', label: 'Все игры' },
]

export function StatsPage() {
  const [params, setParams] = useSearchParams()
  const today = todayInTashkent()
  const history = useHistory()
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

      <Tabs label="Вид статистики" tabs={views.map(({ to, label }) => ({ to: `${to}?${writePeriod(period)}`, label }))} />

      <Outlet context={games} />
    </div>
  )
}
