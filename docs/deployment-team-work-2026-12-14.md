# Team work summary deployment — 2026-12-14

Deployed the Editorial Team work-summary fix at 11:45:50 Asia/Tbilisi (07:45:50 UTC).

- Code commit: `e641f94`, pushed to `origin/codex/angular-ui`.
- Archived entry counts remain visible; archived score cells show dashes in the archive stage color. Score totals exclude archived scores and the existing bilingual archive-score explanation is shown.
- Seven UsersPage tests passed, including archived counts, score dashes and totals. Production build passed with existing bundle/style budget warnings.
- Compared generated JavaScript with the previous release after normalizing hashed import filenames: only the UsersPage bundle's content changed. Runtime translations and global styles are unchanged.
- Deployment verified every previous baseline asset hash before switching, backed up the previous frontend, checked every new served asset byte for byte, and verified API/database health and unchanged backend assembly hashes.
- Release: `/opt/chiniseapp/releases/team-work-20261214T074549Z`.
- Backup: `/opt/chiniseapp/backups/team-work-20261214T074549Z`.
- Package SHA256: `a07c8431813088af466d79d75ae9fda6b78e3784055e921b0dd04579192132e0`.
- Main asset: `main-XOV2HESV.js`; UsersPage: `chunk-C_QLSIgY.js`.
- No manual live browser verification was performed.
