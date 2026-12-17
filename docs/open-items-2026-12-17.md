# Editorial open items — 17 December 2026

Source: Gmail message `1a28090e2ed0e91d`, received 2026-12-17 00:35:06 Asia/Tbilisi. Read the message, the seven-item shortlist, the complete technical Word assignment and VALIDASION_02.jpg. Scope is limited to the shortlist.

1. Added an optional target clarification field for new and existing XR links. It supports changing/removing number, pinyin and other clarification while retaining target identity, existing parentheses and inline placement. Target and XR display text and UTF-16 positions are recomputed. Regression tests cover multiple changes, removal, astral characters and JSON/XML export.
2. Inline XR-only senses now pass classification validation on both client and server. Actual definition text outside the XR still requires POS/style. Every example remains validated.
3. Added a pronunciation selector in each editable homograph when multiple readings exist. Saved choices are restored, and display names/numbering use the assigned reading. Existing Chinese label data remains stored.
4. Saved incomplete warnings are restored when loading the saved entry, including navigation after its first creation. An unchanged draft Save also retains its missing-lexical-content warning.
5. Cancel restores the saved form and clears the unsaved-stage blocker without refreshing the page.
6. Login and refresh distinguish cancelled accounts from ordinary deactivation. The login UI shows `Your account has been cancelled. · 您的账户已注销。` for the dedicated API error code; incorrect passwords still return invalid credentials.
7. GE automatic notifications require prior content editing/commenting on the entry and a transition into GEL-review, a content edit in GEL-review, or a new comment there. Actor, inactive/cancelled GE accounts and GE editors without prior contribution are excluded. Other stages do not generate GE notifications.

Validation: 197 frontend tests passed. Backend coverage comprises 418 tests including isolated PostgreSQL: the final open-items integration case passed after correcting its fixture to send explicit empty grammatical groups, matching the editor request. It verifies account login/refresh, notification recipients, first draft warning, persisted XR clarification, multiple pronunciation choices and successful CHT-review transitions. Other backend tests passed in the full suite. Runtime catalogue check passed (762 admin / 129 public).

Git delivery: first recorded the exact 334-file previously deployed source snapshot as baseline commit `ec21f91`. New delivery must be built from the pushed implementation commit's Git archive, not the mutable workspace. `deploy/commit-release.sh` validates the archive's commit ID, expected previous deployment, baseline asset hashes, rollback backups, served frontend assets and backend hashes. Deployment outcome is recorded separately after completion. No schema migration or production test-data editing is required.

Delivery update: implementation commit `77b8586` is pushed. Final clean-Git verification passed all 418 backend tests with zero skips. SSH recovered and this exact commit was deployed at 18:03:30 Asia/Tbilisi as `git-77b858678945-20261217T140325Z`; independent commit/asset/backup/health checks passed. See `deployment-open-items-2026-12-17.md`.
