import { useQuery } from '@tanstack/react-query'
import { useEffect, useRef, useState } from 'react'
import { Link, NavLink, useLocation } from 'react-router'
import { adminSections } from '../admin/sections'
import type { Account } from '../api/types'
import { can } from '../auth/roles'
import { accountQuery } from '../auth/session'

const CLUB_NAME = 'Warhammer Tashkent'

// While the account is loading, the menu does not say whether anybody has signed in.
function menuFor(account: Account | null | undefined): { to: string; label: string }[] {
  const common = [{ to: '/', label: 'Главная' }, { to: '/stats', label: 'Статистика' }]
  if (account === undefined) return common

  return [
    { to: '/', label: 'Главная' },
    ...(can(account, 'Book') ? [{ to: '/booking', label: 'Запись' }] : []),
    { to: '/stats', label: 'Статистика' },
    account ? { to: '/profile', label: 'Профиль' } : { to: '/login', label: 'Войти / Зарегистрироваться' },
    ...(adminSections.some(({ permission }) => can(account, permission)) ? [{ to: '/admin', label: 'Административная панель' }] : []),
  ]
}

export function Header() {
  const { data: account, isPending } = useQuery(accountQuery)
  const menu = menuFor(isPending ? undefined : (account ?? null))
  const { pathname } = useLocation()
  const [isOpen, setIsOpen] = useState(false)
  const button = useRef<HTMLButtonElement>(null)

  useEffect(() => setIsOpen(false), [pathname])

  function closeOnEscape(event: { key: string }) {
    if (event.key !== 'Escape' || !isOpen) return
    setIsOpen(false)
    button.current?.focus()
  }

  // Safari on iPhone draws the page under its address bar, above the header. The strip covers it.
  return (
    <header
      onKeyDown={closeOnEscape}
      className="sticky top-0 z-20 border-b-4 border-accent bg-deep before:absolute before:inset-x-0 before:bottom-full before:h-40 before:bg-deep"
    >
      <div className="page flex items-center justify-between gap-x-6">
        <Link to="/" className="flex min-h-14 items-center font-display text-2xl font-extrabold lg:min-h-16">
          {CLUB_NAME}
        </Link>

        <nav aria-label="Разделы сайта" className="-mx-3 flex max-lg:hidden">
          {menu.map(({ to, label }) => (
            <NavLink
              key={to}
              to={to}
              className="flex min-h-16 items-center border-b-4 border-transparent px-3 font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink"
            >
              {label}
            </NavLink>
          ))}
        </nav>

        <button
          ref={button}
          type="button"
          aria-expanded={isOpen}
          aria-controls="menu"
          onClick={() => setIsOpen(!isOpen)}
          className="-mr-3 flex min-h-14 items-center gap-2.5 px-3 font-medium lg:hidden"
        >
          Меню
          <svg viewBox="0 0 20 20" className="size-5" fill="none" stroke="currentColor" strokeWidth="2" aria-hidden="true">
            <path d={isOpen ? 'M4 4l12 12M16 4 4 16' : 'M2 5h16M2 10h16M2 15h16'} />
          </svg>
        </button>
      </div>

      {isOpen && (
        <div className="lg:hidden">
          <div onClick={() => setIsOpen(false)} className="absolute inset-x-0 top-[calc(100%+4px)] h-dvh bg-deep/70" />
          <nav
            id="menu"
            aria-label="Разделы сайта"
            onClick={() => setIsOpen(false)}
            className="absolute inset-x-0 top-[calc(100%+4px)] max-h-[calc(100dvh-4rem)] overflow-y-auto border-b-4 border-accent bg-deep"
          >
            {menu.map(({ to, label }) => (
              <NavLink
                key={to}
                to={to}
                className="page flex min-h-14 items-center border-b border-line text-lg font-medium text-muted last:border-b-0 aria-[current=page]:bg-raised aria-[current=page]:text-ink"
              >
                {label}
              </NavLink>
            ))}
          </nav>
        </div>
      )}
    </header>
  )
}
