#!/usr/bin/env bash
# Writes .env from the variables named in the arguments. A name with "?" at the end may be empty.
set -euo pipefail
umask 077

for argument in "$@"; do
  name="${argument%\?}"
  value="${!name:-}"
  value="${value//[[:space:]]/}"
  if [ -z "$value" ] && [ "$name" = "$argument" ]; then
    echo "::error::$name is not set in GitHub: Settings > Secrets and variables > Actions" >&2
    exit 1
  fi
  echo "$name='$value'"
done > .env.new
mv .env.new .env
