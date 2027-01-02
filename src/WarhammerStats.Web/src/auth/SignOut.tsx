import { useEffect, useState } from 'react'
import { Navigate } from 'react-router'
import { signOut } from './session'

export function SignOut() {
  const [isDone, setIsDone] = useState(false)

  useEffect(() => {
    const finish = () => setIsDone(true)
    signOut().then(finish, finish)
  }, [])

  return isDone ? <Navigate to="/" replace /> : null
}
