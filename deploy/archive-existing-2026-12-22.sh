#!/usr/bin/env bash
set -Eeuo pipefail
umask 077
revision=${1:?Pushed maintenance commit}
[[ "$revision" =~ ^[0-9a-f]{40}$ ]]
base=/opt/chiniseapp
exec 9>/run/lock/chiniseapp-deploy.lock
flock -n 9
test "$(cat "$base/app/deployed-revision")" = 3081a5385f63d68f79f6f3686f898aca806ed417
systemctl is-active --quiet chiniseapp-api nginx
backup=$base/backups/archive-existing-$(date -u +%Y%m%dT%H%M%SZ)
mkdir -p "$backup"
cp /tmp/archive-existing-source.tar "$backup/source.tar"
test "$(git get-tar-commit-id < "$backup/source.tar")" = "$revision"
tar -xOf "$backup/source.tar" deploy/archive-existing-2026-12-22.sql > "$backup/archive.sql"
trap 'systemctl start chiniseapp-api' EXIT
systemctl stop chiniseapp-api
sudo -u postgres pg_dump -Fc chiniseapp > "$backup/before.dump"
pg_restore -l "$backup/before.dump" > /dev/null
tar -czf "$backup/uploads.tar.gz" -C "$base/storage" media
tar -tzf "$backup/uploads.tar.gz" > /dev/null
# Rehearse the exact SQL against a restored database before touching the panel.
clone=chiniseapp_archive_rehearsal_20261222
sudo -u postgres createdb "$clone"
sudo -u postgres pg_restore -d "$clone" < "$backup/before.dump"
sudo -u postgres psql -X -v ON_ERROR_STOP=1 -d "$clone" < "$backup/archive.sql" > "$backup/rehearsal.log" 2>&1
sudo -u postgres dropdb "$clone"
sudo -u postgres psql -X -v ON_ERROR_STOP=1 -d chiniseapp < "$backup/archive.sql" > "$backup/apply.log" 2>&1
sudo -u postgres psql -X -At -v ON_ERROR_STOP=1 -d chiniseapp -c 'SELECT status,count(*) FROM entries GROUP BY status' > "$backup/after-counts.txt"
systemctl start chiniseapp-api
for attempt in {1..15}; do
  if curl --max-time 5 -fsS http://127.0.0.1/api/health/db > "$backup/health.json"; then break; fi
  sleep 2
done
systemctl is-active --quiet chiniseapp-api nginx
grep -q reachable "$backup/health.json"
cat "$backup/after-counts.txt" "$backup/health.json"
printf '\nARCHIVE_SUCCESS commit=%s backup=%s time=%s\n' "$revision" "$backup" "$(date -u +%FT%TZ)"
