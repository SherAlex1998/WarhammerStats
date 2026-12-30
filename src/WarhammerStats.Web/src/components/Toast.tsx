import { useEffect, useState } from 'react'

export function useToast() {
  const [message, setMessage] = useState('')

  useEffect(() => {
    if (!message) return
    const timer = setTimeout(() => setMessage(''), 6000)
    return () => clearTimeout(timer)
  }, [message])

  return [message, setMessage] as const
}

export function Toast({ message }: { message: string }) {
  return (
    <div role="status" className="pointer-events-none fixed inset-x-4 bottom-4 z-30 flex justify-center">
      {message && <p className="bg-accent px-5 py-3 font-medium text-deep">{message}</p>}
    </div>
  )
}
