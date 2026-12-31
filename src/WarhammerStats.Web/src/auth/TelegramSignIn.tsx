export function TelegramSignIn({ next }: { next: string }) {
  return (
    <a href={`/api/sign-in/telegram?${new URLSearchParams({ next })}`} className="button-primary w-full">
      Войти через Telegram
    </a>
  )
}
