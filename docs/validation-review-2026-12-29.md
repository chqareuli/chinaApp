# December 28 feedback reviewed December 29

Sources: Gmail `1a2bdcaa762cb7ec` (2026-12-28 17:54:33 UTC), its original XLSX, DOCX and combined-XR text attachment; follow-up `1a2be48fc44cddf7` (20:12:58 UTC). Originals were downloaded read-only under ignored `tmp/zura-20261229/`. No emails were sent.

## Implemented

- The XR editor has an optional **ბმულზე ნაჩვენები ტექსტი** field. Select the existing destination article first; the label can differ from its lemma. Blank uses the selected lemma. Example: select **飞行**, type **飞行记录仪**, choose seeAlso. The destination remains the selected entry ID.
- Existing custom labels survive opening and saving, including labels starting with the destination lemma. Clarification remains a separate editor field. Optional `targets[].clarification` metadata in the existing JSON attributes preserves that distinction after reload; `displayText` retains the entire visible target text, including its clarification, for compatibility with existing rendering/export. No database schema migration is required. Existing metadata-free suffixes separated from the lemma by whitespace remain editable.
- Editing a label retains an existing segment anchor for the same destination and clears that anchor when changing destination. The UI-only form controls are excluded from the API reference object.
- JSON/TEI retain custom visible text and the destination ID. A persistence/serialization regression uses **黑匣子 → 飞行**, label **飞行记录仪 II 2**. Tests use fixtures, not a new live article/import.
- Complex staging proposals remove the legacy **丶** sentinel from Chinese examples only when followed by a digit or quotation mark. Raw source remains unchanged; real occurrences such as **丶字** remain. This does not rewrite current entries.
- Comma-separated style/domain labels already split and trim correctly. A regression verifies **【解，物】 〈成 , 俚〉** produces four markers. No duplicate implementation or source correction was made.

## Reviewed scope and remaining decisions

- Workbook: read typed cell values, completion flags, notes and colors. Completed/green items are not new repair instructions. Source text in this workbook is a December 24 snapshot, not proof of current production content. Do not rerun old corrections.
- Combined-XR material mixes simple label/destination pairs, several aliases to one destination, pinyin variants, nested illustration links, suffixes and multiple destinations. The new editor supports explicit custom-label authoring. **Automatic parser conversion of the full combined-XR list is not completed**; it needs staging-only classification and destination resolution, preserving ambiguous cases for review. Never assume that the displayed form exists as its own article. No imports or bulk replacements were run.
- Chinese inside Georgian definitions (e.g. 外甥打灯笼,照舅, 忌讳, 蠡, 阳春白雪, 永嘉, 术数, 藏头诗, 子午卯酉) is intentional per the new notes. Do not automatically move those fragments into examples. Existing staging display cleanup already removes neutralizing underscores; no live rewrite was requested here.
- Shared notes across meanings (**一把手**, and the already discussed **一**) need an agreed placement/model; do not silently assign them to one sense.
- Annex destinations such as **中国历史年代简表** need a future annex/page model and ID routing. No placeholder entry or broken link was created.
- **略知一二** has a special quoted dialogue; the author explicitly requests discussion/manual correction. Do not force a guessed split. **呵** is marked completed in the workbook; do not reopen it based on the old error column.
- Supplementary-character reference **𬨎** and mixed Latin/Han **X射线** require dedicated parser review beyond the already supplementary-aware example boundary scanner. Not claimed fixed by this release.
- Unfinished/removed source entries must remain excluded from any future import. In particular **采** is marked unfinished, and **天作孽，犹可违；自作孽，不可活** is not authorization to restore an unfinished article.

Validation: 223 frontend tests passed; 452 backend tests passed, 15 PostgreSQL integration tests skipped because the test database was not configured. UI catalogue check passed. Production clean-build/deployment evidence is recorded separately. This report does not claim authenticated browser acceptance or live article data changes.

## Parser 0.7 — combined references and reading variants (2026-12-29)

- Parser-only change; no import, no rewrite of live entries. Compared on all 91,856 source rows: 50 more articles parse, none newly blocked, 958 proposals changed (825+ are only NBSP → space in header readings/forms). Of the 301 live entries only **一** would parse differently ({შენიშვნა} is no longer added as a pronunciation).
- `(ასევე_ _飞行记录仪 იხ. 飞行)` **before the first part of speech** becomes one seeAlso link: shown 飞行记录仪, target 飞行. A sense number or reading of the target becomes `clarification`. Several shown words share the target; later targets after a comma open themselves. Issue code `CombinedReferenceJoined` marks each one for review. Combined references inside definitions and examples are **not** converted; they still show the text with a working `იხ.` link.
- A link before the first homograph is kept as an entry-level link. ɡ/g, •/·, NBSP and a missing space before a homograph number no longer create a second pronunciation. `{水火 1} shuǐ-huǒ` links to that reading. `〈…〉` inside `《…》` stays in the title.
- Still manual in the old source: **呵** (seven readings, limit six), **十之一**, **塞音**, **荨麻疹**, **瘌**.

## Parser 0.8 — combined references inside the text (2026-12-29)

- `(იგივეა, რაც_ _X იხ. Y)`, `(ასევე X იხ. Y)`, `იგივეა, რაც X (იხ. Y)` and the `იხ.` / `ანტ.` forms are now also joined inside definitions and example translations: shown X, target Y, no underscores left in the text. `ანტ.` is written as `იხ. ანტ.`.
- Without underscores X must contain Y; otherwise the links stay separate. The parser does not check that article Y really contains X: a few joined links (e.g. **剃刀** → 安全) fail that check and must be listed for the editor before any bulk import.
- Compared on all 91,856 source rows: 290 more links joined, none newly blocked, no other proposal changed except **歼击机** (`战斗机〈旧〉驱逐机` stays two words).
- Six demonstration articles were added to production as `new_entry` with `tools/LegacyImport` (source system `combined-links-demo-20261229`, entries 1288–1293): 可变, 面包渣儿, 时光, 变动, 黑匣子, 飞行.

## Parser 0.9 — brackets around inline references (2026-12-29)

- In `(ფოტო. იხ. სურ. X)` the closing bracket ends the note, so it is no longer part of the link (190 source rows change, only in the link's display text; nothing newly blocked).
- The panel and public page no longer draw an extra bracket around a link that already stands inside a wider round bracket. Links without any bracket still get a visual pair.

## Parser 0.10 and the article note (2026-12-30)

- `{შენიშვნა}` (only 一 and 一把手 in the old database) is stored as a note about the whole article. It is edited under Entry Markers and shown above the article structure in the panel and on the public page. In the database it is the only `definition` segment without a parent, so no migration is needed.
- A client that sends no `note` keeps the stored note; an empty string removes it.
- A headword with commas of its own (挂羊头,卖狗肉) keeps its pinyin and traditional form whole when they contain the same number of separators: 320 rows, 318 of them not in the "new" state.
- `(ასევე 拖布_ ， _墩布)`: underscores around a comma no longer cut the reference list short, and a comma left before a definition is removed.
- Full comparison over 91,856 rows: nothing newly blocked; 一把手 and 天作孽,犹可违;自作孽,不可活 are no longer blocked.
- Known remainder: 栲栳, 驼鹿 (rare characters outside the basic range) and 叹号 (nested brackets) still leave a stray bracket in the definition.
