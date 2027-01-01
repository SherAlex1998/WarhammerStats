# Warhammer Tashkent Stats

Собирает регистрации на игры из Telegram-ветки клуба. LLM находит в сообщении стол, игроков, систему, очки и фракции. Некоторые правила валидации текста и сопоставления реализованы в коде на основе регулярных выражений и алгоритма Ливеншейна.

```
Telegram ──► Bot ──► API ──► PostgreSQL ◄── MessageProcessor ──► llama-server
```

Архитектура проекта: классическая многослойная, с разделением на слои API, бизнес-логики и базы данных. В качестве LLM используется Gemma 4B. Бизнеслогика прописана в слое UseCase.

| Проект в `src` | Что делает |
|---|---|
| `WarhammerStats.Bot` | передаёт сообщения темы в API |
| `WarhammerStats.Api` | принимает сообщения и решения админа, применяет миграции |
| `WarhammerStats.MessageProcessor` | разбирает сообщения; Основная логика `UseCases/ProcessNextMessage.cs` |
| `WarhammerStats.Database` | таблицы, справочники, миграции, общие правила для аккаунтов и столов |
| `WarhammerStats.Web` | сайт клуба: запись на игры и админка работают с сервером, статистика и новости пока выдуманы |

Решения по проекту и их причины записаны в [ADR](docs/adr/README.md), требования к сайту — в [БТ](docs/requirements.md).

## Запуск

Нужны Docker, около 6 ГБ памяти и модель `models\gemma-4-E4B-it-Q4_K_M.gguf`.

1. Создать бота у @BotFather, выключить privacy (`/setprivacy` → `Disable`) и добавить бота в группу.
2. Скопировать `.env.example` в `.env` и вписать токен.
3. Запустить (после правки кода или `.env` — та же команда):

```powershell
docker compose up -d --build
```

- Логи всех проектов отображаются в Dozzle: http://localhost:9999
- API: http://127.0.0.1:5080, примеры запросов — в `src/WarhammerStats.Api/WarhammerStats.Api.http`.

Как сервисы разложены по серверам и как они обновляются: [docs/deploy.md](docs/deploy.md).

## Сайт

React, TypeScript и Vite. Нужен Node.js 24. Фракции, игры, столы и игродни сайт берёт из API, остальные данные пока тестовые. Поэтому сначала запустите API, как описано выше: без него страницы не откроются. В `docker-compose.yml` сайта нет.

На своём компьютере Telegram для входа не нужен: на странице входа есть тестовый игрок и новый человек. Их включает `docker-compose.override.yml`, на серверах он не используется. Роль администратора выдаётся в базе:

```powershell
docker compose exec postgres psql -U warhammer -d warhammer_stats -c "UPDATE accounts SET role = 'Admin' WHERE id = 1"
```

```powershell
cd src/WarhammerStats.Web
npm install
npm run dev
```

Сайт откроется на http://localhost:5173. Тестовые данные лежат в `src/api/mock.ts`.

Если поменялись методы или поля API, создайте типы для сайта заново при запущенном API:

```powershell
npm run api:types
```

## Тесты

Проверяют вход, права, скрытые аккаунты, занятые столы и причины проверки. Нужен запущенный Docker: тесты сами поднимают временную базу.

```powershell
dotnet test --project tests/WarhammerStats.Api.Tests
```

## База

- Список игр — таблица `games`. Стол занимают игры со статусом `Active`, игроки лежат в `game_players`.
- Новые написания фракций, систем и дней добавляются прямо в таблицы-справочники `faction_aliases`, `system_aliases`, `weekday_aliases`. Изменения не требуют перезапуска.
