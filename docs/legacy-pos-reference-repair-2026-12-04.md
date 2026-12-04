# Verified legacy POS-reference repair — 2026-12-04

The complex parser already attaches prefix references after POS for new imports (3cbeaa9). Tester screenshots identified three earlier imports still retaining root references:

| Entry | Headword | Reference segment | Correct grammar parent |
| --- | --- | --- | --- |
| 220 | 弥勒 | 4294 | 4291 |
| 222 | 马铃薯 | 4304 | 4302 |
| 268 | 分米 | 5346 | 5343 |

Migration 20261204070000 changes only the parent of these three verified attached seeAlso references. Guards require exact entry IDs/headwords, reference IDs/targets, root placement, the original single root grammar group and a POS child. Inline references, manually added root references, target lists and source audit snapshots are untouched. Entry xmin is invalidated without changing editorial dates/authorship; an automated repair audit is recorded using migration operator ID 1. Rollback preserves the repaired data.

Validation: 394 backend tests passed, zero skipped, with PostgreSQL enabled. Regression cases cover these three source forms, persisted parent repair, preserved reference attributes and sibling order, untouched unrelated root reference, unchanged dates, stale-editor version invalidation and idempotent re-execution.
## Remaining screenshot notes

- Inactive example text now uses natural inline flow. A long Georgian translation wraps under the example text column instead of dropping the entire field onto a new row. Active editing retains distinct Chinese/Georgian fields.
- Example left outlines use the example badge cyan; Preview reserves the text inset even when badges are hidden.
- Reading tools toggle closed on a second row click, on another row, or on the background. Font/comment tool clicks do not themselves toggle the row.
- Recognized canonical Georgian abbreviations (including all language abbreviations) are thin italic in raw legacy text and newly typed text, with no saved-text or annotation-offset changes. Already annotated abbreviations and reference/image text are not double-formatted.
- New illustration references are inserted through the image tool, shown visually as `(იხ. სურ. title [image icon])`. The title placeholder is `სურათის სათაური`. CSS-generated labels do not enter stored text or caret offsets; existing text-linked images keep their original prefix.
- `იხ. სურ.` is removed from new link choices. Existing illustration links remain editable and keep their type/label.

Verification: 156 frontend tests and production build passed, including legacy abbreviation text/link offset preservation, reading toggle behavior, image-name offset preservation and legacy illustration compatibility. Browser checks used a long Chinese/Georgian example and verified wrapping, the cyan outline, italic abbreviations and open/close reading tools. No real article text was edited during UI checks.

Production repair c35d456 completed: exactly 3 corrected parents and 3 audit records. Before/after hashes of all entries, all segments (excluding only the three permitted parent fields), and immutable import-source audits matched.
## Preview inset and IME link lookup follow-up

Preview + structure frames reduces the hidden-E-badge gutter from 32px to 8px. Reading/editing spacing stays unchanged.
Link lookup reads the visible input value during Chinese IME composition instead of waiting for Angular form-control composition buffering to end. Form state is updated without writing back into the composing DOM input. Lookup is debounced 150ms; whitespace is normalized before deduplication so committing with Space does not repeat the search.

Validation: 157 frontend tests and production build passed. A rendered-component regression dispatches compositionstart/input for 弥 then 弥勒, verifies both searches occur before compositionend/Space, and checks no duplicate request on commit. Browser checks confirmed the 8px preview inset and first-character suggestions.
## Unsaved example collapse follow-up

Replaced example focus-within layout selectors with the explicit tool-row-active state. The ellipsis button may retain keyboard focus after closing without keeping a two-field editing layout or background. Closed rows explicitly restore inline rich-text fields and hide the annotation toolbar host, including its otherwise empty spacing. Visible scope markers remain in the separate inline preview.

Verification: production build passed. In an isolated browser added Domain 工 and an inline reference, then closed the row without saving the article. Confirmed active=false with focus still inside the example, both editable fields display:inline, toolbar display:none, and immediate unsaved annotations retained. Backend and stored data are unchanged.