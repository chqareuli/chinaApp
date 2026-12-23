#!/usr/bin/env bash
set -Eeuo pipefail
umask 077
ulimit -c 0
mode=${1:?Use --rehearse or --apply}
revision=${2:?Pushed tool commit}
package=${3:?Tool package}
digest=${4:?Package SHA256}
[[ "$mode" == --rehearse || "$mode" == --apply ]]
[[ "$revision" =~ ^[0-9a-f]{40}$ && "$digest" =~ ^[0-9a-f]{64}$ ]]
base=/opt/chiniseapp
job=$base/tools/hsk301-${revision:0:12}
exec 9>/run/lock/chiniseapp-deploy.lock
flock -n 9
test "$(cat "$base/app/deployed-revision")" = 4dffe3cec139dec4a38d369092fba0b3012bd65a
systemctl is-active --quiet chiniseapp-api nginx
echo "$digest  $package" | sha256sum -c -
if [[ "$mode" == --rehearse ]]; then
  test ! -e "$job"
  install -d -m 750 -g chiniseapp "$job"
  tar -xzf "$package" -C "$job"
  test "$(git get-tar-commit-id < "$job/source.tar")" = "$revision"
  test "$(cat "$job/source-revision")" = "$revision"
  install -d -m 750 -o chiniseapp -g chiniseapp "$job/output"
  chgrp -R chiniseapp "$job"
  chmod -R g+rX,o-rwx "$job"
  backup=$base/backups/hsk301-rehearsal-${revision:0:12}
  install -d -m 700 "$backup"
  sudo -u postgres pg_dump -Fc chiniseapp > "$backup/before.dump"
  pg_restore -l "$backup/before.dump" > /dev/null
  clone=chiniseapp_hsk301_rehearsal_20261223
  # Only this explicitly named disposable rehearsal database may be reset.
  test "$clone" = chiniseapp_hsk301_rehearsal_20261223
  sudo -u postgres dropdb --if-exists "$clone"
  sudo -u postgres createdb -O chiniseapp "$clone"
  sudo -u postgres pg_restore -d "$clone" < "$backup/before.dump"
  runuser -u chiniseapp -- env "ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=$clone;Username=chiniseapp" \
    dotnet "$job/tool/HskPilotImport.dll" --apply "$job/input.json" "$job/manifest.json" "$job/output/rehearsal.json"
  # A second apply must refuse the already-recorded batch.
  if runuser -u chiniseapp -- env "ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=$clone;Username=chiniseapp" \
    dotnet "$job/tool/HskPilotImport.dll" --apply "$job/input.json" "$job/manifest.json" "$job/output/repeated.json" > "$job/output/repeat.log" 2>&1; then
    echo 'Repeat guard failed'; exit 1
  fi
  grep -q 'Batch already applied' "$job/output/repeat.log"
  sudo -u postgres dropdb "$clone"
  echo "HSK_REHEARSAL_SUCCESS job=$job backup=$backup"
  exit
fi
test -s "$job/output/rehearsal.json"
python3 - "$job/output/rehearsal.json" <<'PY'
import json,sys
r=json.load(open(sys.argv[1]));assert r['total']==301 and r['newEntries']==294
assert len(r['preservedExisting'])==7 and r['jsonExportCount']==301 and r['teiExportCount']==301
PY
backup=$base/backups/hsk301-applied-${revision:0:12}
test ! -e "$backup"
install -d -m 700 "$backup"
cp "$job/source.tar" "$backup/source.tar"
cp "$job/manifest.json" "$backup/manifest.json"
trap 'systemctl start chiniseapp-api' EXIT
systemctl stop chiniseapp-api
sudo -u postgres pg_dump -Fc chiniseapp > "$backup/before.dump"
pg_restore -l "$backup/before.dump" > /dev/null
tar -czf "$backup/media.tar.gz" -C "$base/storage" media
tar -tzf "$backup/media.tar.gz" > /dev/null
runuser -u chiniseapp -- env 'ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=chiniseapp;Username=chiniseapp' \
  dotnet "$job/tool/HskPilotImport.dll" --apply "$job/input.json" "$job/manifest.json" "$job/output/applied.json"
cp "$job/output/applied.json" "$backup/applied.json"
systemctl start chiniseapp-api
for attempt in {1..20}; do
  if curl -fsS --max-time 5 http://127.0.0.1/api/health/db > "$backup/health.json"; then break; fi
  sleep 1
done
grep -q reachable "$backup/health.json"
systemctl is-active --quiet chiniseapp-api nginx
echo "HSK_APPLY_SUCCESS commit=$revision backup=$backup time=$(date -u +%FT%TZ)"
