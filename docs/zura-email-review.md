# Zura email review

User-confirmed baseline: all older requests are completed. Monitor only emails received strictly after 2026-12-13 18:44:59 UTC (22:44:59 Asia/Tbilisi). Do not reopen older feedback unless a new email explicitly raises it again.

Delivery rule confirmed by the user on 2026-12-15: test, commit, push, then deploy that exact pushed commit. Never deploy uncommitted workspace changes. The automation prompt has been updated accordingly.

## 2026-12-26 18:04 Asia/Tbilisi — diamond color deployed and verified

- Message **`1a2b1f135a3eaaf8`** completed. ◊ now displays as **#7A8494** in shared Georgian article/definition rendering and rich-editor markup. No source/data/parser/export rewrite. Do not reopen the old migration feedback from this small color request.
- Tested commit **`87f3d4bc983146ddcfb5cad255df12ca00769ecd`** was pushed/remote-verified, clean-built and deployed at **14:04:57 UTC**. Release/backup `git-87f3d4bc9831-20261226T140452Z`. Full frontend suite 221 passed / zero skips, frontend production build and backend publish passed. Backend source unchanged; no backend test rerun. See `deployment-diamond-color-2026-12-26.md` for hashes and evidence.
- Independently confirmed exact server/source archive revision, public index/new main asset bytes (`main-KL652XUY.js`), active API/nginx, valid database/media backups, local/public `ok` / `reachable` and public HTTP 200. Before/after full entries/segments row digests and stage-count output matched byte-for-byte: article data unchanged. No authenticated browser acceptance claim; exact glyph color and text/link preservation were component-tested.
- No email/WhatsApp messages sent, no imports/archive operations or old parser fixes rerun. Unrelated local documentation remains preserved. Await only new feedback; unchanged routine polling stays quiet.

## 2026-12-26 18:00 Asia/Tbilisi — diamond symbol color request implemented/tested

- New message `1a2b1f135a3eaaf8` (Re: Validation), December 26 at 10:41:42 UTC. Read the complete new plain-text body; no attachments. Request only: display the existing **◊** symbol in Georgian article text as **#7A8494**, for visual review while the editor continues source corrections. Do not reopen old parser/import work or modify article data.
- Shared `InlineEntryText` now isolates the glyph into a display-only colored run in definitions/Georgian translations. The same renderer supplies public/editorial display and rich-editor cloned markup. Preserves body text, annotation/image offsets, hyperlinks, one-time reference brackets/spaces and search highlighting; no source/export/database text is rewritten.
- Four new regression cases verify exact computed RGB, unchanged text/target links, search-highlight color and split reference boundaries. Full frontend suite **221 passed**, zero failures/skips. Backend source unchanged; no backend tests rerun for this renderer-only change.
- Independently confirmed current actual server baseline: `47e973ccdef97fec217d662fd7fcb847014f91fd`, marker `git-47e973ccdef9-20261224T085259Z`. Captured/downloaded current frontend/backend SHA256 baseline files under `tmp/zura-20261226/`. Preserve the newer existing public API/parser/correction code. Commit/push and exact clean-build release outcome will be recorded after completion; do not claim deployment from this entry alone. No email sent; unrelated local documentation preserved.

## 2026-12-24 evening — newer parser release verified; old deployment blocker resolved

- Gmail has no new message after handled `1a2a44dd40d64147`; no older feedback was reopened. Checked the previously authorized pending release and found newer user-pushed/deployed work: `5d6df78` (reference comma spacing), `826a532` (in-place twelve-entry correction), and **`47e973ccdef97fec217d662fd7fcb847014f91fd`** (parser 0.6). Fast-forwarded the local branch while preserving unrelated local documentation.
- **Code release is now verified deployed**: actual server revision `47e973ccdef97fec217d662fd7fcb847014f91fd`, marker `git-47e973ccdef9-20261224T085259Z`. This commit descends from our earlier `31b1e03`, so the earlier pending 0.5 code release is superseded and must not be replayed. Independently verified source archive commit, every backend file against the release's SHA256 manifest, active API/nginx, valid release database/media backup archives, local database health and public HTTP 200 / `ok` / `reachable`. No deployment was performed by this check.
- Read the already-existing `/opt/chiniseapp/tools/hsk-correct-20261224/output/applied.json`: batch `hsk1-correction-20261224-parser05-12`, total 12, IDs **1016, 1052, 1105, 1107, 1118, 1129, 1166, 1181, 1210, 1218, 1234, 1253**, with 59 unresolved reference occurrences reported. This is the user's newer correction work; never rerun it. Its tool writes the report before commit, so report existence alone is not independent proof of the current committed rows. A follow-up read-only database/audit/count query, correction-backup reinspection and post-commit copied-receipt check timed out when SSH failed again. Record this limit; do not claim fresh row-level/content verification or unchanged Segment IDs from this heartbeat. Release backup integrity and runtime hash/health verification above did succeed.
- No code/data changes, imports, archive operations, correction apply or outgoing messages were performed. Only status documentation is being updated. Current source changes are the newer user version; old 0.5 test/build counts remain historical and were not presented as tests of 0.6. Routine monitoring stays quiet unless fresh feedback or a material state change occurs. Any remaining correction check is read-only; the old candidate deployment is no longer pending.

## 2026-12-24 morning — parser 0.5 and plan pushed; deployment was then pending

- Message `1a2a44dd40d64147` review, source audit and clearly specified parser changes are implemented/tested and pushed as **`31b1e036c9a81559ea7fe9845af40cd7505c6839`**. Do not reread/reimplement those completed parts on routine polling. The new plan is `hsk1-next-steps-2026-12-24.md`; lists/reports are linked there.
- Clean frontend production build/backend publish succeeded; API version matches that exact commit. Backend suite **432 passed / 15 skipped**, zero failures. See `deployment-hsk-parser-2026-12-24.md` for reproducible build paths and the pending release procedure.
- **Deployment is not complete**: after reading the real newer baseline `1401186` / `git-140118664d76-20261223T140744Z`, baseline-file downloads and several reconnects failed with SSH timeouts. Candidate release script was never run. Public health remains HTTP 200 / `ok` / `reachable`. Current article data was not modified, deleted or reimported by this run.
- Remaining authorized next action is the exact pushed **code-only** release after SSH recovers and baseline is reconciled; no new permission is needed for that tested deployment. Recheck current Git/server revisions, obtain actual baseline hashes, use the prepared local builder, established backups/rollback/verification and record actual outcome. Do not claim deployment from tests/build success alone. Do not apply parser proposals to live articles or run replace-all from this email: the requested safe in-place correction plan is ready for review first. No outgoing messages sent.

## 2026-12-24 10:04 Asia/Tbilisi — new 301-entry audit and next-step plan

- New message `1a2a44dd40d64147`, received December 23 at 19:07:54 UTC. Read complete body, original Word `CHINESE_GE_HSK1_301_Reimport_Audit.docx`, all four embedded screenshots, and full supplied JSON/XML. Both attachments contain 301 top-level entries with matching ID sets. Sender confirms the six links and previously fixed cases; do not reopen them. 一's note and omitted link-internal style markers are explicitly accepted in the new document.
- Reconciled newer remote commits `6c324ee` (public API) and `140118664d76637c9985af0d555aa077444ea948` (replace-all reimport), fast-forwarding without overwriting local changes. SSH independently confirmed that newer deployed revision and marker `git-140118664d76-20261223T140744Z`. The previous pilot's IDs/counts are historical; use the new audit's #987–#1287 identity set and source IDs. Do not run any replace-all operation from this email.
- Implemented parser 0.5 proposals: full-width homograph braces, exact `//` pinyin preservation, joined double-dash Chinese dialogues without whitespace rewriting, conservative missing-colon inference for numbered definitions with multiple complete bilingual sentences, and unspaced-comma compound reference titles. Source remains immutable. Same 301-source snapshot: 301 proposals before and after, no newly blocked rows, 12 changed proposals. 11 focused regression cases pass; full backend suite 432 passed / 15 unavailable PostgreSQL tests skipped.
- Read-only old-source search included NBSP/full-width whitespace: 816 素/音 candidates, 51 empty slots in 50 titles (47 lexical titles / 48 slots plus three technical fixture titles). Full list: `legacy-empty-pos-review-2026-12-24.json`. Additional 54 supplied dialogue titles were read, 46 proposals changed, 53 remain parseable before/after; 屁 #25217 remains blocked by an unchanged definition/example boundary. These articles were not imported.
- Reviewer-facing continuation plan: `hsk1-next-steps-2026-12-24.md`; per-article proposals: `hsk1-dec24-parser-proposals.json`. Recommend controlled in-place corrections preserving Entry/Segment IDs, manual edits for unknown boundaries/empty POS, conflict hashes and clone rehearsal before the next batch. No production article content, IDs, comments, scores or media changed by this review. No email or WhatsApp sent.
- Code is tested and ready to commit/push; exact release outcome will be recorded separately. Current server baseline hashes were captured in `/tmp/dec24-baseline-{frontend,backend}.sha256`, but retrieval and a reconnect timed out after the initial successful SSH reads. Do not claim a new deployment until the exact pushed commit and served files are verified. Existing user workspace changes remain untouched.

## 2026-12-23 13:53 Asia/Tbilisi — authorized 295 + six import completed

- Directly authorized pilot **completed** at 09:53:30 UTC from pushed tool commit `c4f5fc174a391f814b51bedd558498ee5f4001a4`. All 301 source items are represented in CHT-review / editor 1: 294 newly created and seven existing IDs retained, including user-required **大 #691**. Existing segment content/forms/comments/media/scores and history were not replaced. Do not rerun this batch or repeat the old archive operation.
- Verified restored-copy rehearsal, repeat guard, production transaction, JSON/TEI exports (301 each), database/media backups, exact persisted test links, final counts and healthy public/local services. Details and artifact hashes: `hsk1-pilot-applied-2026-12-23.md` / `.json`.
- Six supporting targets: 老 #981, 玩儿 #982, 外国 #983, 旧 #984, 天性 #985, 去留 #986. Exact source-to-target IDs are in the receipt/test table. Live counts: 673 total, 301 ZhReview, 371 Archived, one New Entry (unrelated 流星 #692). 大 #691 is ZhReview/editor 1 with original content retained.
- App binary revision remains `4dffe3cec139dec4a38d369092fba0b3012bd65a`; frontend/backend runtime source is unchanged and pushed. The maintenance tool is the separate pushed commit above. No claim of browser click/download acceptance is made; persisted target IDs, serializers and service health were independently verified.
- Remaining editorial warnings are preserved in source/migration audits, including one unlisted marker and 625 unresolved reference occurrences outside the small linked-target scope. Five originally missing HSK exact source titles remain absent from the pilot. Do not silently import the remaining linked graph or invent missing text/IDs. No email sent; unrelated workspace documents preserved. Routine monitoring should remain quiet unless fresh feedback changes the task.

## Direct user follow-up — 295 HSK + six linked articles authorized; clone outcome initially blocked by SSH

- User explicitly selected **295 + 6** via clarification. This authorizes the batch, not only six articles. Do not ask for this scope/permission again. It does not authorize importing the entire linked graph or rearchiving unrelated new drafts.
- Rechecked 没有 #7507 from the old source: editor changed it and deployed parser 0.4 now produces a proposal with only the universal editorial-review flag. Then freshly extracted 295 HSK sources plus six supporting articles: **老, 玩儿, 外国, 旧, 天性, 去留**. All 301 parse; direct source picture-byte counts are zero. Full source/metadata snapshot is retained at ignored `tmp/zura-20261223/pilot301-input.json` (12,958,221 bytes), SHA256 `f94fa310943922a8aa6e633df33739b7a7f3812da7f5ac98ceb76601f329bc14`.
- Intended test transitions include 少/小/新 → 老, 玩 → 玩儿, 国/外 → 外国, 新 → 旧, 天 → 天性, 去 → 去留. Confirm actual persisted link IDs from the final tool report before presenting these as completed imports.
- Pushed tool/manifest/script commit **`f937929d2daab3d8a2b6f6bd6f17321c02c23342`**, remote verified. New `tools/HskPilotImport` and `deploy/hsk-pilot-301.sh` preserve existing HSK IDs 和 #1 / 是 #61 / 分 #64 / 点 #66 / 有 #584 / 贵 #588 **without replacing their edited content**, restore those six to ZhReview/editor 1, and create 295 new records (289 HSK + six supporting). All 301 are assigned ZhReview and last editor 1. The source snapshot for every item is retained in migration audit; existing content/comments/media/scores are preserved. The script validates JSON and TEI exports, six incoming test targets and unrelated-row/dependency preservation before committing.
- Exact pushed source was archived and the import tool published from clean `tmp/hsk301-clean`; final uploaded package `tmp/hsk301-package.tar.gz`, SHA256 **`e90dcf87c7acb155d3f9a7a04e3d5e62b5aa2c8e708dfe3c73c2fc813caa094d`**. An initial incomplete package lacked `source-revision` and stopped before database work; its remote staging directory was retained as `/opt/chiniseapp/tools/hsk301-f937929d2daa-incomplete-package`.
- Only **`--rehearse`** was invoked. Its SSH connection timed out and several bounded read-only status retries also timed out. **No live `--apply` was invoked.** Do not claim rehearsal success, live import, export validity or final entry IDs. On recovery first read `/tmp/hsk301-rehearsal.log`, `/opt/chiniseapp/tools/hsk301-f937929d2daa/output/`, and the isolated database `chiniseapp_hsk301_rehearsal_20261223`; determine whether the rehearsal finished or rolled back before retrying. The script may have created a database dump under `/opt/chiniseapp/backups/hsk301-rehearsal-f937929d2daa`; existence/integrity is not yet independently confirmed.
- Subsequent explicit user retries: source-only parser again completed all 301 proposals. One successful SSH read still showed the earlier missing-revision staging log and no output directory; do not interpret that old log as a new rehearsal. Later SSH attempts (including IPv4 / IPQoS=none) all timed out before connection. Independent public `http://178.104.138.129/api/health/db` returned HTTP 200 and `ok` / `reachable`: application/database are available while SSH transport is blocked. Live import remains unstarted; server SSH access must recover before a safe continuation.
- Latest direct retry briefly restored SSH. Verified API active, final package digest matches, and only the incomplete staging directory existed; launched the exact committed **rehearsal only** under nohup. The isolated restored database run **failed and rolled back** on `Unexpected title conflict: 大` (Program.cs line 55), before export/report completion. The user-created newer 大 article must be identified and its content/ID preserved; the six-reuse manifest is now stale. Do not simply bypass this conflict or overwrite it. No live apply was launched. Subsequent read-only attempts to fetch the new entries' IDs, including an attempted reusable SSH session, timed out. Next continuation: inspect current new entries and all batch title intersections, revise the explicit reuse manifest and hard-coded 6/295 expectations as necessary, push/rebuild the exact updated tool, reset/recreate only the isolated rehearsal database after verifying its identity, and rehearse again. Failed clone/staging logs remain under `/tmp/hsk301-rehearsal.log` and `/opt/chiniseapp/tools/hsk301-f937929d2daa/`; current application database was not imported into.
- Resume this already authorized pending batch after SSH recovers: resolve any clone validation failures, commit/push and rebuild exact tool changes if needed, complete the clone rehearsal and repeat guard, then run the script's guarded **`--apply`** with fresh stopped-API database/media backups. Verify actual 301 batch IDs, 295 new/six preserved, CHT-review/editor filter and JSON/TEI, six clickable target IDs, service health and final counts. Keep the application binary revision distinct from the separately executed maintenance tool commit. No email sent, no live import performed, unrelated workspace documentation preserved.

## 2026-12-23 10:11 Asia/Tbilisi — parser release completed; HSK import still pending

- New message `1a29f090f27e0194` has been reviewed and its actionable parser changes completed. Pushed commit `4dffe3cec139dec4a38d369092fba0b3012bd65a` was built from its exact Git archive and deployed at 06:11:44 UTC. Release/backup: `git-4dffe3cec139-20261223T061140Z`.
- Exact deployed revision, served assets/backend hashes, active API/nginx and healthy database verified. Backend 420 passed / 14 PostgreSQL tests skipped, frontend production build/backend publish passed. See `deployment-hsk-parser-2026-12-23.md` for hashes, evidence and limits.
- New report and normalization list are complete in `hsk1-parser-review-2026-12-23.md` / `.json`: 294 proposals, one blocked 没有 #7507, five missing exact source titles, additional warnings on 26 proposed rows. Do not report 294 as approved/imported articles. No import or source database edit occurred. No email was sent.
- Independent live counts are now 377 Archived / 2 New Entry. Their provenance was not inspected: optional backup-dump/media reinspection failed when subsequent SSH connections timed out. Successful deployment and prior independent health/revision/count verification are confirmed; do not assert the two drafts were created by this run or already existed before it. Existing archive task remains complete; never rearchive new drafts under the old one-time authorization.
- Do not reimplement completed parser/UI work or repeat unchanged findings on routine polling. Continue only for fresh relevant feedback, resolved source blockers or an explicit new user request. HSK import remains a separate pending workflow.

## 2026-12-23 10:02 Asia/Tbilisi — new parser review, implementation verified locally

- New message `1a29f090f27e0194`, received December 22 at 18:34:46 UTC. Read body, complete original `HSK_1_Parser_Findings_Grouped.docx` and all three embedded screenshots. New feedback explicitly reopens the HSK source parser: candidate sense numbers 1–30, sequential renumbering, neutral-pinyin separator normalization, link/marker scopes and regression checks after the editor's source corrections. Do not reopen older UI work or repeat the completed bulk archive.
- Re-extracted exactly the same 300 requested source words using a read-only source transaction. Still 295 exact matches / five missing. Source changed for 22 articles compared with December 22; distinguish editor changes from parser behavior.
- Implemented complex parser version 0.4: reported sequential renumbering without modifying source, 31+ numbers left as text, `//·pinyin` normalization at homograph/POS boundary, corrected reference swallowing of the next sense number before `(`, explicit POS versus homograph link scope, pronunciation header mismatch warning, and empty terminal reference delimiter handling. Original source objects remain unchanged.
- Added ten executable regression cases covering numbering/context, missing first number refusal, neutral pinyin, swallowed-number repair, four structural link/marker scopes and terminal separator behavior. Backend suite: 420 passed / 14 PostgreSQL tests skipped because local test connection is unset; all parser tests passed. No frontend sources changed.
- Same fresh source: old parser 286 proposals, revised parser 294 proposals; no previously proposed article became blocked. Newly proposed through parser fixes: 大, 号, 课, 热, 少, 事, 玩, 下. Automatic renumbering list: 课, 热, 少, 下. Current source already has the pinyin slash corrections, so no fresh `//` normalization is claimed for those rows. **没有 #7507** remains blocked (`.. თუ არა:`); 26 proposed articles still have additional warnings and every proposal requires editorial review. Full reviewer-facing Georgian and machine-readable reports: `hsk1-parser-review-2026-12-23.md` / `.json`.
- No database import or source edits performed. Existing six-ID replacement / CHT-review assignment/export workflow remains separate. Git release outcome will be recorded after the exact pushed-commit deployment; do not claim deployment from this entry alone. Do not send email.

## 2026-12-22 12:19 Asia/Tbilisi — editor-name underlines removed

- Direct user request: remove underlines from newly linked editor names. Removed hover/focus underlines from shared editor work links and entry metadata links; routes, identity colors and pointer behavior unchanged.
- Pushed implementation `3eb5b7a8c0edf12911c4cf1c9d455e8c4bee9309`; built frontend and published backend from that exact Git archive. Production builds passed with existing budget/dependency warnings. No new tests for this CSS-only change.
- Established release script completed at 08:19:01 UTC. Release/backup `git-3eb5b7a8c0ed-20261222T081857Z`, main asset `main-FMM7352R.js`. Verified baseline, source/package hashes, served files and backups. Independent follow-up confirmed deployed revision, active API/nginx, healthy database and 377 archived articles. No HSK import or data changes.

## 2026-12-22 12:07 Asia/Tbilisi — authorized archive completed

- User requested another attempt; SSH recovered. Before execution, independently confirmed API active, unchanged 365 active / 12 archived and source archive commit `8f5c243ab26c47af3336c887d7b78b475f4c70e9`. No earlier archive backup existed.
- Executed that exact pushed maintenance commit, after shell syntax validation. Full database and media backup: `/opt/chiniseapp/backups/archive-existing-20261222T080744Z`. Database dump catalogue and media archive integrity were checked successfully.
- Restored the database dump into an isolated rehearsal database; exact SQL passed with UPDATE 365 / INSERT 365 and all preservation assertions. Rehearsal database was dropped. Production transaction then passed the same assertions and committed at 08:07:49 UTC: 365 newly archived, 12 previously archived unchanged, 377 total archived / zero active. Each newly archived entry received a status-history record. No article content, author/last-editor ownership, scores, comments, media or references were changed by the maintenance SQL. No HSK import was performed.
- API was stopped during backup/apply and restarted. Initial health retry briefly received 502 during startup, then succeeded. Independent follow-up confirmed API/nginx active, `ok` / `reachable` database health, rehearsal/apply logs each committed and all 377 articles archived. Runtime binary revision remains `3081a5385f63d68f79f6f3686f898aca806ed417`; maintenance source revision is the separate pushed commit above. Archive task is complete; do not rerun the guarded one-time script or ask for archive authorization again. HSK missing-source/parser work remains pending separately.

## Direct user follow-up — archive authorized, execution initially blocked by SSH

- User explicitly approved archiving the old current-panel articles: “კარგი გადავიტანოთ ძველები არქივში მაშინ”. Archive authorization is now satisfied; do not ask again. HSK import/source corrections remain separate and have not been applied.
- Fresh read-only server count confirmed 377 total, 365 active and 12 archived. Prepared guarded administrative maintenance in `deploy/archive-existing-2026-12-22.sql` / `.sh`, pushed through commit `8f5c243ab26c47af3336c887d7b78b475f4c70e9` (remote verified). It preserves editorial ownership/content/dependencies, records status history, takes database/media backups and rehearses on a restored database before apply.
- First shell syntax check stopped before execution because Git archive exported CRLF. Added scoped Git attributes for Unix line endings and pushed the correction. Subsequent upload/execution and multiple independent state-check attempts failed with SSH connection/banner timeouts. No successful archive execution, rehearsal, new backup or service-health verification is claimed. Last confirmed data state is 365 active / 12 archived. Before retrying, inspect current counts, service state and any archive backup/log directory; never blindly repeat an uncertain operation.
- The runtime release remains `3081a5385f63d68f79f6f3686f898aca806ed417`; newer commits contain maintenance/documentation only. Resume the authorized archive once SSH is available, then record actual outcomes. Do not report completion until independently verified.

## 2026-12-22 10:15 Asia/Tbilisi — work links deployed; pilot pending

- Name-link/history-participation part of message `1a29a56b0ad46cdc` is completed. Exact pushed implementation `3081a5385f63d68f79f6f3686f898aca806ed417` was built from its Git archive and deployed at 10:15:57 Asia/Tbilisi.
- Release/backup: `git-3081a5385f63-20261222T061552Z`. Verified exact revision/source archive commit, every served asset/backend hash through the deployment script, active API/nginx, valid database/media backups, external HTTP 200 serving `main-37XS2PPT.js`, and API/database health. Entry counts/stages remain 26 New Entry / 22 ZhReview / 53 KaReview / 254 Ready / 10 Published / 12 Archived (377 total), proving no bulk reset/import was applied.
- Validation: 217 frontend / 424 backend tests, zero skips, catalogue checks and clean release builds passed. See `deployment-work-links-2026-12-22.md`.
- HSK part remains pending direct user decision and source/parser review, with the concrete impact/conflict manifest in `hsk1-pilot-preflight-2026-12-22.md` / `.json`. Do not treat email reference as blanket approval to archive/replace all articles. Do not re-read/reimplement completed parts or repeat unchanged pilot findings on routine polling. No emails or WhatsApp messages sent; unrelated workspace files preserved.

## 2026-12-22 09:56 Asia/Tbilisi — editor work links and HSK request

- Read new message `1a29a56b0ad46cdc` (Validation, December 21 20:41:39 UTC), complete original Word assignment and embedded screenshot, and the supplied HSK workbook using a typed read-only reader. Sender confirms XML/JSON and stage colors are fixed; do not reopen these.
- Implemented work-summary links in home author/editor columns, the message conversation heading (not the left conversation selector), notification Quick View, Editorial Work names, and entry author/editor metadata. Links use stable IDs and the existing colleague profile/work dialog, preserve name colors, and underline on hover/focus. Entry detail now returns author/editor IDs; unknown IDs remain plain text.
- Unified work-list/detail participation to include creation, main/current editor, scores, comments and prior entry history. Work remains visible after another editor becomes the last editor. Existing authorization and score/archive rules are unchanged.
- 217 frontend / 424 backend tests passed, zero skips including PostgreSQL prior-stage participation/list-summary consistency. Runtime catalogues passed (763 admin / 129 public).
- HSK pilot is a separate bulk archive/import request: no data applied. Read-only preflight found 300 unique supplied words, 295 exact legacy source matches, 5 missing exact titles, 269 parser proposals requiring review and 26 blocked parses. Current panel has 377 entries (365 active / 12 archived); 6 title conflicts have existing comments/history/links and one has media. Full per-word manifest and impact report are in `hsk1-pilot-preflight-2026-12-22.json` / `.md`.
- Bulk archive/replacement exceeds routine feedback fixes and comes only from email reference material; prepare a concrete plan and obtain a direct user decision before applying it. Missing source/parser cases also need resolution. No articles were archived, replaced, imported or moved to a new stage; the existing importer was not run on the live database.
- UI commit/push/deploy subsequently completed as recorded above. Message is partially processed; do not reimplement the UI or repeat source extraction on routine polling. Pilot remains pending user decision/source review. No email or WhatsApp was sent.

## 2026-12-21 18:10 Asia/Tbilisi — release and data repair completed

- Messages `1a298571772ceb5f` and `1a298599914a4817` are handled. Tested commit `46d11b70700e4aae729ea56a5a50369f70302c64` was pushed/remote-verified and built exclusively from its Git archive. Deployed at 18:09:47 Asia/Tbilisi; guarded entry-271 repair committed at 18:10:00.
- Release/backup: `git-46d11b70700e-20261221T140942Z`. Verified exact revision/source archive commit, active API/nginx, valid release/pre-repair database and media backups, external HTTP 200 serving `main-QW7SAIN5.js`, and API/database health. Release script checked every new served asset and backend hash. Committed maintenance wrapper retained before/after entry snapshots and SQL log; log confirms the closing bracket insertion and COMMIT.
- 213 frontend / 424 backend tests passed, zero skips, including exact maintenance SQL refusal/idempotency and real JSON/XML verification in PostgreSQL. An additional local comparison of production before/after snapshots was not completed because subsequent SSH/SCP connections timed out; snapshots remain on the server. See `deployment-persisted-xr-2026-12-21.md` for evidence and limits.
- Archive explanation is recorded in `comment-archive-behavior.md`; existing moderator/author permissions remain pending any future explicit product decision. No message was sent to Zura. Unrelated workspace documents are preserved.

## 2026-12-21 18:00 Asia/Tbilisi — revised export and color feedback

- Read new messages `1a298571772ceb5f` (11:22:46 UTC) and forward `1a298599914a4817` (11:25:29 UTC), complete revised Word assignment and embedded screenshot, plus `chinese-ge.json` and `chinese-ge.xml`. Both messages contain identical extracted attachment content. Sender confirms structure frames are fixed; do not reopen them.
- Export attachments still contain entry 271's previously stored malformed XR, not a new editor save failure. Morning code fixes edit/save behavior but deliberately did not rewrite old content. Added a narrowly scoped, idempotent SQL maintenance script for this exact entry/segment/target/text snapshot; changed content/target/positions/media abort it. It inserts only the closing parenthesis, preserves target ID/text/offsets, bumps the entry row version, and preserves editor attribution. The committed wrapper requires the deployed pushed commit, full database backup and before/after row snapshots.
- The current stage select now receives the same status class and palette rules as its options, including disabled selects; all six stage colors are covered by the shared selectors.
- Archive is functioning as designed in the supplied DE/SV screenshot. The revised request asks for explanation/agreement before changing the feature. Recorded purpose, retained read-only visibility, author/moderator permissions and lack of restore in `comment-archive-behavior.md`; no archive permission change/removal and no email/WhatsApp message sent.
- Validation: 213 frontend / 424 backend tests passed, zero skips. The isolated PostgreSQL rehearsal executes the exact SQL, verifies fail-closed behavior after an editorial change, idempotency, row-version bump, target identity/UTF-16 ranges and real JSON/XML output. Runtime catalogues passed (763 admin / 129 public).
- Commit/push, release and guarded data repair subsequently completed and verified as recorded above.

## 2026-12-21 10:13 Asia/Tbilisi — release completed

- Message `1a294db1976c6edf` is handled. Tested implementation commit `cfa101b21130f3a4dc9a3127447bcf84f93f9a4e` was pushed/remote-verified, built from a clean Git archive and deployed at 10:13:11 Asia/Tbilisi.
- Release/backup: `git-cfa101b21130-20261221T061306Z`. Confirmed exact deployed revision/source archive commit, every new served asset and backend hash through the release script, valid database/media backups, active API/nginx, external HTTP 200 serving `main-LXAQOM4Z.js`, and API/database `ok` / `reachable`.
- 213 frontend and 423 backend tests passed, zero skips. See `deployment-brackets-archive-2026-12-21.md`. No production entry/comment content was edited as a test; malformed existing XR text is repaired when that XR is edited/saved. Existing unrelated local documentation is preserved.

## 2026-12-21 10:02 Asia/Tbilisi — new follow-up

- Read message `1a294db1976c6edf` (Validation, received 2026-12-20 19:08:20 UTC), its complete original `CHINESE_GE_Editorial_Panel_Technical_Assignment_2026-12-20.docx` and embedded archive/layout screenshots. Sender confirms previous items 2/7/8/9/10 passed; only XR brackets, comment archive behavior and structure frames require attention. Did not reopen other completed feedback.
- Read-only server baseline verified as `988e3b03338507454c3ea026addbe9b4be73bc33`, marker `git-988e3b033385-20261219T140730Z`. Entry 271's stored XR has an opening bracket and no closing bracket. XR edits now repair the outer pair, recalculate target offsets and preserve target IDs; rendering handles independently present opening/closing brackets without doubling them. JSON/XML export regressions check UTF-16 lengths and the closing bracket after `ref` inside `xr`.
- Archive root cause: frontend sent DELETE `/comments/{id}` but server exposes POST `/comments/{id}/archive`. Corrected the request. Archiving retains read-only comment text in the thread with an Archived badge; it is not deletion. Author may archive own; Chief/Deputy Chief/Super Admin may archive others. Repeated archive is idempotent; archived text cannot be edited. Restore is not exposed. Added bilingual UI explanation; existing permission boundaries retained and covered by PostgreSQL tests.
- Structure frames: direct root groups/senses no longer inherit an orange homograph border or padding. Real H blocks keep their orange frames; multiple root senses with shared markers/XR get a shared purple frame. Nested POS/sense/example frames remain.
- Validation: 213 frontend and 423 backend tests passed, zero skips including isolated PostgreSQL. Runtime catalogue check passed (763 admin / 129 public). Styles compile. A representative local visual preview was attempted but browser localhost access timed out and file navigation was blocked; no completed browser visual acceptance is claimed.
- Git-only release subsequently completed and verified; see completion above.

## 2026-12-20 18:03 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. All five matching messages are already handled, latest `1a28e1f24fb7f9f3`; no new unprocessed feedback. No code changes, Git delivery or deployment required.

## 2026-12-20 10:02 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. All five matching messages are already handled, latest `1a28e1f24fb7f9f3`; no new unprocessed feedback. No code changes, Git delivery or deployment required.

## 2026-12-19 18:07 Asia/Tbilisi — combined release completed

- Messages `1a289d5542142e27` and `1a28e1f24fb7f9f3` are now handled. Deployed the exact pushed implementation commit `988e3b03338507454c3ea026addbe9b4be73bc33`, including the morning `a5d79f0` fixes, at 18:07:34 Asia/Tbilisi. No separate morning release was applied.
- All 208 frontend and 423 backend tests passed, zero skips, including PostgreSQL. Clean Git-archive builds and runtime catalogues passed.
- Release/backup: `git-988e3b033385-20261219T140730Z`. Independently verified server revision and source archive commit, active API/nginx, valid database/media backups, externally served `main-MY7VKVPO.js` HTTP 200, and API/database health. Deployment script verified every new served frontend asset and backend file hash.
- See `deployment-feedback-2026-12-19.md`. Existing unrelated workspace documentation remains untouched. Do not reapply these requests unless new feedback raises another issue.

## 2026-12-19 18:01 Asia/Tbilisi — follow-up implementation

- Read new message `1a28e1f24fb7f9f3`, received 2026-12-19 11:44:57 UTC. Body says only the attached issues remain and other tests passed. Read the complete original `CHINESE_GE_Editorial_Panel_Technical_Assignment_2026-12-19.docx` text and inspected its embedded screenshot.
- Items 1/2/8 are covered by the already tested morning implementation `a5d79f0` and existing XR-only sense validation. Chose the explicitly acceptable author-only comment editing alternative; Reply remains a separate comment under its actual author. Did not reopen confirmed items 3–6.
- New item 7: status changes now count alongside content edits/comments as prior GE participation. Retained GEL-review-only notification events, self/inactive/cancelled exclusion, and no GE alerts for Ready comments or publication.
- New item 9: a new unsaved entry (ID 0) has no saved-incomplete warning; persisted incomplete entries retain their lexical-content warnings on save/reopen.
- New item 10: exact positive `#ID` search is accepted by frontend/server and supported by both the editorial list and header suggestions; existing stage/editor/author filters and viewing scope are retained.
- SSH recovered; baseline was still `77b8586` / `git-77b858678945-20261217T140325Z`, and no morning deploy log existed. One combined pushed-commit release containing morning and evening fixes was subsequently deployed and verified; see completion above.

## 2026-12-19 10:00 Asia/Tbilisi — new feedback

- Read new message `1a289d73aa587f1c` (Public_UI, 2026-12-18 15:48:29 UTC) and its HTML prototype attachment. Sender explicitly describes an unfinished plan sent for information only. Recorded as informational/handled; no implementation requested.
- Read new message `1a289d5542142e27` (Validation - LEBELS, 2026-12-18 15:41:31 UTC), blank body, and visually inspected `KOMENTARI_01.jpg`. Two requests: save inline XR references (example entry 683, target 史记 with clarification 1); only the comment author may edit their comment (example entry 680).
- Reproduced the save blocker in code: `targetSuffix`, an editor-only field introduced with target clarification, leaked into new XR form values. The API deliberately rejects unmapped DTO properties. Removed that field from the saved reference contract while retaining it in display text/target offsets.
- Restricted comment text editing to its author in both frontend and backend, including privileged roles. Existing archive moderation permissions are preserved separately.
- Server baseline verified as `77b85867894593a869e835f4475f776a1fe00afd`, release marker `git-77b858678945-20261217T140325Z`. Read-only production inspection confirmed entry 683 has a direct sense with a style marker; no production entries were modified.
- Validation passed: 199 frontend / 418 backend tests, zero skips, including PostgreSQL; runtime catalogues passed. Implementation `a5d79f0e2ac0e40cd302b9a3df42d021bc234add` is committed, pushed and remote-verified. Clean Git-archive builds succeeded.
- Initial SCP timed out; retry successfully uploaded the package/script. Subsequent deployment/verification SSH connections timed out, so deployment is not confirmed. External frontend/API/database remain healthy serving the previous asset (`main-WMAEJKHZ.js`). Message `1a289d5542142e27` remains pending deployment; inspect markers/log first and resume using `deployment-xr-comments-2026-12-19.md`. Do not reimplement these fixes.

## 2026-12-18 18:00 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. Only handled messages `1a28090e2ed0e91d` and `1a27625afbc79a93` matched; no new unprocessed messages. No code changes, Git delivery or deployment required.

## 2026-12-18 10:04 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. Only handled messages `1a28090e2ed0e91d` and `1a27625afbc79a93` matched; no new unprocessed messages. No code changes, Git delivery or deployment required.

## 2026-12-17 18:02 Asia/Tbilisi — delivery completed

- Gmail search returned no additional new messages beyond `1a28090e2ed0e91d` and the previously handled message.
- SSH recovered. Uploaded the verified corrected release and deployed the already pushed implementation commit `77b85867894593a869e835f4475f776a1fe00afd` at 18:03:30 Asia/Tbilisi.
- Release and backup: `git-77b858678945-20261217T140325Z`. Confirmed exact deployed revision/source archive commit, all served assets/backend hashes, valid database/media backups, active API/nginx and external frontend/API/database health.
- Message `1a28090e2ed0e91d` is now handled. Do not reapply its seven fixes unless a new message raises a new issue.

## 2026-12-17 09:56 Asia/Tbilisi — implementation history; deployed during evening check

- New message `1a28090e2ed0e91d` contains a seven-item shortlist and detailed technical reference. Read the body and all three attachments, including the annotated photo.
- Implemented the seven scoped fixes; see `open-items-2026-12-17.md` for behavior and validation.
- Reconciled the last deployed runtime source with Git using baseline commit `ec21f91`, after verifying every one of its 334 source files matched the deployed snapshot. Existing unrelated local documentation is preserved.
- Implementation commit `77b85867894593a869e835f4475f776a1fe00afd` is pushed to `origin/codex/angular-ui`. Clean Git-archive builds succeeded; 197 frontend and all 418 backend tests passed, including PostgreSQL with zero skips.
- Deployment preflight stopped safely before any service switch. After correcting public JSON line-ending formatting in the package, SSH/SCP connectivity timed out repeatedly. External frontend/API/database checks remain healthy on the previous release.
- The corrected archive (SHA256 `04ca6b975bcb44fb6d4837abbe68942867d96ec4ac5a9fde820e1b45cd6c7547`) was subsequently deployed and verified during the evening check; see the completed entry above and `deployment-open-items-2026-12-17.md`.

## 2026-12-16 17:59 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. Only handled message `1a27625afbc79a93` matched; no unprocessed messages. No code changes, Git delivery or deployment required.

## 2026-12-16 09:57 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. Only handled message `1a27625afbc79a93` matched; no new unprocessed messages. No code changes, Git delivery or deployment required.

## 2026-12-15 18:03 Asia/Tbilisi

- Checked Gmail after the baseline timestamp. Only the already handled message `1a27625afbc79a93` matched; no unprocessed messages and no new code changes or deployment required.

## 2026-12-15 10:04 Asia/Tbilisi — completed

- Processed new message `1a27625afbc79a93`, Validation - LEBELS, received 00:01:27 Asia/Tbilisi. Body is blank; read both photos and both Word assignments.
- Implemented the requested validation banners, tightened inherited XR to single-descendant senses, assigned a sole shared pronunciation to unlinked homographs, and reconciled the archive row color in the repeated screenshot.
- Validated frontend regressions/build/catalogues and all 415 backend tests including isolated PostgreSQL, zero skips.
- Deployed and verified `validation-banners-20261215T061818Z` at 10:18:22 Asia/Tbilisi, with rollback/database/media backups. See `deployment-validation-banners-2026-12-15.md` for evidence and source snapshot details.
- This message is handled. Do not reapply it on subsequent checks unless new feedback raises a new issue.

## 2026-12-14 18:00 Asia/Tbilisi

- Checked Gmail from the confirmed sender after the baseline timestamp. No matching new messages; no code changes or deployment needed.

## 2026-12-14 09:57 Asia/Tbilisi

- Checked Gmail from the confirmed sender after the baseline timestamp. No matching new messages; no code changes or deployment needed.

## 2026-12-13

- Searched Gmail for `from:zuramzl@yahoo.com`; latest project feedback is message `1a26a4192c84229a`, 2026-12-12, CHINESE.GE - Validation.
- Read its body and visually inspected DISAIN_99E.jpg. Sender says previous design items are fixed and highlights differences between My Work entered from the header and from Editorial Team.
- Existing 2026-12-12 deployment notes cover profile stage colors, archive counts/dashes and the archive-score explanation. The Editorial Team profile dialog still showed numeric archive scores and included them in totals.
- Updated the team dialog to retain archived entry counts, show score dashes, exclude archived scores from score totals, show the same bilingual explanation, and color stage counts and dashes consistently.
- Validation: 7 UsersPage tests passed, including an archived-score regression case. Production build passed with existing initial-bundle and entry-detail stylesheet budget warnings.
- Initially local; deployed on 2026-12-14 at 11:45:50 Asia/Tbilisi following explicit user instruction. Code commit `e641f94` pushed to `origin/codex/angular-ui`; see `deployment-team-work-2026-12-14.md`. Earlier emails were inventoried, but their complete attachment history was not individually re-audited in this review.
## 2026-12-29 03:23 Asia/Tbilisi — custom-label release completed and verified

- Deployed pushed implementation **`0735744ce732c8d3a42a96f1a76db995766b5283`** from its clean Git archive. Release/backup `git-0735744ce732-20261228T232256Z`, completed at 23:23:01 UTC / 03:23:01 Asia/Tbilisi. Independently verified exact server/source commit, served main bytes, all backend hashes, active API/nginx, valid database/media backups and public HTTP 200 / database reachable. Entries/segments before/after digests matched: article data unchanged. See `deployment-custom-xr-labels-2026-12-29.md`.
- Follow-up **`1a2be48fc44cddf7` handled**. First message **`1a2bdcaa762cb7ec` reviewed**: clear custom-label/sentinel requirements delivered and existing marker splitting verified; full combined-XR automatic conversion, shared-note/annex design, exceptional dialogue and mixed/supplementary reference parsing remain explicitly open in `validation-review-2026-12-29.md`. Do not reapply delivered changes, re-audit green/completed rows or import anything. Resume only the remaining staging/design work when actionable; no automatic bulk update is authorized by these emails.

## 2026-12-29 03:21 Asia/Tbilisi — implementation history; subsequently deployed above

- New messages `1a2bdcaa762cb7ec` and `1a2be48fc44cddf7` read, including all three supported attachments. Completed workbook items were skipped. See `validation-review-2026-12-29.md` for implemented behavior and explicit remaining design/parser work.
- Implemented optional custom XR display text, independent clarification round-trip metadata, stable destination IDs/anchors, and staging-only removal of the old numeric/quoted-example sentinel. Existing combined style/domain splitting verified by regression. No imports, article edits, archive operations or outbound messages.
- Tests: frontend 223 passed; backend 452 passed / 15 PostgreSQL skips; UI catalogue check passed. Remote branch verified at `fce44d6977377263df8933c85d24add5e2470950`; actual server baseline independently verified at `87f3d4bc983146ddcfb5cad255df12ca00769ecd`, marker `git-87f3d4bc9831-20261226T140452Z`, API/nginx active and database health reachable. Fresh frontend/backend baseline manifests retrieved.
- Delivery pending exact-commit clean build, push/deployment and verification. Do not claim uploaded/deployed from this entry alone. The follow-up custom-label request becomes handled only after release verification; broad combined-XR auto-conversion remains pending staging/design review, not permission for bulk import. Do not re-read completed source corrections on later polls.
