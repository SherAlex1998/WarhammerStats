#!/bin/sh
# Puts back the database and the pictures from a copy. Stop the api, the bot and the processor first, see docs/deploy.md.
set -eu

copy="/backups/$(basename "${1:?the name of a copy, for example latest.tar.gz}")"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

tar -xzf "$copy" -C "$work"
echo 'SET client_min_messages TO warning; DROP SCHEMA public CASCADE; CREATE SCHEMA public;' > "$work/restore.sql"
pg_restore --no-owner --file=- "$work/database.dump" >> "$work/restore.sql"

# One transaction: if anything goes wrong, the database stays as it was.
psql --quiet --single-transaction --set=ON_ERROR_STOP=1 --output=/dev/null --file="$work/restore.sql"

find /images -mindepth 1 -delete
cp -a "$work/images/." /images/
echo "Restored from $copy"
