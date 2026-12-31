import { useEffect } from 'react'
import { Link, Route, Routes, useLocation } from 'react-router'
import { AdminPage } from './admin/AdminPage'
import { adminSections } from './admin/sections'
import { RequirePermission } from './auth/RequirePermission'
import { SignOut } from './auth/SignOut'
import { GameList } from './components/GameList'
import { Header } from './components/Header'
import { PageBoundary } from './components/PageBoundary'
import { StatsSummary } from './components/StatsSummary'
import { AccountPage } from './pages/AccountPage'
import { BookingPage } from './pages/BookingPage'
import { HomePage } from './pages/HomePage'
import { LoginPage } from './pages/LoginPage'
import { PlayerPage } from './pages/PlayerPage'
import { StatsPage } from './pages/StatsPage'

export function App() {
  const { pathname } = useLocation()
  useEffect(() => {
    window.scrollTo(0, 0)
  }, [pathname])

  return (
    <div className="flex min-h-dvh flex-col">
      <Header />
      <main className="flex-1">
        <PageBoundary>
          <Routes>
            <Route path="/" element={<HomePage />} />
            <Route element={<RequirePermission permission="book" />}>
              <Route path="/booking" element={<BookingPage />} />
            </Route>
            <Route path="/stats" element={<StatsPage />}>
              <Route index element={<StatsSummary />} />
              <Route path="games" element={<GameList />} />
            </Route>
            <Route path="/login" element={<LoginPage />} />
            <Route path="/logout" element={<SignOut />} />
            <Route element={<RequirePermission />}>
              <Route path="/players/:id" element={<PlayerPage />} />
              <Route path="/profile" element={<AccountPage />} />
              <Route path="/admin" element={<AdminPage />}>
                {adminSections.map(({ path, permission, Page }) => (
                  <Route key={path} element={<RequirePermission permission={permission} />}>
                    <Route path={path} element={<Page />} />
                  </Route>
                ))}
              </Route>
            </Route>
            <Route path="*" element={<NotFound />} />
          </Routes>
        </PageBoundary>
      </main>
      <Footer />
    </div>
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
