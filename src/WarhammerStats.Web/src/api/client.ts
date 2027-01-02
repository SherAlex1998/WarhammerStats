export class ApiError extends Error {
  readonly status: number
  // The code of the refusal, when the API gives one.
  readonly reason: string

  constructor(message: string, status: number, reason: string) {
    super(message)
    this.status = status
    this.reason = reason
  }
}

async function readReason(response: Response): Promise<string> {
  try {
    const problem = await response.json()
    return problem.title ?? ''
  } catch {
    return ''
  }
}

async function send<T>(method: string, url: string, content: RequestInit = {}): Promise<T> {
  const response = await fetch(url, { method, ...content })
  if (!response.ok) throw new ApiError(`${method} ${url}: ${response.status}`, response.status, await readReason(response))
  // An empty answer comes as null. Where it can happen, the type of the caller says so.
  return response.status === 204 ? (null as T) : response.json()
}

export function getJson<T>(url: string): Promise<T> {
  return send('GET', url)
}

export function sendJson<T>(method: 'POST' | 'PUT' | 'DELETE', url: string, body?: unknown): Promise<T> {
  const content = body === undefined ? {} : { headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }
  return send(method, url, content)
}

export function sendFile<T>(url: string, name: string, file: File): Promise<T> {
  const form = new FormData()
  form.append(name, file)
  return send('PUT', url, { body: form })
}

export function reasonOf(error: unknown): string {
  return error instanceof ApiError ? error.reason : ''
}

export function describeError(error: unknown, texts: Record<string, string>): string {
  return texts[reasonOf(error)] ?? 'Не получилось. Попробуйте ещё раз.'
}
