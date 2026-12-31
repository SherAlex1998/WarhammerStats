export class ApiError extends Error {
  readonly status: number

  constructor(message: string, status: number) {
    super(message)
    this.status = status
  }
}

async function send<T>(method: string, url: string, body?: unknown): Promise<T> {
  const content = body === undefined ? {} : { headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(body) }
  const response = await fetch(url, { method, ...content })
  if (!response.ok) throw new ApiError(`${method} ${url}: ${response.status}`, response.status)
  // An empty answer comes as null. Where it can happen, the type of the caller says so.
  return response.status === 204 ? (null as T) : response.json()
}

export function getJson<T>(url: string): Promise<T> {
  return send('GET', url)
}

export function sendJson<T>(method: 'POST' | 'PUT', url: string, body?: unknown): Promise<T> {
  return send(method, url, body)
}
