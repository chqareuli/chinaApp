#!/usr/bin/env bash
set -Eeuo pipefail
umask 077
revision=${1:?Provide deployed pushed commit SHA}
[[ "$revision" =~ ^[0-9a-f]{40}$ ]]
base=/opt/chiniseapp
exec 9>/run/lock/chiniseapp-deploy.lock
flock -n 9 || { echo 'Another deployment is running'; exit 1; }
test "$(cat "$base/app/deployed-revision")" = "$revision"
name=$(cat "$base/app/deployed-local-patch")
[[ "$name" =~ ^git-[0-9a-f]{12}-[0-9]{8}T[0-9]{6}Z$ ]]
release=$base/releases/$name
backup=$base/backups/$name
test "$(git get-tar-commit-id < "$release/source.tar")" = "$revision"
test -d "$backup"
systemctl is-active --quiet chiniseapp-api nginx
if [[ ! -s "$backup/before-entry-271-bracket.dump" ]]; then
  sudo -u postgres pg_dump -Fc chiniseapp > "$backup/before-entry-271-bracket.dump"
fi
pg_restore -l "$backup/before-entry-271-bracket.dump" > /dev/null
snapshot='SELECT jsonb_build_object('
snapshot+="'entry',(SELECT to_jsonb(e) FROM entries e WHERE id=271),"
snapshot+="'segments',(SELECT jsonb_agg(to_jsonb(s) ORDER BY id) FROM segments s WHERE entry_id=271))"
if [[ ! -s "$backup/entry-271-before.json" ]]; then
  sudo -u postgres psql -X -d chiniseapp -At -v ON_ERROR_STOP=1 -c "$snapshot" > "$backup/entry-271-before.json"
fi
tar -xOf "$release/source.tar" deploy/repair-entry-271-bracket.sql > "$release/repair-entry-271-bracket.sql"
sudo -u postgres env PGCLIENTENCODING=UTF8 psql -X -d chiniseapp -v ON_ERROR_STOP=1 \
  < "$release/repair-entry-271-bracket.sql" > "$backup/entry-271-repair.log" 2>&1
sudo -u postgres psql -X -d chiniseapp -At -v ON_ERROR_STOP=1 -c "$snapshot" > "$backup/entry-271-after.json"
curl --max-time 10 -fsS http://127.0.0.1/api/health/db
printf '\nENTRY_271_REPAIR_SUCCESS revision=%s backup=%s time=%s\n' "$revision" "$backup" "$(date -u +%FT%TZ)"
