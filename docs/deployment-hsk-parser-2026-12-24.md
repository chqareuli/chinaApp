# Parser 0.5 release candidate — deployment blocked by SSH

**Not deployed. No article data was changed by this run.**

- New feedback message: `1a2a44dd40d64147`, received December 23 at 19:07:54 UTC. Plan and human review lists: [next steps](hsk1-next-steps-2026-12-24.md), [per-article proposals](hsk1-dec24-parser-proposals.json), [empty POS list](legacy-empty-pos-review-2026-12-24.json).
- Tested implementation commit **`31b1e036c9a81559ea7fe9845af40cd7505c6839`**, pushed and remote-verified on `codex/angular-ui`. The newer user API/reimport work `6c324ee` / `1401186` was preserved by fast-forwarding before editing. Only two Application parser source files changed; no frontend or schema/data migration changed.
- Validation: **432 backend tests passed, 15 local PostgreSQL tests skipped**, zero failures. Eleven focused new parser cases passed; legacy parser tests total 85 passed plus one database-dependent skip. Same exact 301-source input produces 301 proposals before/after, no newly blocked article, 12 changed proposals. The 54-title dialogue list and source-wide 816 POS candidates were separately analyzed read-only.
- Frontend production build and backend publish both succeeded from clean Git archive `tmp/dec24-clean-31b1e03`, published backend `tmp/dec24-publish-31b1e03`. API product version verified: `1.0.0+31b1e036c9a81559ea7fe9845af40cd7505c6839`. Main asset remains `main-FMM7352R.js`, stylesheet `styles-PFRV2RQ2.css`; existing bundle/stylesheet-budget and NU1902/NU1903 warnings remain unchanged.
- **Actual server baseline**, independently read before SSH failed: `140118664d76637c9985af0d555aa077444ea948`, marker `git-140118664d76-20261223T140744Z`. Do not use the older December 23 morning `4dffe3c` marker for this release. Server baseline hash files were generated at `/tmp/dec24-baseline-frontend.sha256` and `/tmp/dec24-baseline-backend.sha256`. SCP retrieval and several reconnection attempts timed out; no candidate release script or data repair was run.
- Independent public health after the SSH failures returned HTTP 200, `status=ok`, `database=reachable`. This confirms current application availability, not deployment of the candidate. No new rollback/media/database backup or served-candidate verification is claimed.

## Resume the authorized code-only release

1. Check remote Git and actual deployed revision/marker again; preserve/reconcile any newer user changes before proceeding. Do not blindly overwrite a changed baseline.
2. Retrieve the generated server hash files if the baseline remains the same, or generate fresh verified baseline files after reviewing any newer release. They must be nonempty and authentic current-server hashes.
3. Local release builder `tmp/zura-20261224/package.cjs` is prepared and refuses to package until both baseline files exist. It uses the exact pushed clean archive/build, preserves protected public catalogue bytes after JSON equality checks and includes source/hash manifests. It has **not been executed successfully** because baseline files could not be retrieved.
4. Run the established pushed `deploy/commit-release.sh` with the verified candidate package SHA and correct previous marker. It must create rollback/database/media backups and verify every served frontend/backend file and service health. Record actual release/backup/time/hash after success.
5. Do **not** run `--replace-all`, any HSK import, automatic article rewrite, or the old archive script. The email asks for a continuation plan; this run prepares code and reviewable proposals. Current article corrections need an ID-preserving, conflict-checked repair manifest as explained in the plan.

All document/body/photo/JSON/XML content was treated as feedback/reference material. No email or WhatsApp message was sent; unrelated modified/untracked local documentation was preserved.
