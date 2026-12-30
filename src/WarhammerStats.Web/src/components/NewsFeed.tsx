import type { NewsPost } from '../api/types'
import { dayAndMonth } from '../lib/dates'
import { Pager, usePage } from './Pager'

const POSTS_PER_PAGE = 5

export function NewsFeed({ posts }: { posts: NewsPost[] }) {
  const pageCount = Math.max(1, Math.ceil(posts.length / POSTS_PER_PAGE))
  const { page, startOfList } = usePage(pageCount)

  return (
    <section className="page py-12 md:py-16">
      <h2 ref={startOfList} tabIndex={-1} className="scroll-mt-12 text-4xl md:text-5xl">
        Новости клуба
      </h2>
      {posts.length === 0 && <p className="mt-4 text-muted">Новостей пока нет.</p>}
      <div className="mt-5 grid gap-y-12 border-t-4 border-accent pt-6 md:gap-y-14 md:pt-8">
        {posts.slice((page - 1) * POSTS_PER_PAGE, page * POSTS_PER_PAGE).map((post) => (
          <PostPreview key={post.id} post={post} />
        ))}
      </div>
      <Pager label="Страницы новостей" page={page} pageCount={pageCount} />
    </section>
  )
}

function PostPreview({ post }: { post: NewsPost }) {
  return (
    <article className="grid gap-x-12 gap-y-4 md:grid-cols-[minmax(0,1fr)_20rem]">
      {post.image && (
        <img src={post.image.url} alt={post.image.alt} loading="lazy" className="aspect-3/2 w-full object-cover md:order-last" />
      )}
      <div>
        <time dateTime={post.date} className="block text-sm text-muted">
          {dayAndMonth(post.date)}
        </time>
        <h3 className="mt-2 text-3xl md:text-4xl">{post.title}</h3>
        <p className="mt-3 max-w-prose md:text-lg">{post.text}</p>
      </div>
    </article>
  )
}
