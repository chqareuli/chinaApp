#!/usr/bin/env bash
# run.sh --rehearse | --apply
set -Eeuo pipefail
umask 077
mode=$1; base=/opt/chiniseapp; job=$base/tools/hsk301-reimport-20261223
[[ $mode == --rehearse || $mode == --apply ]]
exec 9>/run/lock/chiniseapp-deploy.lock; flock -n 9
test "$(cat $base/app/deployed-revision)" = 4dffe3cec139dec4a38d369092fba0b3012bd65a
(cd $job && sha256sum --quiet -c SHA256SUMS)
q(){ sudo -u postgres psql -d "$1" -Atc "$2"; }
counts(){ for t in audit_log_entries comments controlled_vocabularies direct_messages editors entries entry_title_keys media_assets notifications reference_materials score_entries segments support_materials; do echo "$t $(q "$1" "select count(*) from $t")"; done; }
tool(){ runuser -u chiniseapp -- env "ConnectionStrings__DefaultConnection=Host=/var/run/postgresql;Database=$1;Username=chiniseapp" dotnet $job/tool/HskPilotImport.dll --replace-all $job/input.json $job/manifest.json "$2"; }
cd /
if [[ $mode == --rehearse ]]; then
  clone=chiniseapp_reimport_rehearsal_20261223
  test -z "$(q postgres "select 1 from pg_database where datname='$clone'")"
  sudo -u postgres createdb -O chiniseapp $clone
  trap "sudo -u postgres dropdb $clone" EXIT
  sudo -u postgres pg_dump -Fc chiniseapp | sudo -u postgres pg_restore -d $clone
  counts $clone > $job/output/rehearsal-before.txt
  tool $clone $job/output/rehearsal.json
  counts $clone > $job/output/rehearsal-after.txt
  if tool $clone $job/output/repeat.json > $job/output/repeat.log 2>&1; then echo 'repeat guard failed'; exit 1; fi
  grep -q 'Batch already applied' $job/output/repeat.log
  paste $job/output/rehearsal-before.txt $job/output/rehearsal-after.txt
  echo REHEARSAL_SUCCESS; exit
fi
test -s $job/output/rehearsal.json
backup=$base/backups/hsk301-reimport-20261223; test ! -e $backup; install -d -m 700 $backup
trap 'systemctl start chiniseapp-api' EXIT
systemctl stop chiniseapp-api
sudo -u postgres pg_dump -Fc chiniseapp > $backup/before.dump
pg_restore -l $backup/before.dump > /dev/null
tar -czf $backup/media.tar.gz -C $base/storage media; tar -tzf $backup/media.tar.gz > /dev/null
q chiniseapp "copy (select s.*,e.lemma,e.status entry_status,d.display_name from score_entries s join entries e on e.id=s.entry_id join editors d on d.id=s.editor_id order by s.id) to stdout csv header" > $backup/scores.csv
q chiniseapp "copy (select c.*,e.lemma,d.display_name author from comments c join entries e on e.id=c.entry_id join editors d on d.id=c.author_editor_id order by c.id) to stdout csv header" > $backup/comments.csv
counts chiniseapp > $backup/before.txt
tool chiniseapp $job/output/applied.json
counts chiniseapp > $backup/after.txt
cp $job/output/applied.json $job/manifest.json $backup/
systemctl start chiniseapp-api
for i in {1..20}; do curl -fsS --max-time 5 http://127.0.0.1/api/health/db > $backup/health.json && break; sleep 1; done
grep -q reachable $backup/health.json
systemctl is-active --quiet chiniseapp-api nginx
paste $backup/before.txt $backup/after.txt; ls -l $backup; echo APPLY_SUCCESS
