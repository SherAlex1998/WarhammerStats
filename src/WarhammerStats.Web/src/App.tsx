import { useEffect, type ReactNode } from 'react'
import { Link, NavLink, Route, Routes, useLocation } from 'react-router'
import { RequirePermission } from './auth/RequirePermission'
import { can } from './auth/roles'
import { useAccount } from './auth/session'
import { SignOut } from './auth/SignOut'
import { GameList } from './components/GameList'
import { MyProfile } from './components/MyProfile'
import { PlayerRoles } from './components/PlayerRoles'
import { StatsSummary } from './components/StatsSummary'
import { AccountPage } from './pages/AccountPage'
import { BookingPage } from './pages/BookingPage'
import { HomePage } from './pages/HomePage'
import { LoginPage } from './pages/LoginPage'
import { StatsPage } from './pages/StatsPage'

const CLUB_NAME = 'Warhammer Tashkent'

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
            <Route path="/profile" element={<AccountPage />}>
              <Route index element={<MyProfile />} />
              <Route element={<RequirePermission permission="manageRoles" />}>
                <Route path="players" element={<PlayerRoles />} />
              </Route>
            </Route>
          </Route>
          <Route path="*" element={<NotFound />} />
        </Routes>
      </main>
      <Footer />
    </div>
  )
}

function Header() {
  const account = useAccount()

  return (
    <header className="sticky top-0 z-20 border-b-4 border-accent bg-deep">
      <div className="page flex flex-wrap items-center justify-between gap-x-6">
        <Link to="/" className="flex min-h-12 items-center font-display text-2xl font-extrabold md:min-h-16">
          {CLUB_NAME}
        </Link>
        <nav aria-label="Разделы сайта" className="-mx-2 flex w-full min-[24rem]:-mx-3 md:w-auto">
          <HeaderLink to="/">Главная</HeaderLink>
          {can(account, 'book') && <HeaderLink to="/booking">Запись</HeaderLink>}
          <HeaderLink to="/stats">Статистика</HeaderLink>
          {account ? (
            <HeaderLink to="/profile">Профиль</HeaderLink>
          ) : (
            <HeaderLink to="/login">
              Войти<span className="max-sm:hidden">&nbsp;/ Зарегистрироваться</span>
            </HeaderLink>
          )}
        </nav>
      </div>
    </header>
  )
}

function HeaderLink({ to, children }: { to: string; children: ReactNode }) {
  return (
    <NavLink
      to={to}
      className="flex min-h-11 items-center border-b-4 border-transparent px-2 text-sm font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink min-[22.5rem]:text-base min-[24rem]:px-3 md:min-h-16"
    >
      {children}
    </NavLink>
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
