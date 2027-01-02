#!/usr/bin/env bash
# Turns on HTTPS by itself once the DNS records of the domain lead to this server. See docs/deploy.md.
# The timer runs it as root every 10 minutes and is switched off after the first success.
# Other projects share this nginx: if any of their sites changes its answer, our settings are put back.
set -euo pipefail

domain=${1:?Usage: issue-certificate.sh example.uz}
hosts=("$domain" "www.$domain" "logs.$domain" "docs.$domain")
site=/etc/nginx/sites-available/warhammer-stats
state=/var/lib/warhammer-certificate
timer=warhammer-certificate.timer

address=$(ip -4 route get 1.1.1.1 | awk '{for (i = 1; i < NF; i++) if ($i == "src") print $(i + 1)}')

# Two public servers have to agree, otherwise Let's Encrypt may still see the old answer.
ready=true
for host in "${hosts[@]}"; do
  for resolver in 1.1.1.1 8.8.8.8; do
    answer=$(dig +short +time=5 +tries=2 A "$host" "@$resolver" | grep -E '^[0-9.]+$' | paste -sd' ' || true)
    if [ "$answer" != "$address" ]; then
      echo "Waiting for DNS: $host gives '${answer:-nothing}' at $resolver, it has to be $address"
      ready=false
    fi
  done
done
[ "$ready" = true ] || exit 0

# Let's Encrypt limits the failed tries, so there is an hour between them.
mkdir -p "$state"
if [ -n "$(find "$state" -name tried -mmin -60)" ]; then
  echo "The last try failed less than an hour ago, waiting"
  exit 0
fi
touch "$state/tried"

# The name and the HTTP code of every site of the other projects.
neighbours() {
  nginx -T 2>/dev/null | sed 's/#.*//' | grep -oE '\bserver_name\s+[^;]+' | tr -s '[:space:]' '\n' |
    grep -vxE 'server_name|_' | sort -u |
    while read -r name; do
      case "$name" in "$domain" | *".$domain") continue ;; esac
      code=$(curl -s -o /dev/null -m 15 -w '%{http_code}' --resolve "$name:443:$address" "https://$name/" || true)
      echo "$name $code"
    done
}

roll_back() {
  echo "$1. The settings of nginx are put back, the next try is in an hour" >&2
  cp -a "$state/nginx.before" "$site"
  nginx -t && systemctl reload nginx
  exit 1
}

nginx -t
cp -a "$site" "$state/nginx.before"
before=$(neighbours)
echo "Other projects before: $(echo "$before" | paste -sd, -)"

names=()
for host in "${hosts[@]}"; do names+=(-d "$host"); done

# The rehearsal goes to the test server of Let's Encrypt and does not count towards the limits.
certbot certonly --nginx --non-interactive --dry-run --cert-name "$domain" "${names[@]}" ||
  roll_back "The rehearsal failed"
certbot --nginx --non-interactive --redirect --keep-until-expiring --cert-name "$domain" "${names[@]}" ||
  roll_back "The certificate is not issued"

# Only HTTPS itself is checked here: during a deploy the site may answer with an error for a moment.
# The tries are repeated, because the old processes of nginx live a little longer after the reload.
for host in "${hosts[@]}"; do
  curl -s -o /dev/null -m 15 --retry 5 --retry-delay 3 --retry-all-errors --resolve "$host:443:$address" "https://$host/" ||
    roll_back "$host does not open by HTTPS"
done

# The old processes would still answer in the old way, so the first look is not taken at once.
for try in 1 2 3; do
  sleep 5
  after=$(neighbours)
  [ "$after" != "$before" ] || break
done
if [ "$after" != "$before" ]; then
  diff <(echo "$before") <(echo "$after") >&2 || true
  roll_back "The sites of the other projects answer differently"
fi

rm "$state/tried"
systemctl disable --now "$timer"
echo "HTTPS works: ${hosts[*]}"
