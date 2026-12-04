import { api } from './client'
import type { AuthResponse, BoardDetail, BoardSummary } from './types'

// --- Autenticazione ---
export const login = (email: string, password: string) =>
  api.post<AuthResponse>('/api/auth/login', { email, password }).then((r) => r.data)

export const register = (email: string, password: string) =>
  api.post<AuthResponse>('/api/auth/register', { email, password }).then((r) => r.data)

// --- Board ---
export const getBoards = () => api.get<BoardSummary[]>('/api/boards').then((r) => r.data)

export const getBoard = (id: number) =>
  api.get<BoardDetail>(`/api/boards/${id}`).then((r) => r.data)

export const createBoard = (name: string) =>
  api.post<BoardSummary>('/api/boards', { name }).then((r) => r.data)

export const deleteBoard = (id: number) => api.delete(`/api/boards/${id}`)

// --- Colonne ---
export const createColumn = (boardId: number, title: string) =>
  api.post(`/api/boards/${boardId}/columns`, { title })

export const deleteColumn = (boardId: number, columnId: number) =>
  api.delete(`/api/boards/${boardId}/columns/${columnId}`)

// --- Card ---
export const createCard = (columnId: number, title: string) =>
  api.post(`/api/columns/${columnId}/cards`, { title, description: null, dueDate: null })

export const deleteCard = (cardId: number) => api.delete(`/api/cards/${cardId}`)

export const moveCard = (cardId: number, columnId: number, position: number) =>
  api.put(`/api/cards/${cardId}/move`, { columnId, position })
