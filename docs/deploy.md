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

API наружу не открыт: в нём нет авторизации.

## Показ прототипа до переезда

Сайту для показа не нужны ни база, ни бот: данные в нём придуманы. Поэтому готовые файлы сайта можно отдавать прямо из nginx, без деплоя.

Собрать на своём компьютере в папке `src/WarhammerStats.Web` и скопировать на сервер:

```bash
npm run build
ssh root@<IP сервера> mkdir -p /var/www/warhammer-prototype
scp -r dist/. root@<IP сервера>:/var/www/warhammer-prototype/
```

Один раз скопировать [deploy/prototype.conf](../deploy/prototype.conf) в `/etc/nginx/sites-available/warhammer-prototype` и включить на сервере:

```bash
ln -s /etc/nginx/sites-available/warhammer-prototype /etc/nginx/sites-enabled/
nginx -t && systemctl reload nginx
```

Прототип откроется по адресу `http://<IP сервера>:5270`. Чтобы обновить его, достаточно повторить первые команды.

Перед переездом показ нужно выключить, потому что этот порт займёт контейнер сайта. Адрес для людей останется прежним:

```bash
rm /etc/nginx/sites-enabled/warhammer-prototype
nginx -t && systemctl reload nginx
```

## Настройки в GitHub

**Сначала безопасность.** Репозиторий открытый, а runner работает на наших серверах. В Settings → Actions → General для запусков из чужих pull request выбрать «Require approval for all external contributors» и не одобрять их, не прочитав изменения. Иначе чужой код может выполниться на сервере.

Секреты и переменные в Settings → Secrets and variables → Actions остаются как есть, новых не нужно.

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

## Переезд

Бот молчит с первого шага до последнего. Сообщения за это время не потеряются: Telegram хранит их сутки, новый бот их заберёт.

1. **Старый сервер.** Выключить бота, дождаться, пока обработчик разберёт очередь, затем выключить остальное и снять копию базы:

```bash
cd /opt/warhammer-stats
docker compose stop bot
docker compose logs --since 10m processor
docker compose stop processor api
docker compose exec -T postgres pg_dump -U warhammer -Fc warhammer_stats > warhammer.dump
docker compose stop postgres
```

2. Скопировать `warhammer.dump` на новый сервер в `/opt/warhammer-stats`.

3. **Новый сервер.** Все команды выполнять под пользователем `warhammer`: `sudo -iu warhammer`. Переключиться на код с новыми файлами и создать `/opt/warhammer-stats/.env`:

```ini
COMPOSE_FILE='docker-compose.yml:docker-compose.main.yml'
IMAGE_TAG='none'
POSTGRES_PASSWORD='...'
```

Пароль должен совпадать с секретом в GitHub: база запоминает его при первом запуске. Остальное деплой перепишет сам. Затем поднять только базу и залить копию:

```bash
cd /opt/warhammer-stats
git fetch origin two-servers && git checkout two-servers
chmod 600 .env
docker compose up -d --wait postgres
docker compose exec -T postgres pg_restore -U warhammer -d warhammer_stats --no-owner --exit-on-error < warhammer.dump
git checkout main
```

4. Выключить показ прототипа, если он включён. Влить ветку в `main`. Деплой обновит оба сервера.

5. Проверить на новом сервере:

```bash
docker compose ps
curl http://172.17.0.1:5290/health
docker compose logs --tail 50 bot processor
```

6. Написать в тему тестовую регистрацию и убедиться, что она появилась в `http://127.0.0.1:5280/api/registrations/upcoming`. Открыть сайт.

7. Удалить `warhammer.dump` с обоих серверов: в нём имена игроков.

## Когда появится домен

Домен понадобится до авторизации: без HTTPS вход на сайт небезопасен, а кнопка входа через Telegram работает только на привязанном домене.

1. Направить DNS-запись домена на сервер в Узбекистане.
2. В `docker-compose.main.yml` закрыть сайт от прямого доступа: заменить `"5270:80"` на `"127.0.0.1:5270:80"`.
3. Скопировать [deploy/nginx.conf](../deploy/nginx.conf) в `/etc/nginx/sites-available/warhammer-stats`, вписать в `server_name` свой домен и включить:

```bash
sudo ln -s /etc/nginx/sites-available/warhammer-stats /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl reload nginx
sudo certbot --nginx -d example.uz
```

Certbot сам допишет HTTPS и будет обновлять сертификат.

## Если что-то пошло не так

Сначала выключить всё на новом сервере: `docker compose stop`. Затем отменить слияние в `main` через `git revert` и запушить: старый сервер снова запустит всё, что на нём было, со своей базой. Порядок важен: два бота с одним токеном мешают друг другу.

Записи, которые успели попасть в новую базу, в старой не появятся.

## Когда всё работает

Через неделю-другую удалить со старого сервера остановленные контейнеры и старую базу. Вторая команда удаляет данные безвозвратно:

```bash
docker compose --profile other-server rm -f api bot processor postgres
docker volume rm warhammer-stats_postgres-data
```
