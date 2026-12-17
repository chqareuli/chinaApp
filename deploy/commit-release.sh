#!/usr/bin/env bash
set -Eeuo pipefail
umask 077
base=/opt/chiniseapp
revision=${1:?Provide pushed commit SHA}
archive=${2:?Provide release archive}
expected=${3:?Provide archive SHA256}
previous=${4:?Provide expected previous release marker}
[[ "$revision" =~ ^[0-9a-f]{40}$ ]]
[[ "$expected" =~ ^[0-9a-f]{64}$ ]]
stamp=$(date -u +%Y%m%dT%H%M%SZ)
name=git-${revision:0:12}-$stamp
release=$base/releases/$name
backup=$base/backups/$name
exec 9>/run/lock/chiniseapp-deploy.lock
flock -n 9 || { echo 'Another deployment is running'; exit 1; }
test "$(cat "$base/app/deployed-local-patch")" = "$previous"
echo "$expected  $archive" | sha256sum -c -
test -f "$base/app/backend/appsettings.json"
curl --max-time 10 -fsS http://127.0.0.1/api/health/db
test "$(readlink -f "$base/app/backend/App_Data/media")" = "$base/storage/media"
systemctl is-active --quiet chiniseapp-api
install -d "$release" "$backup"
tar -xzf "$archive" -C "$release"
test "$(cat "$release/source-revision")" = "$revision"
test -f "$release/source.tar"
test "$(git get-tar-commit-id < "$release/source.tar")" = "$revision"
printf '%s\n' "$revision" > "$release/git-revision"
cp "$0" "$release/deploy.sh"
(cd "$base/app/frontend" && sha256sum -c "$release/baseline-frontend.sha256")
(cd "$base/app/backend" && sha256sum -c "$release/baseline-backend.sha256")
test -f "$release/backend/Chiniseapp.Api.dll"
main_asset=$(grep -oE 'main-[A-Za-z0-9_-]+\.js' "$release/frontend/index.html" | head -1)
style_asset=$(grep -oE 'styles-[A-Za-z0-9_-]+\.css' "$release/frontend/index.html" | head -1)
test -n "$main_asset"
test -n "$style_asset"
test -f "$release/frontend/$main_asset"
test -f "$release/frontend/index.html"
# Public language files and dictionary conventions must remain unchanged.
for public_file in site.ka.json site.en.json site.zh.json languages.json dictionary-labels.json; do
  cmp "$release/frontend/i18n/$public_file" "$base/app/frontend/i18n/$public_file"
done
cp -a "$base/app/backend" "$backup/backend"
cp -a "$base/app/frontend" "$backup/frontend"
cp -a "$base/app/deployed-local-patch" "$backup/deployed-local-patch"
cp -a "$base/app/deployed-revision" "$backup/deployed-revision"
cp -a "$release/backend" "$release/backend.next"
for config in "$base"/app/backend/appsettings*.json; do
  test ! -f "$config" || cp -a "$config" "$release/backend.next/"
done
install -d "$release/backend.next/App_Data"
ln -s "$base/storage/media" "$release/backend.next/App_Data/media"
# Retain previous hashed chunks for browser tabs opened before this deployment.
cp -a "$base/app/frontend" "$release/frontend.next"
cp -a "$release/frontend/." "$release/frontend.next/"
chown -R chiniseapp:chiniseapp "$release/backend.next" "$release/frontend.next"
find "$release/frontend.next" -type d -exec chmod 755 {} +
find "$release/frontend.next" -type f -exec chmod 644 {} +
stopped=0
backend_switched=0
frontend_switched=0
recover() {
  result=$?
  trap - ERR
  if (( backend_switched || frontend_switched )); then
    systemctl stop chiniseapp-api || true
    if (( backend_switched )); then
      if [[ -e "$base/app/backend" ]]; then mv "$base/app/backend" "$release/failed-backend"; fi
      cp -a "$backup/backend" "$base/app/backend"
    fi
    if (( frontend_switched )); then
      if [[ -e "$base/app/frontend" ]]; then mv "$base/app/frontend" "$release/failed-frontend"; fi
      cp -a "$backup/frontend" "$base/app/frontend"
    fi
    cp -a "$backup/deployed-local-patch" "$base/app/deployed-local-patch"
    cp -a "$backup/deployed-revision" "$base/app/deployed-revision"
  fi
  if (( stopped )); then systemctl start chiniseapp-api || true; fi
  echo "DEPLOY_FAILED backup=$backup release=$release"
  exit "$result"
}
trap recover ERR
systemctl stop chiniseapp-api
stopped=1
sudo -u postgres pg_dump -Fc chiniseapp > "$backup/database.dump"
pg_restore -l "$backup/database.dump" > /dev/null
tar -czf "$backup/storage.tar.gz" -C "$base" storage
mv "$base/app/backend" "$release/previous-backend"
backend_switched=1
mv "$release/backend.next" "$base/app/backend"
mv "$base/app/frontend" "$release/previous-frontend"
frontend_switched=1
mv "$release/frontend.next" "$base/app/frontend"
systemctl start chiniseapp-api
healthy=0
for attempt in $(seq 1 30); do
  if curl --max-time 3 -fsS http://127.0.0.1:5010/health/db > "$release/health.json"; then healthy=1; break; fi
  sleep 1
done
test "$healthy" = 1
curl --max-time 10 -fsS http://127.0.0.1/api/health/db
curl --max-time 10 -fsS http://127.0.0.1/ > "$release/served-index.html"
grep -q "$main_asset" "$release/served-index.html"
for asset in $(cd "$release/frontend" && find . -type f -printf '%P\n'); do
  mkdir -p "$(dirname "$release/checked/$asset")"
  curl --max-time 10 -fsS "http://127.0.0.1/$asset" > "$release/checked/$asset"
  cmp "$base/app/frontend/$asset" "$release/checked/$asset"
done
(cd "$base/app/backend" && sha256sum -c "$release/backend.sha256")
systemctl is-active --quiet chiniseapp-api nginx
test "$(readlink -f "$base/app/backend/App_Data/media")" = "$base/storage/media"
printf '%s\n' "$name" > "$base/app/deployed-local-patch"
printf '%s\n' "$revision" > "$base/app/deployed-revision"
printf 'DEPLOY_SUCCESS release=%s backup=%s time=%s\n' "$release" "$backup" "$(date -u +%FT%TZ)"
trap - ERR
