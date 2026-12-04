import { useState, type FormEvent } from 'react'
import { Navigate } from 'react-router-dom'
import { useMutation } from '@tanstack/react-query'
import { errorMessage } from '../api/client'
import { login, register } from '../api/endpoints'
import { useAuth } from '../auth/useAuth'

export function LoginPage() {
  const { token, signIn } = useAuth()
  const [mode, setMode] = useState<'login' | 'register'>('login')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')

  const mutation = useMutation({
    mutationFn: () => (mode === 'login' ? login(email, password) : register(email, password)),
    onSuccess: (data) => signIn(data.token, data.email),
  })

  // Con il login fatto si passa alla lista delle board.
  if (token) return <Navigate to="/" replace />

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    mutation.mutate()
  }

  const isLogin = mode === 'login'

  return (
    <div className="auth">
      <form className="auth__card" onSubmit={handleSubmit}>
        <h1>{isLogin ? 'Accedi' : 'Crea un account'}</h1>

        <label>
          Email
          <input
            type="email"
            value={email}
            onChange={(event) => setEmail(event.target.value)}
            autoComplete="email"
            required
          />
        </label>

        <label>
          Password
          <input
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            autoComplete={isLogin ? 'current-password' : 'new-password'}
            minLength={isLogin ? undefined : 8}
            required
          />
        </label>

        {mutation.isError && <p className="error">{errorMessage(mutation.error)}</p>}

        <button className="button" type="submit" disabled={mutation.isPending}>
          {mutation.isPending ? 'Attendi…' : isLogin ? 'Accedi' : 'Registrati'}
        </button>

        <button
          type="button"
          className="link-button"
          onClick={() => {
            setMode(isLogin ? 'register' : 'login')
            mutation.reset()
          }}
        >
          {isLogin ? 'Non hai un account? Registrati' : 'Hai già un account? Accedi'}
        </button>
      </form>
    </div>
  )
}
