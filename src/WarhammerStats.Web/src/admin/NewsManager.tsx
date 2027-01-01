import { useMutation, useSuspenseQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { deleteNewsPost, describeNewsRefusal, newsQuery } from '../api/news'
import type { NewsPost } from '../api/types'
import { Pager, useRequestedPage } from '../components/Pager'
import { dateInTashkent, dayMonthYear } from '../lib/dates'
import { NewsEditor } from './NewsEditor'

const POSTS_PER_PAGE = 20

export function NewsManager() {
  const { page: requestedPage, startOfList } = useRequestedPage()
  const { data } = useSuspenseQuery(newsQuery(requestedPage, POSTS_PER_PAGE))
  const [edited, setEdited] = useState<NewsPost | 'new' | null>(null)
  const remove = useMutation({ mutationFn: deleteNewsPost })

  function askToDelete(post: NewsPost) {
    if (confirm(`Удалить новость «${post.title}»? Вернуть её будет нельзя.`)) remove.mutate(post.id)
  }

  return (
    <>
      <title>Новости | Warhammer Tashkent</title>
      <h2 ref={startOfList} tabIndex={-1} className="mt-8 text-3xl">
        Новости
      </h2>
      <p className="mt-1 max-w-3xl text-muted">
        Новость сразу появляется на главной. Ссылки в тексте станут нажимаемыми, так можно добавить альбом с фотографиями.
      </p>
      <button type="button" onClick={() => setEdited('new')} className="button-primary mt-5">
        Написать новость
      </button>
      <p role="alert" className="mt-3 text-accent empty:hidden">
        {remove.isError && describeNewsRefusal(remove.error)}
      </p>

      {data.totalCount === 0 && <p className="mt-8 text-muted">Новостей пока нет.</p>}
      <ul className="mt-6">
        {data.items.map((post) => (
          <li key={post.id} className="flex flex-wrap items-center justify-between gap-x-4 gap-y-3 px-3 py-2.5 odd:bg-raised">
            <div className="min-w-0">
              <p className="font-medium wrap-anywhere">{post.title}</p>
              <p className="text-sm text-muted">
                {dayMonthYear(dateInTashkent(new Date(post.publishedAt)))}
                {post.imageUrl && ', с картинкой'}
              </p>
            </div>
            <div className="grid grid-cols-2 gap-2">
              <button type="button" onClick={() => setEdited(post)} aria-label={`Изменить новость «${post.title}»`} className="button-quiet">
                Изменить
              </button>
              <button
                type="button"
                disabled={remove.isPending}
                onClick={() => askToDelete(post)}
                aria-label={`Удалить новость «${post.title}»`}
                className="button-quiet"
              >
                Удалить
              </button>
            </div>
          </li>
        ))}
      </ul>
      <Pager label="Страницы новостей" page={data.page} pageCount={data.totalPages} />
      {edited && <NewsEditor post={edited === 'new' ? null : edited} onClose={() => setEdited(null)} />}
    </>
  )
}
