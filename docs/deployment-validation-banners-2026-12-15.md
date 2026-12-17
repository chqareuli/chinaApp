# Validation banners deployment — 2026-12-15

Processed Gmail message `1a27625afbc79a93` (Validation - LEBELS), received 2026-12-15 00:01:27 Asia/Tbilisi. Read the body and all four attachments: DISAIN_99F.jpg, repeated DISAIN_99E.jpg, the revised scoring/validation assignment and the banner specification. The complete technical DOCX was also downloaded and its Word XML text inspected.

Implemented:

- Persistent, icon-free amber saved-incomplete banner and red blocked-action banner below the editor toolbar, with bold titles and separate reason lines. Target-stage titles and save-failure titles use the runtime bilingual catalogue. Structural locations use readable entry, homograph, group, sense and example labels.
- Shared XR content applies to an empty sense only when that group or homograph contains exactly one descendant sense. Multiple sibling senses require their own definition or valid XR. Client and server enforce the same rule, with distinct bilingual messages.
- A sole entry pronunciation is assigned to unlinked homographs without replacing independent Chinese labels. Existing choices remain intact; multiple available pronunciations require a choice. Save persists inferred links, and entry detail/validation consistently expose the unambiguous assignment.
- Rechecked the repeated My Work image; matched the personal-page archived row and score dashes to the existing team-dialog archive color. Previously deployed count/dash/total behavior is retained.

Validation: 188 frontend tests passed before the last two regression cases were added; final targeted editor/banner/model suite passed 64 tests and profile suite passed 4 tests. All 415 backend tests passed, zero skipped, including isolated PostgreSQL integration tests. Production frontend build, portable backend publish and runtime catalogue checks passed (758 admin / 129 public). Existing bundle and stylesheet size-budget warnings remain. No production entries were edited as tests and no manual live UI acceptance is claimed.

Isolation: before these changes, all backend source files matched the previously deployed approved-a source snapshot. Generated frontend comparisons identified only the expected entry editor, validation messages/catalogues and profile presentation changes. Public language files, dictionary labels, dependencies and schema migrations are unchanged. Existing unrelated local changes remain in the workspace. A complete 334-file source snapshot is saved with this release; this automation did not commit the previously uncommitted deployment baseline to Git.

Deployed at **10:18:22 Asia/Tbilisi** (06:18:22 UTC).

- Release: `/opt/chiniseapp/releases/validation-banners-20261215T061818Z`.
- Backup: `/opt/chiniseapp/backups/validation-banners-20261215T061818Z` (frontend, backend, deployment markers, valid PostgreSQL dump and media archive).
- Previous marker: `team-work-20261214T074549Z`.
- Main asset: `main-GNQ2H625.js`.
- Package SHA256: `aea97a7bd3905db75d9c89d631a7635967d891888d0a5e78813cb8d4d63ce8ac`.
- Deployment script: `tmp/deploy-validation-banners-20261215.sh`; server log: `/tmp/validation-banners-20261215.log`.

Verified previous frontend/backend hashes before switching, every new served frontend asset byte for byte, and every published backend file hash. Rollback protection was enabled. Independent post-deployment checks confirmed the release marker, backups, active API/nginx, external frontend HTTP 200 serving the new main asset, and database health `ok` / `reachable`.
