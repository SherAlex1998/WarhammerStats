import { NavLink } from 'react-router'

export type Tab = { to: string; label: string; count?: number }

export function Tabs({ label, tabs }: { label: string; tabs: Tab[] }) {
  return (
    <nav aria-label={label} className="mt-6 flex flex-wrap border-b-4 border-accent">
      {tabs.map((tab) => (
        <NavLink
          key={tab.to}
          end
          to={tab.to}
          className="flex min-h-12 items-center border-b-4 border-transparent px-2 text-sm font-medium text-muted hover:text-ink aria-[current=page]:border-accent aria-[current=page]:text-ink min-[23rem]:text-base sm:px-4 sm:text-lg"
        >
          {tab.label}
          {tab.count ? <span className="ml-2 text-sm text-accent tabular-nums">{tab.count}</span> : null}
        </NavLink>
      ))}
    </nav>
  )
}
