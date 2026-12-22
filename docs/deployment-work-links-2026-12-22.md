# Editor work links — December 22 delivery

Deployed and independently verified at **10:15:57 Asia/Tbilisi** (06:15:57 UTC).

- Source request: message `1a29a56b0ad46cdc`, Word assignment's first section. HSK bulk archive/import is a separate pending operation; see [the preflight](hsk1-pilot-preflight-2026-12-22.md).
- Implementation commit: `3081a5385f63d68f79f6f3686f898aca806ed417`, pushed and remote-verified on `origin/codex/angular-ui` before building/deploying.
- Five requested surfaces now link names through stable editor IDs to the existing colleague work/profile summary: home author/editor, message heading, notification Quick View, Editorial Work editor column, and entry author/editor metadata. Conversation-list selection is unchanged. Names retain their colors and use a pointer/hover underline. Unknown IDs remain plain text. Direct links work both before/after directory loading; browser query changes can close the dialog.
- Entry detail now supplies main-author/last-editor IDs. Work-summary/list participation consistently includes creation, main/current editor, score entries, comments and prior entry history, retaining entries when another colleague later edits them. Existing endpoint permissions, score totals and archived-score handling are unchanged.
- All 217 frontend and 424 backend tests passed, zero skips including PostgreSQL. Catalogue check passed (763 admin / 129 public). Frontend production build and backend publish succeeded from clean `tmp/work-links-commit-3081a53`. API product version `1.0.0+3081a5385f63d68f79f6f3686f898aca806ed417`.
- Existing frontend bundle/stylesheet budget warnings and NU1902/NU1903 package audit warnings remain; dependencies were unchanged. No live authenticated browser acceptance is claimed.
- Source archive: `tmp/zura-20261222/source-3081a53.tar`, SHA256 `365079d7a8b221fb22c37d4ee72956fe6dc35451601fe74568b2593137bf9bee`.
- Package: `tmp/work-links-3081a53.tar.gz`, SHA256 `e0e1e84c94b0278f0e12b5706619f877130a32f8fff571092ffe6862e8a4d768`; package directory `tmp/work-links-release-3081a53`.
- Previous release marker `git-46d11b70700e-20261221T140942Z` matched before switch. Used committed release script, preserving protected public catalogue bytes after deep JSON equality checks.
- Release: `/opt/chiniseapp/releases/git-3081a5385f63-20261222T061552Z`.
- Backup: `/opt/chiniseapp/backups/git-3081a5385f63-20261222T061552Z`.
- Release script verified every new served frontend/backend file. Independent checks confirmed exact server/source-archive commit, active API/nginx, valid database/media backups, external frontend/main asset HTTP 200 (`main-37XS2PPT.js`) and API/database `ok` / `reachable`.
- Destination stage counts are unchanged: New Entry 26, ZhReview 22, KaReview 53, Ready 254, Published 10, Archived 12; 377 total. No HSK entries were imported, replaced or archived; no bulk tool ran against the live panel. Only the source-only parser and read-only source/destination queries were used for HSK planning.

The HSK preflight identifies 295 exact source matches, five missing titles, 26 blocked parses and six existing-title conflicts with history/comments/links/media. A direct user decision on the bulk data operation and source/parser review are required before applying it. Existing importer behavior (New Entry, conflict refusal) does not meet the requested new pilot semantics unchanged.

This receipt is documentation only. Runtime source remains the implementation commit above; unrelated workspace documentation was preserved. No email/WhatsApp was sent.
