import { useState, type ReactNode } from 'react'
import { useQueryClient } from '@tanstack/react-query'
import { EMAIL_KEY, TOKEN_KEY } from '../api/client'
import { AuthContext } from './AuthContext'

export function AuthProvider({ children }: { children: ReactNode }) {
  const queryClient = useQueryClient()
  const [token, setToken] = useState<string | null>(() => localStorage.getItem(TOKEN_KEY))
  const [email, setEmail] = useState<string | null>(() => localStorage.getItem(EMAIL_KEY))

  const signIn = (newToken: string, newEmail: string) => {
    localStorage.setItem(TOKEN_KEY, newToken)
    localStorage.setItem(EMAIL_KEY, newEmail)
    setToken(newToken)
    setEmail(newEmail)
  }

  const signOut = () => {
    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(EMAIL_KEY)
    setToken(null)
    setEmail(null)
    queryClient.clear() // svuota la cache: i dati di un utente non restano all'altro
  }

  return <AuthContext.Provider value={{ token, email, signIn, signOut }}>{children}</AuthContext.Provider>
}
