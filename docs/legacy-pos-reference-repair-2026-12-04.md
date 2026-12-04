# Verified legacy POS-reference repair — 2026-12-04

The complex parser already attaches prefix references after POS for new imports (3cbeaa9). Tester screenshots identified three earlier imports still retaining root references:

| Entry | Headword | Reference segment | Correct grammar parent |
| --- | --- | --- | --- |
| 220 | 弥勒 | 4294 | 4291 |
| 222 | 马铃薯 | 4304 | 4302 |
| 268 | 分米 | 5346 | 5343 |

Migration 20261204070000 changes only the parent of these three verified attached seeAlso references. Guards require exact entry IDs/headwords, reference IDs/targets, root placement, the original single root grammar group and a POS child. Inline references, manually added root references, target lists and source audit snapshots are untouched. Entry xmin is invalidated without changing editorial dates/authorship; an automated repair audit is recorded using migration operator ID 1. Rollback preserves the repaired data.

Validation: 394 backend tests passed, zero skipped, with PostgreSQL enabled. Regression cases cover these three source forms, persisted parent repair, preserved reference attributes and sibling order, untouched unrelated root reference, unchanged dates, stale-editor version invalidation and idempotent re-execution.