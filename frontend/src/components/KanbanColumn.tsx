import { useRef, useState } from 'react'
import type { Column } from '../api/types'
import { AddForm } from './AddForm'
import { KanbanCard } from './KanbanCard'

interface Props {
  column: Column
  draggingId: number | null
  onDragStartCard: (cardId: number) => void
  onDragEndCard: () => void
  onDropCard: (columnId: number, index: number) => void
  onAddCard: (columnId: number, title: string) => void
  onDeleteCard: (cardId: number) => void
  onDeleteColumn: (columnId: number) => void
}

// Calcola in che posizione inserire la card: conta quante card (escluse quella
// trascinata) hanno il centro sopra il puntatore del mouse.
function dropIndex(container: HTMLElement, clientY: number, draggedId: number): number {
  const cards = Array.from(container.querySelectorAll<HTMLElement>('[data-card-id]')).filter(
    (element) => Number(element.dataset.cardId) !== draggedId,
  )

  let index = 0
  for (const element of cards) {
    const rect = element.getBoundingClientRect()
    if (clientY > rect.top + rect.height / 2) index++
  }
  return index
}

export function KanbanColumn({
  column,
  draggingId,
  onDragStartCard,
  onDragEndCard,
  onDropCard,
  onAddCard,
  onDeleteCard,
  onDeleteColumn,
}: Props) {
  const listRef = useRef<HTMLDivElement>(null)
  const [isOver, setIsOver] = useState(false)

  return (
    <section
      className={`column${isOver ? ' column--over' : ''}`}
      onDragOver={(event) => {
        if (draggingId === null) return
        event.preventDefault() // senza questo il browser non permette il drop
        event.dataTransfer.dropEffect = 'move'
        setIsOver(true)
      }}
      onDragLeave={(event) => {
        if (!event.currentTarget.contains(event.relatedTarget as Node | null)) {
          setIsOver(false)
        }
      }}
      onDrop={(event) => {
        event.preventDefault()
        setIsOver(false)
        if (draggingId === null || !listRef.current) return
        onDropCard(column.id, dropIndex(listRef.current, event.clientY, draggingId))
      }}
    >
      <header className="column__header">
        <h2>{column.title}</h2>
        <span className="column__count">{column.cards.length}</span>
        <button
          className="icon-button"
          aria-label={`Elimina la colonna ${column.title}`}
          onClick={() => onDeleteColumn(column.id)}
        >
          ×
        </button>
      </header>

      <div className="column__cards" ref={listRef}>
        {column.cards.map((card) => (
          <KanbanCard
            key={card.id}
            card={card}
            dragging={card.id === draggingId}
            onDragStart={onDragStartCard}
            onDragEnd={onDragEndCard}
            onDelete={onDeleteCard}
          />
        ))}
      </div>

      <AddForm
        placeholder="Nuova card"
        buttonLabel="Aggiungi"
        onSubmit={(title) => onAddCard(column.id, title)}
      />
    </section>
  )
}
