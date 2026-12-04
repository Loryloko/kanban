import { Link } from 'react-router-dom'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { errorMessage } from '../api/client'
import { createBoard, deleteBoard, getBoards } from '../api/endpoints'
import { AddForm } from '../components/AddForm'

export function BoardsPage() {
  const queryClient = useQueryClient()
  const { data: boards, isLoading, error } = useQuery({ queryKey: ['boards'], queryFn: getBoards })

  const refresh = () => queryClient.invalidateQueries({ queryKey: ['boards'] })
  const create = useMutation({ mutationFn: createBoard, onSuccess: refresh })
  const remove = useMutation({ mutationFn: deleteBoard, onSuccess: refresh })

  const handleDelete = (id: number, name: string) => {
    if (window.confirm(`Eliminare la board "${name}" con tutte le sue colonne e card?`)) {
      remove.mutate(id)
    }
  }

  return (
    <div>
      <h1>Le tue board</h1>

      <AddForm
        placeholder="Nome della nuova board"
        buttonLabel="Crea board"
        onSubmit={(name) => create.mutate(name)}
        disabled={create.isPending}
      />

      {(error || create.isError || remove.isError) && (
        <p className="error">{errorMessage(error ?? create.error ?? remove.error)}</p>
      )}

      {isLoading && <p>Caricamento…</p>}

      {boards && boards.length === 0 && <p className="muted">Non hai ancora nessuna board: creane una.</p>}

      <ul className="board-list">
        {boards?.map((board) => (
          <li key={board.id} className="board-list__item">
            <Link to={`/boards/${board.id}`}>{board.name}</Link>
            <button
              className="icon-button"
              aria-label={`Elimina la board ${board.name}`}
              onClick={() => handleDelete(board.id, board.name)}
            >
              ×
            </button>
          </li>
        ))}
      </ul>
    </div>
  )
}
