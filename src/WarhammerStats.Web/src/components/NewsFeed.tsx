import { useSuspenseQuery } from '@tanstack/react-query'
import { newsQuery } from '../api/news'
import type { NewsPost } from '../api/types'
import { dateInTashkent, dayMonthYear } from '../lib/dates'
import { Pager, useRequestedPage } from './Pager'
import { TextWithLinks } from './TextWithLinks'

const POSTS_PER_PAGE = 5

export function NewsFeed() {
  const { page: requestedPage, startOfList } = useRequestedPage()
  const { data } = useSuspenseQuery(newsQuery(requestedPage, POSTS_PER_PAGE))

  return (
    <section className="page py-12 md:py-16">
      <h2 ref={startOfList} tabIndex={-1} className="scroll-mt-12 text-4xl md:text-5xl">
        Новости клуба
      </h2>
      {data.totalCount === 0 && <p className="mt-4 text-muted">Новостей пока нет.</p>}
      <div className="mt-5 grid gap-y-12 border-t-4 border-accent pt-6 md:gap-y-14 md:pt-8">
        {data.items.map((post) => (
          <PostPreview key={post.id} post={post} />
        ))}
      </div>
      <Pager label="Страницы новостей" page={data.page} pageCount={data.totalPages} />
    </section>
  )
}

function PostPreview({ post }: { post: NewsPost }) {
  const date = dateInTashkent(new Date(post.publishedAt))
  return (
    <article className="grid gap-x-12 gap-y-4 md:grid-cols-[minmax(0,1fr)_20rem]">
      {post.imageUrl && <img src={post.imageUrl} alt="" loading="lazy" className="aspect-3/2 w-full object-cover md:order-last" />}
      <div>
        <time dateTime={date} className="block text-sm text-muted">
          {dayMonthYear(date)}
        </time>
        <h3 className="mt-2 text-3xl wrap-anywhere md:text-4xl">{post.title}</h3>
        <p className="mt-3 max-w-prose wrap-anywhere whitespace-pre-line md:text-lg">
          <TextWithLinks text={post.text} />
        </p>
      </div>
    </article>
  )
}
