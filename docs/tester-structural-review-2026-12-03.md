# Tester structural review — 2026-12-03

- All displayed references receive visual parentheses and boundary spacing. Existing parentheses are preserved without duplication. Saved source text, annotation offsets, target IDs and exports remain unchanged; CSS punctuation also cannot leak into contenteditable text on input.
- New reference labels use `ასევე` and `იგივეა, რაც`.
- Structure creation controls are hidden in reading/Preview, not merely disabled. POS placeholder is `POS · 词性`.
- Clicking a definition or example in reading/Preview reveals font-size and comment tools without entering edit mode. Existing comment permissions and persisted-ID requirements remain enforced.
- Structure display uses solid rounded nested boxes. Inline annotation gaps are reduced. Blocked editorial accounts use a more specific red status rule.
- Complex legacy imports attach links preceding the first POS to that POS, while preserving the immutable source snapshot. Links with no POS remain in their original sense scope. No existing articles are rewritten.

Verification: 153 frontend tests, production build; 391 backend tests with PostgreSQL enabled and zero skipped. Regression coverage checks parentheses without editable-text/offset changes, duplicate-parenthesis prevention, POS ownership and immutable source text. Browser checks confirm reading font tools and nested boxes.

Requested import: 漂木, 钩稽, 枳, 鳊鱼, 出界, 逗留, 枸橘. Read-only source extraction from old_dictionary, source IDs 11938,11612,86273,18176,25119,29416,11605. All seven parse; only the normal staging-review flag is present before destination target resolution. Raw source and detailed reports are ignored in TestResults.
## Applied import and readback

Deployed code revision: `3cbeaa91287d364acfa9653833baa933403dd8a8`.
Database backup before import: `/opt/chiniseapp/tools/tester-seven-20261203/before-import.dump`.
Importer first rolled back a complete dry-run, then committed seven drafts; a repeat imported zero and recognized all seven. Imported articles remain flagged for editorial review.

| Headword | New entry | Source ID |
| --- | --- | --- |
| 枸橘 | 641 | 11605 |
| 钩稽 | 642 | 11612 |
| 漂木 | 643 | 11938 |
| 鳊鱼 | 644 | 18176 |
| 出界 | 645 | 25119 |
| 逗留 | 646 | 29416 |
| 枳 | 647 | 86273 |

Read back persisted audit trees and rendered all seven in an isolated browser using those trees. All six POS-bearing articles display the leading reference after POS; 枸橘 retains the reference in its definition. Confirmed visual parentheses on its resolved link to 枳 without modifying source text. Start-structure controls are hidden in all seven reading views.

Targets absent from the destination remain unresolved: 勾稽, 浮木, 北京鳊, 长春鳊, 出线, 逗遛. Their source labels and grouped target order are retained; no substitute destinations were guessed. 枳 and 枸橘 resolve to each other.