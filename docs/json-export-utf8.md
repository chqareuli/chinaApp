# Readable JSON downloads and separate R1–R5 export

The existing article JSON (`format=json`) and Support Materials JSON
(`format=helper`) keep their fields, content, ordering, and eligibility rules.
Only their JSON encoder changes: downloaded UTF-8 files write Georgian,
Chinese, and other non-Latin text directly. Quotes, backslashes, and control
characters remain escaped as required by JSON. XML and ordinary API JSON
responses use their existing settings. This encoder is scoped to downloaded
JSON documents and must not be reused for inline HTML scripts.

The accounting export panel now also provides **R1–R5 JSON · 参考资料**:
`GET /entries/export?format=reference`, downloaded as
`chinese-ge-reference-materials.json`. It returns an array of reference rows
with `id`, `entryId`, `g1`, `g2`, `g3`, `g4`, `g5`,
`originalRawReferenceMaterial`, `createdAtUtc`, and `updatedAtUtc`.
G1–G5 are the stored fields displayed as R1–R5. Empty fields stay empty.

This new download uses the same stage/editor/date filters, SuperAdmin
authorization, stable ordering, and 5,000-entry maximum as existing exports.
NewEntry and Archived remain ineligible. No data is rewritten or merged.

The incomplete-helper report was traced through aggregate read-only queries:
on 2 December 2026, eligible Support Materials belonged to two entries
(nine rows), while eligible R1–R5 materials belonged to 293 entries.
They are different tables; the owner requested a separate R1–R5 download
rather than changing the existing Support JSON structure.

Regression coverage exercises the actual export controller against an
isolated PostgreSQL database. It checks all three JSON downloads, more than
two eligible entries, UTF-8 decoding and multilingual text, semantic equality
with the previous serialization, filenames, date/editor/stage filters, and
empty results. Full validation: 385 backend tests (none skipped), 141 frontend
tests, and a successful production frontend build.
