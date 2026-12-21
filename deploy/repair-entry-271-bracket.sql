-- Scoped maintenance for the exact malformed XR supplied in the Dec 21 feedback.
-- Run only after backup, using psql -v ON_ERROR_STOP=1. Any changed precondition aborts.
-- No editor is impersonated: preserve author/editor IDs and record this maintenance
-- command plus before/after rows in the release receipt. Updating the entry bumps xmin.
BEGIN;
SET LOCAL lock_timeout = '5s';
DO $repair$
DECLARE
    xr segments%ROWTYPE;
    def segments%ROWTYPE;
    broken constant text := '(ასევე 不下  არანაკლებ; სულ მცირე; მინიმუმ.';
    corrected constant text := '(ასევე 不下)  არანაკლებ; სულ მცირე; მინიმუმ.';
BEGIN
    PERFORM 1 FROM entries WHERE id = 271 AND lemma = '不下于' FOR UPDATE;
    IF NOT FOUND THEN RAISE EXCEPTION 'Entry 271 identity changed'; END IF;
    SELECT * INTO STRICT xr FROM segments WHERE id = 5378 AND entry_id = 271
        AND parent_segment_id = 5375 AND segment_type = 'xr' FOR UPDATE;
    SELECT * INTO STRICT def FROM segments WHERE id = 5377 AND entry_id = 271
        AND parent_segment_id = 5375 AND segment_type = 'definition' FOR UPDATE;
    IF NOT EXISTS (SELECT 1 FROM entries WHERE id = 73 AND lemma = '不下') OR
        xr.attributes->>'type' IS DISTINCT FROM 'seeAlso' OR
        xr.attributes->>'textField' IS DISTINCT FROM 'definition' OR
        xr.attributes->>'placement' IS DISTINCT FROM 'Inline' OR
        xr.attributes->>'textOffset' IS DISTINCT FROM '0' OR
        xr.attributes->>'targetEntryId' IS DISTINCT FROM '73' OR
        jsonb_array_length(xr.attributes->'targets') IS DISTINCT FROM 1 OR
        xr.attributes->'targets'->0->>'id' IS DISTINCT FROM '7798e37e46554189ba96a4dab4c22c83' OR
        xr.attributes->'targets'->0->>'targetEntryId' IS DISTINCT FROM '73' OR
        xr.attributes->'targets'->0->>'textOffset' IS DISTINCT FROM '7' OR
        xr.attributes->'targets'->0->>'displayText' IS DISTINCT FROM '不下'
    THEN RAISE EXCEPTION 'XR target/position changed; maintenance aborted'; END IF;
    IF xr.attributes->>'displayText' = '(ასევე 不下)' AND def.value = corrected THEN
        RAISE NOTICE 'Entry 271 XR already repaired'; RETURN;
    END IF;
    IF xr.attributes->>'displayText' IS DISTINCT FROM '(ასევე 不下' OR def.value IS DISTINCT FROM broken OR
        EXISTS (SELECT 1 FROM segments WHERE entry_id = 271 AND parent_segment_id = 5375
            AND id <> 5378 AND attributes->>'textField' = 'definition') OR
        EXISTS (SELECT 1 FROM media_assets WHERE entry_id = 271)
    THEN RAISE EXCEPTION 'Stored content/annotations changed; maintenance aborted'; END IF;
    UPDATE segments SET attributes = jsonb_set(attributes, '{displayText}', to_jsonb('(ასევე 不下)'::text)),
        updated_at_utc = now() WHERE id = 5378;
    UPDATE segments SET value = corrected, updated_at_utc = now() WHERE id = 5377;
    UPDATE entries SET updated_at_utc = now() WHERE id = 271;
    RAISE NOTICE 'Entry 271: inserted one closing bracket; target identities and offsets unchanged';
END $repair$;
COMMIT;
