-- User-authorized administrative archive, not a lexical edit or import.
-- Run with ON_ERROR_STOP after a full backup and with the API stopped.
BEGIN;
SET LOCAL lock_timeout = '5s';
LOCK TABLE entries IN EXCLUSIVE MODE;
CREATE TEMP TABLE archive_before ON COMMIT DROP AS SELECT * FROM entries;
DO $$
BEGIN
  IF (SELECT count(*) FROM entries) <> 377 OR
     (SELECT count(*) FROM entries WHERE status <> 'archived') <> 365 OR
     (SELECT count(*) FROM entries WHERE status = 'archived') <> 12 THEN
    RAISE EXCEPTION 'Expected 377 articles, 365 active and 12 archived; review changed scope';
  END IF;
  IF NOT EXISTS (SELECT 1 FROM editors WHERE id=1) THEN
    RAISE EXCEPTION 'Maintenance audit actor missing';
  END IF;
END $$;
UPDATE entries SET status='archived', status_priority=6, updated_at_utc=now()
WHERE status <> 'archived';
-- Preserve authors, last editors, scores, comments, content and references.
-- Attribute maintenance to administrator 1 without changing editorial ownership.
INSERT INTO audit_log_entries
  (entity_type,entity_id,action,performed_by_editor_id,performed_at_utc,old_value,new_value,notes)
SELECT 'Entry', b.id, 'status_changed', 1, now(),
  jsonb_build_object('schemaVersion',1,'status',CASE b.status::text
    WHEN 'new_entry' THEN 'NewEntry' WHEN 'zh_review' THEN 'ZhReview'
    WHEN 'ka_review' THEN 'KaReview' WHEN 'ready' THEN 'Ready' WHEN 'published' THEN 'Published' END,
    'Id',b.id,'Lemma',b.lemma,'maintenanceSnapshot',to_jsonb(b)),
  jsonb_build_object('schemaVersion',1,'status','Archived','Id',e.id,'Lemma',e.lemma,
    'maintenanceSnapshot',to_jsonb(e)),
  'User-authorized bulk archive 2026-12-22; HSK pilot preparation; no import or lexical edit'
FROM archive_before b JOIN entries e USING(id) WHERE b.status <> 'archived';
DO $$
BEGIN
  IF (SELECT count(*) FROM entries WHERE status='archived') <> 377 OR
     EXISTS (SELECT 1 FROM archive_before b FULL JOIN entries e USING(id)
       WHERE (to_jsonb(b)-'status'-'status_priority'-'updated_at_utc') IS DISTINCT FROM
             (to_jsonb(e)-'status'-'status_priority'-'updated_at_utc')) OR
     EXISTS (SELECT 1 FROM archive_before b JOIN entries e USING(id)
       WHERE b.status='archived' AND to_jsonb(b) IS DISTINCT FROM to_jsonb(e)) THEN
    RAISE EXCEPTION 'Archive verification failed';
  END IF;
END $$;
COMMIT;
