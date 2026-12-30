import { type ReactNode, useEffect, useRef } from 'react'
import type { GameDay } from '../api/types'
import { dayAndMonth, weekday } from '../lib/dates'
import { Chevron } from './Chevron'

type DayPickerProps = {
  heading: ReactNode
  days: GameDay[]
  selected: string
  freeTables: (day: string) => number
  onSelect: (day: string) => void
}

export function DayPicker({ heading, days, selected, freeTables, onSelect }: DayPickerProps) {
  const strip = useRef<HTMLDivElement>(null)
  const selectedDay = useRef<HTMLButtonElement>(null)

  // The address can name a day outside the visible part.
  useEffect(() => {
    selectedDay.current?.scrollIntoView({ block: 'nearest', inline: 'nearest' })
  }, [selected])

  function turn(direction: 1 | -1) {
    if (!strip.current) return
    const { scrollLeft, clientWidth, scrollWidth } = strip.current
    const end = scrollWidth - clientWidth

    if (direction === 1 && scrollLeft >= end - 1) strip.current.scrollTo({ left: 0 })
    else if (direction === -1 && scrollLeft <= 1) strip.current.scrollTo({ left: end })
    else strip.current.scrollBy({ left: direction * clientWidth })
  }

  return (
    <>
      <div className="flex flex-wrap items-end justify-between gap-x-6 gap-y-4">
        {heading}
        <div className="flex gap-2">
          <button type="button" aria-label="Предыдущие дни" onClick={() => turn(-1)} className="button-quiet w-11 px-0">
            <Chevron to="left" />
          </button>
          <button type="button" aria-label="Следующие дни" onClick={() => turn(1)} className="button-quiet w-11 px-0">
            <Chevron to="right" />
          </button>
        </div>
      </div>

      {/* The padding leaves room for the focus outline, which a scrolling block would cut off. */}
      <div
        ref={strip}
        role="group"
        aria-label="День игры"
        className="-mx-1 mt-5 flex snap-x snap-mandatory scroll-px-1 gap-2 overflow-x-auto scroll-smooth p-1 [scrollbar-width:none] motion-reduce:scroll-auto"
      >
        {days.map(({ date, title, isBookingOpen }) => (
          <button
            key={date}
            ref={date === selected ? selectedDay : undefined}
            type="button"
            aria-pressed={date === selected}
            onClick={() => onSelect(date)}
            className={`choice flex shrink-0 basis-[44%] snap-start flex-col items-start py-3 text-left sm:basis-[30%] md:basis-[calc((100%-1.5rem)/4)] ${title ? 'border-t-4 border-t-accent pt-[calc(0.75rem-3px)]' : ''}`}
          >
            <span className="block text-sm first-letter:uppercase">{weekday(date)}</span>
            <span className="block font-display text-3xl leading-tight font-extrabold text-ink">{dayAndMonth(date)}</span>
            {title && <span className="line-clamp-2 font-semibold wrap-anywhere text-accent">{title}</span>}
            <span className="block text-sm text-accent">{isBookingOpen ? `Свободно: ${freeTables(date)}` : 'Записи нет'}</span>
          </button>
        ))}
      </div>
    </>
  )
}
