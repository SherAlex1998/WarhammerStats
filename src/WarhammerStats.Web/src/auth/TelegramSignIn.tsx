import { useState } from 'react'
import { demoAdmin, demoPlayer } from '../api/mock'
import type { Account } from '../api/types'
import type { Identity, SignInProps } from './methods'

function toIdentity({ name, signIns }: Account): Identity {
  return { ...signIns[0]!, name }
}

const demoUsers: { label: string; identity: Identity }[] = [
  { label: `${demoPlayer.name}, игрок`, identity: toIdentity(demoPlayer) },
  { label: 'Администратор клуба', identity: toIdentity(demoAdmin) },
  { label: 'Новый человек', identity: { method: 'telegram', login: '@demo_new', name: '' } },
]

export function TelegramSignIn({ onSignedIn }: SignInProps) {
  const [isOpen, setIsOpen] = useState(false)

  if (!isOpen) {
    return (
      <button type="button" onClick={() => setIsOpen(true)} className="button-primary w-full">
        Войти через Telegram
      </button>
    )
  }

  return (
    <div>
      <p className="text-muted">Здесь откроется Telegram и спросит разрешение на вход. Пока это заглушка, выберите, кем войти:</p>
      <div className="mt-4 grid gap-2">
        {demoUsers.map(({ label, identity }) => (
          <button key={identity.login} type="button" onClick={() => onSignedIn(identity)} className="button-quiet">
            {label}
          </button>
        ))}
      </div>
    </div>
  )
}
