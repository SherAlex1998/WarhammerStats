import { type ReactNode, useEffect, useRef } from 'react'
import { Link, useSearchParams } from 'react-router'

// The page number lives in the address: "?page=2". A wrong number opens the nearest page.
export function usePage(pageCount: number) {
  const [params] = useSearchParams()
  const requestedPage = params.get('page')
  const page = Math.min(Math.max(Math.trunc(Number(requestedPage)) || 1, 1), pageCount)
  return { page, startOfList: useStartOfList(requestedPage) }
}

// Turning a page leads to the top of the list. The address without a page number leads to the top of the site.
function useStartOfList(requestedPage: string | null) {
  const start = useRef<HTMLHeadingElement>(null)
  const shownPage = useRef(requestedPage)

  useEffect(() => {
    if (shownPage.current === requestedPage) return
    shownPage.current = requestedPage
    if (requestedPage) {
      start.current?.focus({ preventScroll: true })
      start.current?.scrollIntoView()
    } else {
      window.scrollTo(0, 0)
    }
  }, [requestedPage])

  return start
}

type PagerProps = {
  label: string
  page: number
  pageCount: number
}

export function Pager({ label, page, pageCount }: PagerProps) {
  const [params] = useSearchParams()
  if (pageCount <= 1) return null

  const numbers = Array.from({ length: pageCount }, (_, index) => index + 1).filter(
    (number) => number === 1 || number === pageCount || Math.abs(number - page) <= 1,
  )

  // Other parameters stay in the address, so turning a page keeps the period and the search.
  function addressOf(number: number): string {
    const next = new URLSearchParams(params)
    next.set('page', String(number))
    return `?${next}`
  }

  return (
    <nav aria-label={label} className="mt-12 flex items-center justify-center md:mt-14 md:gap-1">
      <PageStep to={addressOf(page - 1)} isAvailable={page > 1}>
        <Chevron path="M10 3 5 8l5 5" />
        <span className="max-md:sr-only">Новее</span>
      </PageStep>
      {numbers.map((number, index) => (
        <span key={number} className="flex items-center">
          {number - (numbers[index - 1] ?? 0) > 1 && <span className="w-4 text-center text-muted">…</span>}
          <Link
            to={addressOf(number)}
            aria-label={`Страница ${number}`}
            aria-current={number === page ? 'page' : undefined}
            className="choice flex size-10 min-h-0 items-center justify-center border-transparent px-0"
          >
            {number}
          </Link>
        </span>
      ))}
      <PageStep to={addressOf(page + 1)} isAvailable={page < pageCount}>
        <span className="max-md:sr-only">Старее</span>
        <Chevron path="m6 3 5 5-5 5" />
      </PageStep>
    </nav>
  )
}

function PageStep({ to, isAvailable, children }: { to: string; isAvailable: boolean; children: ReactNode }) {
  return (
    <Link
      to={to}
      className={`flex h-10 min-w-10 items-center justify-center gap-1.5 text-muted hover:text-ink md:px-3 ${isAvailable ? '' : 'invisible'}`}
    >
      {children}
    </Link>
  )
}

function Chevron({ path }: { path: string }) {
  return (
    <svg viewBox="0 0 16 16" className="size-4" fill="none" stroke="currentColor" strokeWidth="1.75" aria-hidden="true">
      <path d={path} />
    </svg>
  )
}
