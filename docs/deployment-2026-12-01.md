# Compact editor deployment — 1 December 2026

The current working tree was built and deployed to the editorial server at
178.104.138.129 on 1 December 2026 at 10:42:11 UTC (14:42:11 Asia/Tbilisi).
It includes the compact article body, inline homograph names, click-activated
row tools, existing vocabulary selections and structural limits, and the
original lexical header. Existing backend, legacy parsing, and reference fixes
in this working tree were included in the release.

Validation before deployment:

- Frontend: 141 tests passed.
- Backend: 384 tests passed, including all seven PostgreSQL integration tests
  using isolated local databases; no tests skipped.
- Production frontend build and backend publish succeeded.
- The PostgreSQL integration test for reference visibility was aligned with
  the existing visibility policy; forbidden writes remain covered.

Release directory:
`/opt/chiniseapp/releases/compact-editor-20261201T104207Z`.

Backup directory:
`/opt/chiniseapp/backups/compact-editor-20261201T104207Z`.
The deployment script created database, media storage, backend, and frontend
backups before switching the application. Server configuration and the media
storage symlink were preserved. No database schema migration was applied.

Package SHA-256:
`43d35c09577f0a487373041249e686c018c1aa847025df8c90f30a2a18710ec9`.
The package was built from base commit
`19d69c82eedc1b85f6c08c8372ac0e341d488d88` plus the working-tree changes.

Post-deployment checks confirmed the API/database health endpoint, the new
frontend entry point `main-PZBJOALB.js`, and byte-for-byte served frontend
assets. An external unauthenticated entries request returned HTTP 401.
An additional redundant SSH inspection was blocked by a tool usage limit
after successful deployment and external health verification.

Generated bundles, database backups, temporary QA files, and credentials are
excluded from Git.
