import type { BoardDetail } from '../api/types'

// Sposta una card in una colonna e in una posizione, restituendo una nuova board.
// Funzione pura: non modifica l'oggetto ricevuto. Rispecchia la logica del backend
// (PUT /api/cards/{id}/move): `targetPosition` è l'indice nella colonna di destinazione
// calcolato SENZA contare la card spostata, e le posizioni vengono rinumerate da 0.
export function moveCardInBoard(
  board: BoardDetail,
  cardId: number,
  targetColumnId: number,
  targetPosition: number,
): BoardDetail {
  const card = board.columns.flatMap((column) => column.cards).find((c) => c.id === cardId)
  if (!card) return board

  return {
    ...board,
    columns: board.columns.map((column) => {
      let cards = column.cards.filter((c) => c.id !== cardId)

      if (column.id === targetColumnId) {
        const index = Math.max(0, Math.min(targetPosition, cards.length))
        cards = [...cards.slice(0, index), card, ...cards.slice(index)]
      }

      return { ...column, cards: cards.map((c, i) => ({ ...c, position: i })) }
    }),
  }
}
