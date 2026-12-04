import axios from 'axios'

export const TOKEN_KEY = 'kanban_token'
export const EMAIL_KEY = 'kanban_email'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL ?? 'http://localhost:5299',
})

// Aggiunge il token JWT a ogni richiesta.
api.interceptors.request.use((config) => {
  const token = localStorage.getItem(TOKEN_KEY)
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

// Se il token è scaduto o non valido (401 su una rotta protetta) si torna al login.
api.interceptors.response.use(
  (response) => response,
  (error: unknown) => {
    if (
      axios.isAxiosError(error) &&
      error.response?.status === 401 &&
      !error.config?.url?.startsWith('/api/auth')
    ) {
      localStorage.removeItem(TOKEN_KEY)
      localStorage.removeItem(EMAIL_KEY)
      window.location.href = '/login'
    }
    return Promise.reject(error)
  },
)

// Trasforma un errore di rete o dell'API in un messaggio leggibile.
export function errorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    if (!error.response) return 'Impossibile contattare il server.'
    const data: unknown = error.response.data
    if (typeof data === 'string' && data) return data
    if (data && typeof data === 'object' && 'title' in data) {
      return String((data as { title: unknown }).title)
    }
  }
  return 'Si è verificato un errore.'
}
