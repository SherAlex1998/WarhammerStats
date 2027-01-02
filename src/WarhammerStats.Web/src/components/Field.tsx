import type { ReactNode } from 'react'

type FieldProps = {
  label: string
  id: string
  // Adds an asterisk. The input itself needs "required" too: a screen reader says it instead of the asterisk.
  isRequired?: boolean
  children: ReactNode
}

export function Field({ label, id, isRequired = false, children }: FieldProps) {
  return (
    <div className="min-w-0">
      <label htmlFor={id} className="mb-1.5 block text-sm text-muted">
        {label}
        {isRequired && (
          <span aria-hidden="true" className="ml-1 text-accent">
            *
          </span>
        )}
      </label>
      {children}
    </div>
  )
}
