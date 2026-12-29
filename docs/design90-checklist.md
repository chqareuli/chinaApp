# DISAIN_90 review and corrections

Source: the owner's annotated DISAIN_90.jpg, reviewed 2 December 2026.
The original headword, Pinyin, and traditional-form editing controls are retained.

1. **Homograph numbering:** group the editable name and derived duplicate-name
   number in one orange badge. Numbering stays computed and is not inserted into
   the stored label. Placeholder text is white.
2. **Annotation controls:** closed homograph/POS rows show their Style/Domain
   and link text; pencil/remove controls only appear when that row is active.
   Existing select values, marker limits, and edit actions are retained.
3. **Annotation positions:** homograph markers follow its name; POS markers
   follow its symbol; unpositioned sense annotations precede the definition;
   example annotations sit between Chinese and Georgian. Annotations with saved
   text offsets remain in the text rather than being repeated in the summary.
4. **Typography:** abbreviations retain bold gray italics. Inline Style and
   Domain use their purple/blue colors; links use bold blue text, underlined only on hover and focus
   (changed 2026-12-29 at the user's request).
   Editable links show their actual reference text rather than a generic label.
5. **Circled points:** keep the saved ①/② characters and newlines intact.
   Add a visual break only for old text that lacks a saved newline before a
   point, avoiding doubled vertical spacing in both editor and preview.
6. **Preview POS order:** remove an old `order: -1` override so Roman number,
   actual stored POS symbol, and annotations stay together in that order.
   Browser geometry confirmed this order on a representative isolated fixture.
7. **Review validation:** NewEntry → ZhReview ignores entirely unused
   placeholder senses/groups/homographs when other valid content exists.
   It does not remove any saved nodes. Empty articles, example-only definitions,
   invalid references, and content-bearing groups without POS remain invalid.
   Published and edits to published articles retain complete validation of all
   nodes. Regression tests cover the review/publication distinction.
8. **Entry-level options:** rename the ambiguous “Entry options” disclosure to
   “სტატიის ნიშნები · 词目标记” and explain its purpose in a tooltip. Existing
   entry-wide annotations and their editing controls remain available.

Verification: 387 backend tests including isolated PostgreSQL integration
tests, 143 frontend tests, and production frontend build. Browser checks used
a separate synthetic fixture containing homographs, several POS groups, empty
placeholders, sense/example annotations, and circled points. The live entry
#632 was not edited during verification.
