import { Link } from 'react-router'
import { news, upcomingDays } from '../api/mock'
import logo from '../assets/logo.svg'
import { NewsFeed } from '../components/NewsFeed'
import { dayAndMonth, weekday } from '../lib/dates'

export function HomePage() {
  const nextDay = upcomingDays[0]!

  return (
    <>
      <title>Warhammer Tashkent</title>
      <section className="bg-deep">
        <div className="page grid items-center gap-x-16 gap-y-6 py-8 md:grid-cols-[minmax(0,3fr)_minmax(0,2fr)] md:py-16">
          <img src={logo} alt="Логотип клуба" className="size-40 md:order-last md:size-full md:max-w-104 md:justify-self-end" />
          <div>
            <h1 className="text-[min(3rem,12.5vw)] lg:text-7xl xl:text-[5.5rem]">
              Ближайший игродень:{' '}
              <span className="block first-letter:uppercase">
                {weekday(nextDay)}, {dayAndMonth(nextDay)}
              </span>
            </h1>
            <Link to={`/booking?date=${nextDay}`} className="button-primary mt-8 px-7 text-lg">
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
