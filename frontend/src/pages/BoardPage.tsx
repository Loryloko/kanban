import { useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import type { BoardDetail } from '../api/types'
import { errorMessage } from '../api/client'
import {
  createCard,
  createColumn,
  deleteCard,
  deleteColumn,
  getBoard,
  moveCard,
} from '../api/endpoints'
import { AddForm } from '../components/AddForm'
import { KanbanColumn } from '../components/KanbanColumn'
import { moveCardInBoard } from '../utils/moveCard'
import { useBoardRealtime } from '../hooks/useBoardRealtime'

interface MoveVariables {
  cardId: number
  columnId: number
  position: number
}

export function BoardPage() {
  const { id } = useParams()
  const boardId = Number(id)
  useBoardRealtime(boardId)
  const queryClient = useQueryClient()
  const queryKey = ['board', boardId]

  const [draggingId, setDraggingId] = useState<number | null>(null)
  const [message, setMessage] = useState('')

  const { data: board, isLoading } = useQuery({
    queryKey,
    queryFn: () => getBoard(boardId),
  })

  const refresh = () => queryClient.invalidateQueries({ queryKey })
  const onError = (error: unknown) => setMessage(errorMessage(error))

  const addColumn = useMutation({
    mutationFn: (title: string) => createColumn(boardId, title),
    onSuccess: refresh,
    onError,
  })

  const removeColumn = useMutation({
    mutationFn: (columnId: number) => deleteColumn(boardId, columnId),
    onSuccess: refresh,
    onError,
  })

  const addCard = useMutation({
    mutationFn: ({ columnId, title }: { columnId: number; title: string }) =>
      createCard(columnId, title),
    onSuccess: refresh,
    onError,
  })

  const removeCard = useMutation({
    mutationFn: deleteCard,
    onSuccess: refresh,
    onError,
  })

  // Spostamento "ottimistico": la card si sposta subito a schermo, senza aspettare
  // il server. Se la richiesta fallisce si torna allo stato precedente.
  const move = useMutation({
    mutationFn: (vars: MoveVariables) => moveCard(vars.cardId, vars.columnId, vars.position),
    onMutate: async (vars) => {
      await queryClient.cancelQueries({ queryKey })
      const previous = queryClient.getQueryData<BoardDetail>(queryKey)
      if (previous) {
        queryClient.setQueryData(queryKey, moveCardInBoard(previous, vars.cardId, vars.columnId, vars.position))
      }
      return { previous }
    },
    onError: (error, _vars, context) => {
      if (context?.previous) queryClient.setQueryData(queryKey, context.previous)
      onError(error)
    },
    onSettled: refresh,
  })

  const handleDeleteColumn = (columnId: number) => {
    if (window.confirm('Eliminare la colonna e tutte le sue card?')) {
      removeColumn.mutate(columnId)
    }
  }

  const handleDropCard = (columnId: number, index: number) => {
    if (draggingId === null) return
    setMessage('')
    move.mutate({ cardId: draggingId, columnId, position: index })
    setDraggingId(null)
  }

  if (isLoading) return <p>Caricamento…</p>

  if (!board) {
    return (
      <p className="error">
        Board non trovata. <Link to="/">Torna alle tue board</Link>
      </p>
    )
  }

  return (
    <div>
      <div className="board-header">
        <Link to="/">← Board</Link>
        <h1>{board.name}</h1>
      </div>

      {message && <p className="error">{message}</p>}

      <div className="board">
        {board.columns.map((column) => (
          <KanbanColumn
            key={column.id}
            column={column}
            draggingId={draggingId}
            onDragStartCard={setDraggingId}
            onDragEndCard={() => setDraggingId(null)}
            onDropCard={handleDropCard}
            onAddCard={(columnId, title) => addCard.mutate({ columnId, title })}
            onDeleteCard={(cardId) => removeCard.mutate(cardId)}
            onDeleteColumn={handleDeleteColumn}
          />
        ))}

        <div className="column column--new">
          <AddForm
            placeholder="Nuova colonna"
            buttonLabel="Aggiungi"
            onSubmit={(title) => addColumn.mutate(title)}
            disabled={addColumn.isPending}
          />
        </div>
      </div>
    </div>
  )
}
