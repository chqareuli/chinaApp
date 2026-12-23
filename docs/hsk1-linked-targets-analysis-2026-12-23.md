# HSK 1 — linked article import feasibility

Read-only analysis requested directly by the user after the parser review. No import, source edit, stage change or deployment performed.

## Verified first-level scope

Input: the December 23 parser 0.4 report, 294 proposed articles from the 295 exact source matches for the supplied HSK 1 list. The blocked 没有 article has no proposal and is excluded from this graph; reference extraction limitations and future editorial changes can alter the totals. Ordinary example words are not included: only structured cross-reference targets at entry, homograph, POS, sense and example scopes are counted.

| Measure | Count |
|---|---:|
| Structured reference target occurrences | 717 |
| Distinct target titles | 680 |
| Targets within the 295 matched HSK source titles | 40 |
| Targets outside that HSK source set | 640 |
| Outside targets already in the current panel | 26 |
| Of those, currently archived | 26 |
| Outside targets found uniquely in the old source, absent from current panel | 599 |
| Outside targets without an exact old-source title or current-panel match | 15 |
| Ambiguous exact old-source title matches | 0 |

The 599 are source-title candidates, **not parsed or validated articles**. This analysis verified existence/identity only. No assertion is made that they can all be imported without editorial repair. Current panel read contained 379 entries, including the previously archived 377 and two drafts; none was altered.

Exact unresolved target strings: 一下子, 上有老, 下有小, 个人数字助理, 以眼还眼, 全景宽银幕电影, 可视电话, 台式机, 对不住, 方舱医院, 有钱有势, 汽水, 电视电影, 里边儿, 鸡蛋羹. An exact-title miss is not proof that an article is absent: spelling, aliases and punctuation in compound titles need review. In particular, the parser currently splits the reference 上有老,下有小 into two targets in 下 and 小. The old source may intend one compound headword; do not create two placeholder articles or claim this is resolved without checking its source identity.

## Implementation approach

The panel already renders structured references as links when `targetEntryId` is resolved. `tools/LegacyImport/Program.cs` already creates the batch's entry rows before resolving cross-reference targets, so references between members of the same batch can work regardless of order. Its existing New Entry/conflict behavior still does not meet the separate HSK pilot assignment and must be adapted/rehearsed before use.

1. Build an explicit source-ID manifest for HSK entries and their linked target articles. Reuse existing destination IDs only after checking source lineage and preserving comments, history, media and incoming links. The 26 existing archived targets must not be duplicated by title alone.
2. Parse and review the 599 new candidate articles, resolve the 15 naming cases and the missing HSK source cases. Keep unresolved cases in an explicit report; never invent article text or assign a guessed target ID.
3. On an isolated database copy, create or safely map every reviewed destination entry first. Then resolve links using the final source-ID → destination-ID mapping in a second pass. This handles forward references and cycles and avoids reliance on import order.
4. Verify every intended clickable target exists, that navigation/permissions work, and that JSON/TEI preserves target identity. Archived targets are preserved records; whether to retain their archive status or include them as reviewed supporting articles is a separate batch-stage choice. Public dictionary navigation additionally requires the target's public visibility; creating a CHT-review article alone does not publish it.
5. Apply only the reviewed manifest with database/media backups and the Git-only release procedure. The current read-only analysis does not perform this apply operation.

For **all** links to remain navigable after opening supporting articles, recursively inspect their targets too. Use visited source IDs and explicit cycle detection so repeated/circular links do not create duplicate imports. The first-level 599 is not the total recursive import size; that closure has not been measured and could cover a much larger portion of the dictionary. Review the eventual closed manifest before a bulk apply.

Detailed local read-only evidence is retained under ignored `tmp/zura-20261223`: `link-analysis.json`, `link-source-matches.json`, `link-destination.json` and the source lookup SQL. A second optimized lookup retry timed out; the first complete read-only query returned all 680 source match results and is the basis of the counts above.
