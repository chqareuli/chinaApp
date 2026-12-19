# XR save and comment author editing — 2026-12-19

Completed in the combined release `988e3b03338507454c3ea026addbe9b4be73bc33` at 18:07:34 Asia/Tbilisi; see `deployment-feedback-2026-12-19.md`. The morning package below was superseded and must not be deployed. The pending instructions below are historical.

Message: `1a289d5542142e27`, attachment `KOMENTARI_01.jpg`. Public_UI message `1a289d73aa587f1c` was informational only.

Implementation commit: `a5d79f0e2ac0e40cd302b9a3df42d021bc234add`, pushed and verified on `origin/codex/angular-ui`.

The new XR form was including the editor-only `targetSuffix` in the JSON request. The strict API DTO rejects unknown fields, which prevented saving new links. The saved form now contains only API fields; clarification remains in display text and target ranges. Comment text edits are now author-only in both UI and service, including management roles; archive moderation is unchanged.

Validation: 199 frontend tests and 418 backend tests passed, zero skipped, including isolated PostgreSQL and all-role foreign-comment rejection. Runtime catalogue check passed (762 admin / 129 public). Clean Git-archive frontend production build and backend publish succeeded. API product version: `1.0.0+a5d79f0e2ac0e40cd302b9a3df42d021bc234add`. Existing frontend budget and NuGet audit warnings remain; dependency versions were unchanged.

Release artifacts:

- Clean source directory: `tmp/xr-comments-commit-a5d79f0`.
- Source archive: `tmp/zura-20261219/source-a5d79f0.tar`, SHA256 `4957eca6f5c7fe9f705080d05bebbb92fef3bf35222a1c35636d53431d7fa6cd`.
- Package: `tmp/xr-comments-a5d79f0.tar.gz`, SHA256 `258540e4c5c2e2b9263f176471901f4bcb0b5a33ff97d0bcdde40c37f620b1c5`.
- Package directory: `tmp/xr-comments-release-a5d79f0`; main asset `main-ADZQTVN7.js`.
- Deployment script: committed `deploy/commit-release.sh`, normalized to Unix line endings at `tmp/zura-20261219/commit-release-lf.sh`.
- Protected public JSON bytes preserved from the current served baseline after deep comparison verified identical JSON values.

Expected previous marker: `git-77b858678945-20261217T140325Z`. Initial SSH reads verified deployed revision `77b85867894593a869e835f4475f776a1fe00afd`. The first upload timed out, but retrying SCP succeeded: package and script are uploaded to `/tmp/`. Subsequent deployment and read-only verification SSH connections timed out; no deployment completion is confirmed. External HTTP 200 still serves `main-WMAEJKHZ.js`; API reports `ok` and database `reachable`.

Deployment is pending connectivity recovery. First inspect `/tmp/xr-comments-a5d79f0-deploy.log` and current revision/marker to check whether an earlier remote command started. If still on the expected baseline, run the committed script with the implementation SHA, package path/hash above, and expected previous marker. The script uses a deployment lock and baseline checks. Verify exact deployed revision, served assets/backend hashes, backups and service health before marking the message handled. No production test entries were edited.
