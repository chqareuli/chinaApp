# HSK 1 pilot — 295 source words plus six linked articles

**Applied and independently verified December 23, 2026 at 09:53:30 UTC (13:53:30 Asia/Tbilisi).** Direct user authorization selected 295 + six linked targets and explicitly required preserving existing 大.

- Final pushed maintenance/tool commit: **`c4f5fc174a391f814b51bedd558498ee5f4001a4`**, built exclusively from its clean Git archive (`tmp/hsk301-clean-v6`). Package `tmp/hsk301-package-v6.tar.gz`, SHA256 `95899a251739bda692917e4bc5ca3916c270ade61a82998e8560f54b78a8cee7`.
- Exact 301-source snapshot SHA256: `f94fa310943922a8aa6e633df33739b7a7f3812da7f5ac98ceb76601f329bc14`; source IDs/word membership and existing-ID plan are recorded in [the committed manifest](hsk1-pilot-301-manifest.json) and [applied receipt](hsk1-pilot-applied-2026-12-23.json).
- **301 batch articles are now ZhReview / CHT-review, last editor ID 1 (ზურა მ.).** Created **294 new records** (288 HSK + six supporting articles), reused **seven** existing articles without replacing their segment content/forms: 和 #1, 是 #61, 分 #64, 点 #66, 有 #584, 贵 #588 and 大 #691. Their comments, media, scores, incoming links and prior history were retained. 大's first transition assigns its previously unset main author to editor 1, matching the normal draft transition behavior.
- Existing articles were not deleted/recreated or overwritten with the older source content. Each article's current source snapshot and parser warnings are recorded under `LegacyHskPilot` audit with batch key `hsk1-pilot-20261223-295-plus-6`. The source article/history/example metadata is retained there, including material not automatically assigned to a content sense.
- Successful restored-database rehearsal verified unchanged unrelated entries and existing comments/media/scores/segments, all 301 stage/editor assignments, source snapshot checksums, JSON count 301, schema-validated TEI count 301 and six target articles with incoming links. A repeated apply was refused by the batch guard. Earlier rehearsal-only failures did not alter the live database: new 大 conflict, case-equivalent pinyin, unlisted vocabulary and incorrect verifier counting of nested TEI blocks were resolved before this apply.
- Production backup: **`/opt/chiniseapp/backups/hsk301-applied-c4f5fc174a39`**, including valid `before.dump`, `media.tar.gz`, exact source archive/manifest and applied receipt. Rehearsal backup: `/opt/chiniseapp/backups/hsk301-rehearsal-c4f5fc174a39`. Database dump catalogue and media archive integrity independently verified after apply.
- Tool output and JSON/TEI export artifacts: `/opt/chiniseapp/tools/hsk301-c4f5fc174a39/output/applied.json`, `.json-export.json`, `.tei.xml`. Both production exports were validated before the import transaction committed. These are the application's serializers on the exact stage/editor batch, not a claim of authenticated browser download testing.
- Final independent counts: **673 total = 301 ZhReview + 371 Archived + one New Entry**. The unrelated draft 流星 #692 remains a draft. Independent read confirms 大 #691 remains the same entry, now ZhReview / editor 1. API/nginx active; local and public `/api/health/db` return `ok` / `reachable` (public HTTP 200). Two initial HTTP 502 startup retries were followed by successful health verification.
- This was a data maintenance release, not a frontend/backend source change: app binary revision remains `4dffe3cec139dec4a38d369092fba0b3012bd65a`; the separate executed maintenance commit is above. All relevant source/tool changes are pushed to `origin/codex/angular-ui`.

## Six target articles to test in the editorial panel

Every transition below was independently checked in persisted `segments.attributes.targets` joined to the destination entries after commit. Browser clicks themselves were not automated.

| Open source article | Click target | Imported target ID |
|---|---|---:|
| 少 #865, 小 #918 or 新 #926 | 老 | 981 |
| 玩 #898 | 玩儿 | 982 |
| 国 #753 or 外 #896 | 外国 | 983 |
| 新 #926 | 旧 | 984 |
| 天 #891 | 天性 | 985 |
| 去 #852 | 去留 | 986 |

This test imports only six additional targets. **625 unresolved reference occurrences** are explicitly listed in the receipt; they were not assigned guessed IDs and the rest of the linked dictionary was not imported. The original five missing HSK source titles remain outside this 301 batch.

Editorial review remains required. Migration audits record 301 staging-review flags, 19 missing-definition-terminator warnings, eight pronunciation/header mismatch warnings, five reference-delimiter warnings, four homograph-pronunciation warnings, one incomplete example and one unlisted source marker. One equivalent pinyin form was merged using the application's Unicode/case-insensitive uniqueness rule with homograph-order remapping; original source was retained. Thirteen individual sense-number changes were reported. The unlisted source marker was preserved and flagged rather than replaced with an invented vocabulary mapping.

No email or other message was sent. Unrelated local documentation was not included in the maintenance package.
