# Два сервера

Почему сделано так: [ADR 0008](adr/0008-two-servers.md), [ADR 0009](adr/0009-shared-server.md) и [ADR 0010](adr/0010-ssh-tunnel-to-model.md).

| | Сервер в Узбекистане | Сервер с моделью, США |
|---|---|---|
| Что работает | `web`, `api`, `bot`, `processor`, `postgres`, `dozzle` | `llama`, `dozzle` |
| Файлы | `docker-compose.yml` + `docker-compose.main.yml` | `docker-compose.yml` + `docker-compose.model.yml` |
| Метка GitHub runner | `warhammer-main` | `warhammer` |
| Открытые порты | 5270, это сайт | Только SSH |

Код на обоих серверах лежит в `/opt/warhammer-stats`. Какие файлы compose брать, сервер узнаёт из `COMPOSE_FILE` в своём `.env`, поэтому обычные команды вроде `docker compose ps` работают без лишних параметров.

## Как проходит деплой

1. Пуш в любую ветку: GitHub собирает образы `api`, `bot`, `processor` и `web`. Так ошибка видна до слияния.
2. Пуш в `main`: образы ещё и публикуются, сервер в Узбекистане скачивает их и перезапускает сервисы. Сервер с моделью обновляется отдельно и никого не ждёт.

На своём компьютере ничего не меняется: `docker compose up -d --build` по-прежнему запускает всё вместе, кроме сайта.

## Порты в Узбекистане

Сервер общий с другими проектами, поэтому порты отличаются от обычных. Из интернета открыт только сайт.

| Сервис | Порт |
|---|---|
| Сайт | `5270`, открывается по IP: `http://<IP сервера>:5270` |
| API | `127.0.0.1:5280` |
| База | `127.0.0.1:5532` |
| Dozzle | `127.0.0.1:9999` |
| Туннель к модели | `172.17.0.1:5290`, виден только контейнерам |

API наружу не открыт: в нём нет авторизации. Сайт передаёт ему только методы, перечисленные в [Caddyfile](../src/WarhammerStats.Web/Caddyfile) ([ADR 0023](adr/0023-api-methods-open-one-by-one.md)).

## Логи

Когда появится домен, логи будут открываться по адресу `logs.<домен>` с паролем. Пока Dozzle открыт только внутри серверов. Чтобы посмотреть логи бота, API, обработчика, базы и сайта, выполнить на своём компьютере команду и, пока она работает, открыть http://localhost:9999. Закрыть её можно через Ctrl+C.

```bash
ssh -N -L 9999:127.0.0.1:9999 root@<IP сервера в Узбекистане>
```

Логи модели открываются так же на её сервере, под пользователем `deploy`.

## Настройки в GitHub

**Сначала безопасность.** Репозиторий открытый, а runner работает на наших серверах. В Settings → Actions → General для запусков из чужих pull request выбрать «Require approval for all external contributors» и не одобрять их, не прочитав изменения. Иначе чужой код может выполниться на сервере.

Секреты и переменные лежат в Settings → Secrets and variables → Actions. Для входа через Telegram понадобятся новые, они описаны в разделе [«Когда появится домен»](#когда-появится-домен). Без них деплой пройдёт, но войти на сайт будет нельзя.

## Подготовка

Работающему боту эти шаги не мешают.

### 1. Сервер в Узбекистане

Docker, Git, nginx и certbot на нём уже есть.

1. Создать отдельного пользователя для runner и дать ему доступ к Docker:

```bash
sudo adduser --disabled-password --gecos "" warhammer
sudo usermod -aG docker warhammer
sudo install -d -o warhammer -g warhammer -m 750 /opt/warhammer-stats
sudo -u warhammer git clone https://github.com/SherAlex1998/WarhammerStats.git /opt/warhammer-stats
```

2. Поставить GitHub runner под этим пользователем с меткой `warhammer-main`. Метку `warhammer` ему не давать, иначе он возьмёт задание другого сервера. Команды с одноразовым ключом показывает GitHub: Settings → Actions → Runners → New self-hosted runner.

### 2. Туннель к модели

Сервер в Узбекистане держит SSH-соединение с сервером модели. WireGuard между ними не работает: через 13–16 пакетов связь обрывается.

1. На сервере в Узбекистане создать ключ под пользователем `warhammer`:

```bash
ssh-keygen -t ed25519 -N "" -C warhammer-model-tunnel -f ~/.ssh/model_tunnel
```

2. На сервере с моделью добавить открытый ключ одной строкой в `~/.ssh/authorized_keys` пользователя `deploy`. Ограничения в начале строки обязательны: с ними ключ открывает только порт модели.

```
restrict,port-forwarding,permitopen="127.0.0.1:8080",command="/usr/sbin/nologin" ssh-ed25519 <открытый ключ> warhammer-model-tunnel
```

3. На сервере в Узбекистане описать соединение в `/home/warhammer/.ssh/config` и добавить ключ сервера с моделью в `known_hosts`, сверив отпечаток:

```
Host model-server
    HostName <IP сервера с моделью>
    User deploy
    IdentityFile ~/.ssh/model_tunnel
    IdentitiesOnly yes
```

4. Скопировать [deploy/model-tunnel.service](../deploy/model-tunnel.service) в `/etc/systemd/system/warhammer-model-tunnel.service` и включить:

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now warhammer-model-tunnel
```

Модель начнёт отвечать через туннель после первого деплоя на её сервер.

## Перенос на другой сервер

Так сервисы переехали в Узбекистан 30.12.2026. Порядок пригодится, если сервер снова поменяется.

Бот молчит с первого шага до последнего. Сообщения за это время не потеряются: Telegram хранит их сутки, новый бот их заберёт.

1. **Старый сервер.** Выключить бота, дождаться, пока обработчик разберёт очередь, затем выключить остальное и снять копию базы:

```bash
cd /opt/warhammer-stats
docker compose stop bot
docker compose logs --since 10m processor
docker compose stop processor api
docker compose exec -T postgres pg_dump -U warhammer -Fc warhammer_stats > warhammer.dump
docker compose stop postgres
docker compose cp api:/app/Images images
```

2. Скопировать `warhammer.dump` и папку `images` с картинками столов на новый сервер в `/opt/warhammer-stats`.

3. **Новый сервер.** Все команды выполнять под пользователем `warhammer`: `sudo -iu warhammer`. Создать `/opt/warhammer-stats/.env`:

```ini
COMPOSE_FILE='docker-compose.yml:docker-compose.main.yml'
IMAGE_TAG='none'
POSTGRES_PASSWORD='...'
```

Пароль должен совпадать с секретом в GitHub: база запоминает его при первом запуске. Остальное деплой перепишет сам. Затем поднять только базу и залить копию:

```bash
cd /opt/warhammer-stats
chmod 600 .env
docker compose up -d --wait postgres
docker compose exec -T postgres pg_restore -U warhammer -d warhammer_stats --no-owner --exit-on-error < warhammer.dump
```

4. Запустить деплой: пуш в `main` или «Re-run all jobs» у последнего запуска в GitHub Actions. Он обновит оба сервера.

5. Вернуть картинки столов и проверить сервисы на новом сервере:

```bash
docker compose cp images/. api:/app/Images
docker compose ps
curl http://172.17.0.1:5290/health
docker compose logs --tail 50 bot processor
```

6. Написать в тему тестовую регистрацию и убедиться, что она появилась в `http://127.0.0.1:5280/api/registrations/upcoming`. Открыть сайт.

7. Удалить `warhammer.dump` с обоих серверов: в нём имена игроков. Папку `images` тоже можно удалить.

## Когда появится домен

Домен понадобится до авторизации: без HTTPS вход на сайт небезопасен, а кнопка входа через Telegram работает только на привязанном домене.

1. Направить на IP сервера в Узбекистане три A-записи: сам домен, `logs` и `docs`. На `logs` откроется Dozzle, на `docs` документация API ([ADR 0028](adr/0028-subdomains.md)).
2. В `docker-compose.main.yml` закрыть сайт от прямого доступа: заменить `"5270:80"` на `"127.0.0.1:5270:80"`.
3. Скопировать [deploy/nginx.conf](../deploy/nginx.conf) в `/etc/nginx/sites-available/warhammer-stats`, вписать во все три `server_name` свой домен. Затем придумать пароль для логов и документации и включить сайт. Имя для входа здесь `club`, пароль команда спросит сама:

```bash
printf 'club:%s\n' "$(openssl passwd -apr1)" | sudo tee /etc/nginx/warhammer-stats.htpasswd > /dev/null
sudo ln -s /etc/nginx/sites-available/warhammer-stats /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl reload nginx
sudo certbot --nginx -d example.uz -d logs.example.uz -d docs.example.uz
```

Certbot сам допишет HTTPS и будет обновлять сертификат.

4. Включить вход через Telegram. В @BotFather открыть бота клуба, раздел Login Widget, и добавить два адреса:

```
https://example.uz
https://example.uz/api/sign-in/telegram/callback
```

Там же взять Client ID и Client Secret.

5. Добавить в GitHub, в Settings → Secrets and variables → Actions:

| Имя | Где | Что |
|---|---|---|
| `TELEGRAM_LOGIN_CLIENT_SECRET` | Secrets | Client Secret из @BotFather |
| `TELEGRAM_LOGIN_CLIENT_ID` | Variables | Client ID из @BotFather |

6. Запустить деплой и зарегистрироваться на сайте.

7. Выдать себе роль администратора в базе, подставив своё имя на сайте:

```bash
docker compose exec postgres psql -U warhammer -d warhammer_stats -c "UPDATE accounts SET role = 'Admin' WHERE name = 'Имя'"
```

После обновления страницы в меню появится «Административная панель». Остальных администраторов назначают в ней.
