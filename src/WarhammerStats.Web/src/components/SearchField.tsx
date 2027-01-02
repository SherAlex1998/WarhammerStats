import { useEffect, useRef, useState } from 'react'
import { useSearchParams } from 'react-router'

const TYPING_PAUSE_MS = 300

type SearchFieldProps = {
  query: string
  label: string
  placeholder: string
  onSearch: (text: string) => void
}

// The query lives in the address, so a link and the "back" button keep it.
export function useSearch() {
  const [params, setParams] = useSearchParams()

  function search(text: string) {
    const next = new URLSearchParams(params)
    if (text) next.set('q', text)
    else next.delete('q')
    next.delete('page')
    setParams(next, { replace: true })
  }

  return { query: params.get('q') ?? '', search }
}

// The server searches, so a request goes out only after a pause in typing. The field keeps its own text meanwhile.
export function SearchField({ query, label, placeholder, onSearch }: SearchFieldProps) {
  const [text, setText] = useState(query)
  const sentQuery = useRef(query)
  const timer = useRef<number>(undefined)

  // The "back" button and the tabs change the query without touching the field.
  useEffect(() => {
    if (query === sentQuery.current) return
    sentQuery.current = query
    setText(query)
  }, [query])

  useEffect(() => () => clearTimeout(timer.current), [])

  function change(next: string) {
    setText(next)
    clearTimeout(timer.current)
    timer.current = setTimeout(() => {
      sentQuery.current = next
      onSearch(next)
    }, TYPING_PAUSE_MS)
  }

  return (
    <input
      type="search"
      value={text}
      onChange={(event) => change(event.target.value)}
      maxLength={100}
      aria-label={label}
      placeholder={placeholder}
      className="field sm:max-w-80"
    />
  )
}
