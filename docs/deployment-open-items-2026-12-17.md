# Open-items Git delivery — 17 December 2026

Status: implementation and Git push complete; deployment pending SSH connectivity.

- Message: `1a28090e2ed0e91d`.
- Baseline reconciliation commit: `ec21f91` (334 files exactly matched the previously deployed source snapshot).
- Implementation commit: `77b85867894593a869e835f4475f776a1fe00afd`, pushed and verified on `origin/codex/angular-ui`.
- All 197 frontend tests passed. All 418 backend tests passed from the clean Git archive, zero skipped, including isolated PostgreSQL save/reopen/transition tests.
- Frontend production build and backend publish succeeded from `tmp/open-items-commit-77b8586`, extracted exclusively from this pushed commit. API product version is `1.0.0+77b85867894593a869e835f4475f776a1fe00afd`.
- Runtime catalogue validation passed: 762 admin / 129 public values. All 301 runtime source files compared between the workspace and Git build match.
- Existing frontend size-budget warnings remain. NuGet restore/publish also reported existing NU1902/NU1903 warnings for Microsoft.Bcl.Cryptography 10.0.2 and Microsoft.Extensions.Identity.Core 10.0.10; dependency versions are unchanged in this scoped delivery.

Resume deployment without reimplementing the seven fixes:

1. Upload `tmp/open-items-77b8586.tar.gz` again; the first upload of the repackaged archive failed during SSH banner exchange.
2. Upload `tmp/zura-20261217/commit-release-lf.sh` as `/tmp/commit-release.sh` if needed. It matches the committed script with Unix line endings (SHA256 `f690b042ed82fbe6d2dfc11ada8ecf731e2c4681f723eca7f2d63789b1814ecd`).
3. Run the committed deployment script with revision `77b85867894593a869e835f4475f776a1fe00afd`, archive `/tmp/open-items-77b8586.tar.gz`, SHA256 `04ca6b975bcb44fb6d4837abbe68942867d96ec4ac5a9fde820e1b45cd6c7547`, and expected previous marker `validation-banners-20261215T061818Z`.
4. Verify successful deployment, exact commit marker, source archive commit ID, served assets/backend hashes, backups and service health before marking the email handled.

Package: `tmp/open-items-release-77b8586`; source archive: `tmp/zura-20261217/source-77b8586.tar` (SHA256 `caf52f36ba29d5a88bc962f4aea516e75b34c602cc286368fcc5e5c19dba51a7`). Main asset: `main-WMAEJKHZ.js`.

Preflight caught a public-catalogue byte-format difference caused by line endings. The package was rebuilt preserving the previously served public JSON byte formatting after verifying that every JSON value matches the clean Git build; no public values changed. The archive hash above is the corrected package. The earlier archive hash beginning `0b601bb7` is superseded.

No service switch occurred: script failures happened before the backup/switch section. Subsequent SSH/SCP attempts timed out, including a retry with two connection attempts. External checks confirmed frontend HTTP 200 still serving `main-GNQ2H625.js`, and API database health `ok` / `reachable`. The server remains on the previous release. The remote log path is `/tmp/open-items-77b8586-deploy.log`.

This receipt is documentation only and does not change the implementation commit selected for deployment.
