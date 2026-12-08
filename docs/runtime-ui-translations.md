# Runtime interface translations

The Angular application reads deployment-editable JSON from `frontend/editorial-panel/public/i18n/` before creating route components. The files contain plain display text keyed by stable IDs. Templates, accessible labels, placeholders, route titles, frontend notices and known server validation messages use this catalogue.

## Files

| File | Purpose |
| --- | --- |
| `admin.json` | Complete admin interface, retaining the existing combined `English · 中文` display format and existing Georgian messages until reviewed. |
| `site.ka.json` | Default public interface. |
| `site.en.json` | Public English translations; empty values fall back to the default public text. |
| `site.zh.json` | Public Chinese translations; empty values fall back to the default public text. |
| `languages.json` | Language selector names and accessible label. |
| `dictionary-labels.json` | Fixed dictionary cross-reference prefixes. These are article conventions, not interface translations. |
| `server-source.json` | Original server UI message patterns used to match API errors and controlled audit descriptions. Change their display translations in `admin.json`, retaining the original matching patterns. |

English and Chinese public translations have not been supplied yet. The language selector appears when an additional catalogue contains a nonempty translation. Partial translations are supported; untranslated strings retain their default text. The selected public language is remembered locally and does not change the bilingual admin interface. Article definitions, Chinese/Georgian examples, names, comments, reference materials and database vocabularies are not passed through the interface translator.

## Translator workflow

From the repository root:

```powershell
node tools/ui-catalog.mjs export admin docs/admin-ui-translations.json
node tools/ui-catalog.mjs export site.en docs/site-english-translations.json
node tools/ui-catalog.mjs export site.zh docs/site-chinese-translations.json
```

In a review file fill only `translation`. For the admin catalogue put the complete combined English/Chinese wording in that one field. Preserve `id`, `currentText` and `occurrences`. Keep placeholders such as `{p0}` or `{maximum}` unchanged. The source index is `docs/ui-translation-source.json`; some messages appear only in specific roles, errors or optional sections.

Apply a completed review file and check the result:

```powershell
node tools/ui-catalog.mjs import admin docs/admin-ui-translations.json
node tools/ui-catalog.mjs check
```

Use `site.en` or `site.zh` instead of `admin` for a public language. Imports validate the entire input before writing and ignore blank translation fields. They reject unknown/duplicate IDs and changed placeholders.

Existing display values may also be edited directly in the runtime JSON files. Keep keys stable. Put new interface text in the appropriate catalogue and reference it with `uiText(key, parameters)`; add its source location to the review index. UI constants that are loaded eagerly use getters so they also reflect the downloaded catalogue.

## Deployment and fallback

Once an updated JSON file is published at its existing `/i18n/` URL, a page reload reads it without rebuilding JavaScript. Save changes in Git and use the established deployment workflow so a later release does not overwrite server-only edits. Adding/removing code references still requires a normal build.

The shipped default catalogues are also bundled for offline/error fallback. Empty translations, unavailable/invalid JSON and entries with missing/renamed placeholders cannot break startup. JSON translations are rendered as escaped text, never HTML. API error localization preserves HTTP status and validation property names and does not alter successful response data or stored records. Dates retain formatting syntax in code and use the selected locale on public article pages.

Verification covers runtime overrides, eager labels, interpolation, invalid/offline files, independent public/admin languages, protected dictionary prefixes, error payloads and language selection after navigation. A static-server browser check changed only built JSON assets while keeping the compiled JavaScript unchanged and verified public language switching and unchanged dictionary content.
