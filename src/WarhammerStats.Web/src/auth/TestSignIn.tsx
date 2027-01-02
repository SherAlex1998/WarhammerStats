const testUsers = [
  { id: 'player', label: 'Тестовый игрок' },
  { id: 'newcomer', label: 'Новый человек' },
]

// The API offers this method only on the computer of a developer.
export function TestSignIn({ next }: { next: string }) {
  return (
    <div>
      <p className="text-muted">Тестовый вход, работает только при разработке:</p>
      <div className="mt-4 grid gap-2">
        {testUsers.map(({ id, label }) => (
          <a key={id} href={`/api/sign-in/test/${id}?${new URLSearchParams({ next })}`} className="button-quiet">
            {label}
          </a>
        ))}
      </div>
    </div>
  )
}
