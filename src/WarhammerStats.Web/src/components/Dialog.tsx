import { useEffect, useId, useRef, type ReactNode } from 'react'

type DialogProps = {
  title: string
  subtitle: string
  onClose: () => void
  children: ReactNode
}

export function Dialog({ title, subtitle, onClose, children }: DialogProps) {
  const dialog = useRef<HTMLDialogElement>(null)
  const titleId = useId()

  useEffect(() => {
    dialog.current?.showModal()
  }, [])

  return (
    <dialog
      ref={dialog}
      onClose={onClose}
      onClick={(event) => event.target === dialog.current && onClose()}
      aria-labelledby={titleId}
      className="mx-auto mt-auto mb-0 max-h-[92dvh] w-full max-w-lg overflow-y-auto bg-ground text-ink backdrop:bg-deep/80 sm:mb-auto"
    >
      <div className="flex items-start justify-between gap-4 bg-raised px-5 py-4 sm:px-6">
        <div>
          <h2 id={titleId} className="text-4xl">
            {title}
          </h2>
          <p className="mt-1 text-muted">{subtitle}</p>
        </div>
        <button type="button" onClick={onClose} aria-label="Закрыть" className="-mt-1 -mr-2 size-11 text-2xl text-muted hover:text-ink">
          ×
        </button>
      </div>
      {children}
    </dialog>
  )
}
