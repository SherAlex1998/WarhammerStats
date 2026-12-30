import { useEffect } from 'react'
import { Navigate } from 'react-router'
import { signOut } from './session'

export function SignOut() {
  useEffect(signOut, [])
  return <Navigate to="/" replace />
}
