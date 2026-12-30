import { Link } from 'react-router'
import { news } from '../api/mock'
import logo from '../assets/logo.svg'
import { EventText } from '../components/EventText'
import { NewsFeed } from '../components/NewsFeed'
import { dayAndMonth, weekday } from '../lib/dates'
import { useUpcomingDays } from '../store'

export function HomePage() {
  const days = useUpcomingDays()
  const [nextDay] = days
  const bookingDay = days.find((day) => day.isBookingOpen)

  return (
    <>
      <title>Warhammer Tashkent</title>
      <section className="bg-deep">
        <div className="page grid items-center gap-x-16 gap-y-6 py-8 md:grid-cols-[minmax(0,3fr)_minmax(0,2fr)] md:py-16">
          <img src={logo} alt="Логотип клуба" className="size-40 md:order-last md:size-full md:max-w-104 md:justify-self-end" />
          <div>
            <h1 className="text-[min(3rem,12.5vw)] lg:text-7xl xl:text-[5.5rem]">
              {nextDay ? 'Ближайший игродень:' : 'Игродней пока нет'}
              {nextDay && (
                <span className="block first-letter:uppercase">
                  {weekday(nextDay.date)}, {dayAndMonth(nextDay.date)}
                </span>
              )}
            </h1>
            {nextDay && <EventText day={nextDay} className="mt-6 max-w-xl" />}
            <Link to={`/booking${bookingDay ? `?date=${bookingDay.date}` : ''}`} className="button-primary mt-8 px-7 text-lg">
              Записаться на игру
            </Link>
          </div>
        </div>
      </section>

      <div className="bg-raised">
        <NewsFeed posts={news} />
      </div>
    </>
  )
}
