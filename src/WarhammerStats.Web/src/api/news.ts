import { queryOptions } from '@tanstack/react-query'
import { describeError, getJson, sendJson } from './client'
import type { GetApiNewsResponse, NewsPostRequest, NewsPostResponse } from './generated'
import { imageRefusals, sendImage } from './images'
import { queryClient } from './queryClient'

export function newsQuery(page: number, pageSize: number) {
  return queryOptions({
    queryKey: ['news', page, pageSize],
    queryFn: () => getJson<GetApiNewsResponse>(`/api/news?page=${page}&pageSize=${pageSize}`),
  })
}

async function changeNews<T>(request: Promise<T>): Promise<T> {
  try {
    return await request
  } finally {
    await queryClient.invalidateQueries({ queryKey: ['news'] })
  }
}

export function addNewsPost(post: NewsPostRequest) {
  return changeNews(sendJson<NewsPostResponse>('POST', '/api/news', post))
}

export function updateNewsPost(id: number, post: NewsPostRequest) {
  return changeNews(sendJson<void>('PUT', `/api/news/${id}`, post))
}

export function deleteNewsPost(id: number) {
  return changeNews(sendJson<void>('DELETE', `/api/news/${id}`))
}

export function changeNewsImage(id: number, image: File) {
  return changeNews(sendImage(`/api/news/${id}/image`, image))
}

export function removeNewsImage(id: number) {
  return changeNews(sendJson<void>('DELETE', `/api/news/${id}/image`))
}

// The codes come from SaveNewsOutcome.cs.
const refusals: Record<string, string> = {
  PostNotFound: 'Этой новости больше нет.',
  ...imageRefusals,
}

export function describeNewsRefusal(error: unknown): string {
  return describeError(error, refusals)
}
