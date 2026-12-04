import { describe, expect, it } from 'vitest'
import type { BoardDetail } from '../api/types'
import { moveCardInBoard } from './moveCard'

const card = (id: number, position: number) => ({
  id,
  title: `Card ${id}`,
  description: null,
  dueDate: null,
  position,
})

const board: BoardDetail = {
  id: 1,
  name: 'Test',
  columns: [
    { id: 10, title: 'Da fare', position: 0, cards: [card(1, 0), card(2, 1), card(3, 2)] },
    { id: 20, title: 'In corso', position: 1, cards: [card(4, 0)] },
  ],
}

const ids = (b: BoardDetail, columnId: number) =>
  b.columns.find((c) => c.id === columnId)!.cards.map((c) => c.id)

describe('moveCardInBoard', () => {
  it('sposta una card nella stessa colonna', () => {
    const result = moveCardInBoard(board, 1, 10, 2)
    expect(ids(result, 10)).toEqual([2, 3, 1])
  })

  it('sposta una card in un\'altra colonna', () => {
    const result = moveCardInBoard(board, 2, 20, 0)
    expect(ids(result, 10)).toEqual([1, 3])
    expect(ids(result, 20)).toEqual([2, 4])
  })

  it('rinumera le posizioni da 0 in entrambe le colonne', () => {
    const result = moveCardInBoard(board, 2, 20, 0)
    for (const column of result.columns) {
      expect(column.cards.map((c) => c.position)).toEqual(column.cards.map((_, i) => i))
    }
  })

  it('limita la posizione se supera la fine della colonna', () => {
    const result = moveCardInBoard(board, 1, 20, 99)
    expect(ids(result, 20)).toEqual([4, 1])
  })

  it('non modifica la board originale', () => {
    moveCardInBoard(board, 1, 20, 0)
    expect(ids(board, 10)).toEqual([1, 2, 3])
  })

  it('restituisce la stessa board se la card non esiste', () => {
    expect(moveCardInBoard(board, 999, 20, 0)).toBe(board)
  })
})