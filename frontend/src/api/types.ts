// Tipi che rispecchiano i DTO dell'API C# (il JSON usa il camelCase).

export interface Card {
  id: number
  title: string
  description: string | null
  dueDate: string | null
  position: number
}

export interface Column {
  id: number
  title: string
  position: number
  cards: Card[]
}

export interface BoardSummary {
  id: number
  name: string
}

export interface BoardDetail {
  id: number
  name: string
  columns: Column[]
}

export interface AuthResponse {
  token: string
  email: string
}
