#!/bin/sh
# Puts the database and the pictures into one archive. The backup service runs it every night, see docs/deploy.md.
set -eu
umask 077

name="warhammer-$(date +%Y-%m-%d-%H%M).tar.gz"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT

pg_dump --format=custom --file="$work/database.dump"
cp -a /images "$work/images"
tar -czf "/backups/$name.part" -C "$work" database.dump images
mv "/backups/$name.part" "/backups/$name"
ln -sf "$name" /backups/latest.tar.gz

# The copies live for 14 days. They go only after a new one is ready.
find /backups -name 'warhammer-*' -mtime +13 -delete
echo "Backup is ready: $name, $(du -h "/backups/$name" | cut -f1)"
