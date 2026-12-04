import { useState, type FormEvent } from 'react'

interface Props {
  placeholder: string
  buttonLabel: string
  onSubmit: (value: string) => void
  disabled?: boolean
}

// Piccolo form con un campo di testo, riusato per board, colonne e card.
export function AddForm({ placeholder, buttonLabel, onSubmit, disabled }: Props) {
  const [value, setValue] = useState('')

  const handleSubmit = (event: FormEvent) => {
    event.preventDefault()
    const trimmed = value.trim()
    if (!trimmed) return
    onSubmit(trimmed)
    setValue('')
  }

  return (
    <form className="add-form" onSubmit={handleSubmit}>
      <input
        value={value}
        onChange={(event) => setValue(event.target.value)}
        placeholder={placeholder}
        aria-label={placeholder}
      />
      <button className="button" type="submit" disabled={disabled}>
        {buttonLabel}
      </button>
    </form>
  )
}
