import { createContext } from 'react'

export interface AuthState {
  token: string | null
  email: string | null
  signIn: (token: string, email: string) => void
  signOut: () => void
}

export const AuthContext = createContext<AuthState | null>(null)
