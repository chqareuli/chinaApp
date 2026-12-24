#!/usr/bin/env bash
# hsk-correct-12.sh --rehearse | --apply : in-place parser corrections of 12 imported entries.
set -Eeuo pipefail
umask 077
mode=$1; base=/opt/chiniseapp; job=$base/tools/hsk-correct-20261224
[[ $mode == --rehearse || $mode == --apply ]]
exec 9>/run/lock/chiniseapp-deploy.lock; flock -n 9
(cd $job && sha256sum --quiet -c SHA256SUMS)
tool(){ runuser -u chiniseapp -- env "ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=$1;Username=chiniseapp" dotnet $job/tool/HskPilotCorrect.dll --apply $job/manifest.json "$2"; }
cd /
if [[ $mode == --rehearse ]]; then
  clone=chiniseapp_correct_rehearsal_20261224
  test -z "$(sudo -u postgres psql -Atc "select 1 from pg_database where datname='$clone'")"
  sudo -u postgres createdb -O chiniseapp $clone
  trap "sudo -u postgres dropdb $clone" EXIT
  sudo -u postgres pg_dump -Fc chiniseapp | sudo -u postgres pg_restore -d $clone
  tool $clone $job/output/rehearsal.json
  if tool $clone $job/output/repeat.json > $job/output/repeat.log 2>&1; then echo 'repeat guard failed'; exit 1; fi
  grep -q 'Batch already applied' $job/output/repeat.log
  echo REHEARSAL_SUCCESS; exit
fi
test -s $job/output/rehearsal.json
backup=$base/backups/hsk-correct-20261224; test ! -e $backup; install -d -m 700 $backup
sudo -u postgres pg_dump -Fc chiniseapp > $backup/before.dump
pg_restore -l $backup/before.dump > /dev/null
tool chiniseapp $job/output/applied.json
cp $job/output/applied.json $job/manifest.json $backup/
curl -fsS --max-time 10 http://127.0.0.1/api/health/db; echo
echo "APPLY_SUCCESS backup=$backup"
