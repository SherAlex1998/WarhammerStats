import { useEffect } from 'react'
import { Link, NavLink, Route, Routes, useLocation } from 'react-router'
import { GameList } from './components/GameList'
import { StatsSummary } from './components/StatsSummary'
import { BookingPage } from './pages/BookingPage'
import { HomePage } from './pages/HomePage'
import { StatsPage } from './pages/StatsPage'

const CLUB_NAME = 'Warhammer Tashkent'

const links = [
  { to: '/', label: 'Главная' },
  { to: '/booking', label: 'Запись' },
  { to: '/stats', label: 'Статистика' },
]

export function App() {
  const { pathname } = useLocation()
  useEffect(() => {
    window.scrollTo(0, 0)
  }, [pathname])

  return (
    <div className="flex min-h-dvh flex-col">
      <Header />
      <main className="flex-1">
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/booking" element={<BookingPage />} />
          <Route path="/stats" element={<StatsPage />}>
            <Route index element={<StatsSummary />} />
            <Route path="games" element={<GameList />} />
          </Route>
          <Route path="*" element={<NotFound />} />
        </Routes>
      </main>
      <Footer />
    </div>
  )
}

function Header() {
  return (
    <header className="sticky top-0 z-20 border-b-4 border-accent bg-deep">
      <div className="page flex flex-wrap items-center justify-between gap-x-6">
        <Link to="/" className="flex min-h-12 items-center font-display text-2xl font-extrabold md:min-h-16">
          {CLUB_NAME}
        </Link>
        <nav aria-label="Разделы сайта" className="-mx-3 flex w-full md:w-auto">
          {links.map((link) => (
            <NavLink
              key={link.to}
              to={link.to}
              className="flex min-h-11 items-center border-b-4 border-transparent px-3 font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink md:min-h-16"
            >
              {link.label}
            </NavLink>
          ))}
        </nav>
      </div>
    </header>
  )
}

function Footer() {
  return (
    <footer className="bg-deep">
      <div className="page py-6 text-sm text-muted">
        Сайт находится в разработке. Всё содержимое является заглушками. Все данные выдуманы.
      </div>
    </footer>
  )
}

function NotFound() {
  return (
    <div className="page py-16">
      <h1 className="text-5xl">Такой страницы нет</h1>
      <Link to="/" className="button-primary mt-6">
        На главную
      </Link>
    </div>
  )
}
