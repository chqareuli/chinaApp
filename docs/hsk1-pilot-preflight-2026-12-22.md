# HSK 1 pilot — read-only preflight

Source request: message `1a29a56b0ad46cdc`, received December 21 at 20:41:39 UTC. The Word assignment requests editor-name links and a separate pilot data reset/import. XML/JSON and stage-color fixes are confirmed complete.

**No articles have been archived, replaced or imported.** The standing user authorization covers investigating/fixing feedback and deploying tested fixes. Archiving the entire current panel and replacing article content is a new bulk data operation requested in email reference material. It needs a direct user decision on the concrete plan below, plus resolution of the source/parser gaps.

The unchanged attached workbook was read with a typed reader: HSK 1, cells **B6:K35**, 300 nonempty, unique text headwords. Full per-word source cells, source IDs, parser status and destination conflicts are recorded in [the manifest](hsk1-pilot-preflight-2026-12-22.json), including the workbook SHA256. Original workbook and raw source/parser reports are retained under ignored `tmp/zura-20261222`; no workbook was modified or authored.

| Check | Result |
|---|---:|
| Requested HSK 1 headwords | 300 |
| Exact unique legacy source matches | 295 |
| Ambiguous exact legacy matches | 0 |
| Missing exact source titles | 5 |
| Parser proposals, still requiring editorial review | 269 |
| Parser-blocked source articles | 26 |
| Current destination articles | 377 |
| Current active articles that the request would archive | 365 |
| Already archived articles | 12 |
| HSK titles already present in the destination | 6 |

Missing exact titles: **电影院, 那边, 星期日, 星期天, 中学生**. No aliases or new lexical content were guessed. An additional near-title lookup timed out; the exact-match result is complete.

Blocked parser articles: 病, 大, 多, 二, 号, 饺子, 课, 冷, 没有, 哪里, 那个, 钱, 去, 热, 日, 少, 谁, 事, 书, 听, 玩, 下, 这, 这个, 真, 坐. Issues include sense sequences, unassigned prefixes, shared-sense decorations, incomplete/unparsed examples and reference delimiters. Every parsed result also carries the existing staging/editorial-review flag. A parser proposal is not proof of a complete, accepted CHT-review article.

Existing-title conflicts require preserving IDs, comments, links, scores and history:

| Word | Existing ID | Current stage | Comments | Incoming XR rows | Media |
|---|---:|---|---:|---:|---:|
| 和 | 1 | Archived | 6 | 0 | 1 |
| 是 | 61 | Ready | 1 | 6 | 0 |
| 分 | 64 | Ready | 1 | 5 | 0 |
| 点 | 66 | Ready | 1 | 0 | 0 |
| 有 | 584 | GEL-review | 47 | 2 | 0 |
| 贵 | 588 | GEL-review | 2 | 2 | 0 |

Five of these IDs have a legacy-import mapping; 和 #1 does not. A title match alone does not authorize safe replacement. Source lineage and current edited content must be compared; deletion/recreation would risk the references shown above. No automatic replacement was performed.

The requested destination is **CHT-review (ZhReview)** with **ზურა მ., editor ID 1**, not New Entry. The existing importer creates flagged New Entry drafts and refuses headword conflicts; running it unchanged on this request would not satisfy the assignment. Its dry-run can advance sequences and was not run against the live panel. Only the source-only parser was run. No import tool or reset script has been applied.

Before an apply operation:

1. Confirm the bulk archive/import scope directly with the user, after reviewing this manifest.
2. Resolve the five missing source titles and 26 blocked parses without inventing translations or dropping content; review warnings in the remaining proposals.
3. Resolve the six existing-ID cases while retaining comments, history and incoming links. Verify external image/link dependencies before calling the articles complete.
4. Rehearse on a database copy, preserve full rollback/database/media snapshots, verify exact batch membership and assignment to editor 1 / ZhReview, then validate both JSON and TEI/XML downloads using those filters. New Entry must remain excluded.
5. Commit/push any necessary parser/import changes and apply only the reviewed pushed version. Do not touch the rest of the legacy corpus.

Editor-name navigation is implemented independently so this new bulk-data decision does not hold up the authorized UI fix. Comment/archive explanation remains in [comment-archive-behavior.md](comment-archive-behavior.md); no email or WhatsApp was sent.
