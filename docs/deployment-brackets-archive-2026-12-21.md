# XR brackets, archive flow and structure frames

Deployed and independently verified at **10:13:11 Asia/Tbilisi** (06:13:11 UTC), December 21, 2026.

- Handled message: `1a294db1976c6edf`, Validation, received December 20 at 19:08:20 UTC. Read full original Word assignment and its archive/layout screenshots. Previously confirmed items were not reopened.
- Implementation: `cfa101b21130f3a4dc9a3127447bcf84f93f9a4e`, pushed and remote-verified on `origin/codex/angular-ui` before release build.
- XR editor repairs missing/repeated outer brackets on edit/save and preserves target identities/text and UTF-16 offsets. The inline renderer checks the opening and closing brackets independently. Export regressions verify the closing parenthesis is after `ref` but inside `xr`, with correct linked text/lengths. No bulk production content rewrite was performed; existing malformed XR source is corrected when its XR is edited/saved.
- Archive failure was an HTTP contract mismatch (DELETE `/comments/{id}` versus POST `/comments/{id}/archive`). The frontend now uses the existing archive endpoint. Archived comments remain visible with an Archived badge, read-only, preserving author/reply context. Archive is idempotent. Authors may archive own comments; Chief Editor, Deputy Chief Editor and Super Admin may archive others. Other editors cannot archive foreign comments. Restore is not exposed; bilingual UI help explains purpose, permissions, visibility and restore availability.
- Root direct grammar/sense wrappers lose the orange border/padding; real homographs retain orange frames. Multiple root senses sharing markers/XR get a shared purple frame; nested POS/sense/example frames remain.
- Validation: all 213 frontend and 423 backend tests passed, zero skips, including isolated PostgreSQL own/foreign archive permission and retained text/status tests. Runtime catalogues passed: 763 admin / 129 public. Clean frontend production build and backend publish succeeded. Existing bundle/stylesheet size warnings and NU1902/NU1903 package audit warnings remain; dependency versions were unchanged.
- Styles compiled successfully. A representative local browser preview was attempted but localhost access timed out; file navigation was blocked by browser policy and was not bypassed. No completed browser visual acceptance or live role-by-role production test is claimed.
- Clean source: `tmp/brackets-commit-cfa101b`; API product version `1.0.0+cfa101b21130f3a4dc9a3127447bcf84f93f9a4e`.
- Source archive: `tmp/zura-20261221/source-cfa101b.tar`, SHA256 `3badc3844d9d1df1bbae90f765741d9822a394b712da3a14c6763bcaeb889455`.
- Package: `tmp/brackets-cfa101b.tar.gz`, SHA256 `abf2303dae7de6ab247f7350632aba4f52aea5d9eab40a45c8e1672bedca4f36`; package directory `tmp/brackets-release-cfa101b`.
- Committed `deploy/commit-release.sh` checked previous baseline `git-988e3b033385-20261219T140730Z`, protected public JSON bytes, backups, services and every new served frontend/backend file. Public catalogue bytes were preserved after deep JSON equality checks against clean build output.
- Release: `/opt/chiniseapp/releases/git-cfa101b21130-20261221T061306Z`.
- Rollback/database/media backup: `/opt/chiniseapp/backups/git-cfa101b21130-20261221T061306Z`.
- Independent verification: deployed revision and source archive commit equal implementation SHA; API/nginx active; database dump catalogue and media archive valid; external frontend and `main-LXAQOM4Z.js` HTTP 200; API/database `ok` / `reachable`.

This documentation receipt does not change the runtime implementation commit. Existing unrelated local documentation was preserved.
