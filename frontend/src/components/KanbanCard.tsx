import type { Card } from '../api/types'

interface Props {
  card: Card
  dragging: boolean
  onDragStart: (cardId: number) => void
  onDragEnd: () => void
  onDelete: (cardId: number) => void
}

export function KanbanCard({ card, dragging, onDragStart, onDragEnd, onDelete }: Props) {
  return (
    <div
      className={`card${dragging ? ' card--dragging' : ''}`}
      draggable
      data-card-id={card.id}
      onDragStart={(event) => {
        // setData è obbligatorio perché Firefox avvii il trascinamento.
        event.dataTransfer.setData('text/plain', String(card.id))
        event.dataTransfer.effectAllowed = 'move'
        onDragStart(card.id)
      }}
      onDragEnd={onDragEnd}
    >
      <span className="card__title">{card.title}</span>
      <button
        className="icon-button"
        aria-label={`Elimina la card ${card.title}`}
        onClick={() => onDelete(card.id)}
      >
        ×
      </button>
    </div>
  )
}
