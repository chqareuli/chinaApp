#!/usr/bin/env bash
# Run on the test server after the checked packages have been uploaded.
# Rehearsal validates JSON/TEI exports before its database transaction commits.
set -Eeuo pipefail
umask 077
ulimit -c 0
mode=${1:?Pass --rehearse or --apply}
[[ "$mode" == --rehearse || "$mode" == --apply ]] || exit 2
job=/opt/chiniseapp/tools/legacy-complex-20261105
backup=/opt/chiniseapp/backups/legacy-repair-20261110
exec 9>/run/lock/chiniseapp-deploy.lock
flock -n 9 || { echo 'Another deployment is running'; exit 1; }
cd /tmp
if [[ "$mode" == --rehearse ]]; then
  tar -xzf "$job/legacy-repair-tool.tar.gz" -C "$job/repair-20261110"
  chgrp -R chiniseapp "$job/repair-20261110"
  chmod -R g+rX,o-rwx "$job/repair-20261110"
  runuser -u chiniseapp -- env \
    'ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=chiniseapp_repair_20261110;Username=chiniseapp' \
    LEGACY_MEDIA_MANIFEST="$job/selected-images/manifest.json" LEGACY_MEDIA_DIRECTORY="$job/selected-images" \
    dotnet "$job/repair-20261110/LegacyRepair.dll" --apply "$job/apply-source.json" "$job/output/repair-rehearsal-20261110.json"
  exit
fi
test -s "$job/output/repair-rehearsal-20261110.json"
python3 - "$job/output/repair-rehearsal-20261110.json" <<'PY'
import json, sys
report = json.load(open(sys.argv[1]))
assert report['mode'] == '--apply' and report['conflicts'] is False
assert sum(row.get('action') == 'ready' for row in report['outcomes']) == 20
assert sum('illustration' in row for row in report['outcomes']) == 2
PY
test ! -e "$backup/before-apply.dump"
install -d -m 700 "$backup"
cp -a /opt/chiniseapp/app/backend "$backup/backend"
cp -a /opt/chiniseapp/app/frontend "$backup/frontend"
install -d -m 750 -g chiniseapp "$job/backend-patch" "$job/frontend-patch"
tar -xzf "$job/legacy-api-patch.tar.gz" -C "$job/backend-patch"
tar -xzf "$job/legacy-ui-patch.tar.gz" -C "$job/frontend-patch"
install -d -m 750 -o chiniseapp -g chiniseapp /opt/chiniseapp/storage/media
python3 - "$job/selected-images" /opt/chiniseapp/storage/media <<'PY'
import hashlib, json, pathlib, sys
source, destination = map(pathlib.Path, sys.argv[1:])
for image in json.loads((source / 'manifest.json').read_text(encoding='utf-8-sig')):
    key = image['key']
    assert len(key) == 32 and all(c in '0123456789abcdef' for c in key)
    data = (source / key).read_bytes()
    assert hashlib.sha256(data).hexdigest().upper() == image['sha256']
    target = destination / key
    if target.exists():
        assert target.read_bytes() == data
    else:
        target.write_bytes(data)
PY
chown chiniseapp:chiniseapp /opt/chiniseapp/storage/media/{20c01eab881308312488c9827c305c5a,e5f0253e71c28edf2a0b792081188229}
chmod 640 /opt/chiniseapp/storage/media/{20c01eab881308312488c9827c305c5a,e5f0253e71c28edf2a0b792081188229}
recover() {
  code=$?
  trap - ERR
  cp -a "$backup/backend/." /opt/chiniseapp/app/backend/
  cp -a "$backup/frontend/." /opt/chiniseapp/app/frontend/
  systemctl start chiniseapp-api || true
  echo "Deployment failed; inspect database and retained backup $backup"
  exit "$code"
}
trap recover ERR
systemctl stop chiniseapp-api
sudo -u postgres pg_dump -Fc chiniseapp > "$backup/before-apply.dump"
pg_restore -l "$backup/before-apply.dump" >/dev/null
runuser -u chiniseapp -- env \
  'ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=chiniseapp;Username=chiniseapp' \
  LEGACY_MEDIA_MANIFEST="$job/selected-images/manifest.json" LEGACY_MEDIA_DIRECTORY=/opt/chiniseapp/storage/media \
  dotnet "$job/repair-20261110/LegacyRepair.dll" --apply "$job/apply-source.json" "$job/output/repair-applied-20261110.json"
cp -a "$job/backend-patch/." /opt/chiniseapp/app/backend/
cp -a "$job/frontend-patch/." /opt/chiniseapp/app/frontend/
chown -R chiniseapp:chiniseapp /opt/chiniseapp/app/backend /opt/chiniseapp/app/frontend
systemctl start chiniseapp-api
healthy=0
for attempt in $(seq 1 20); do
  if curl --max-time 3 -fsS http://127.0.0.1:5010/health/db; then healthy=1; break; fi
  sleep 1
done
test "$healthy" = 1
printf '%s\n' 'legacy-review-repair-20261110' > /opt/chiniseapp/app/deployed-local-patch
trap - ERR
echo "Repair applied; backup $backup"
