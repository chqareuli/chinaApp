import fs from "node:fs";
import path from "node:path";
import ts from "../frontend/editorial-panel/node_modules/typescript/lib/typescript.js";
import { parseTemplate } from "../frontend/editorial-panel/node_modules/@angular/compiler/fesm2022/compiler.mjs";
const records = new Map();
const useful = (t) =>
  t &&
  /[A-Za-z\u10a0-\u10ff\u3400-\u9fff]/u.test(t) &&
  t.length < 1800 &&
  !/^\s*(https?:|\/|:host|\.|#|SELECT |INSERT |UPDATE |DELETE |CREATE |ALTER )/i.test(
    t,
  ) &&
  !/[{}][^{}]*[:;]/.test(t);
function add(raw, file, line, kind) {
  const text = raw?.replace(/\s+/g, " ").trim();
  if (!useful(text) || text.includes("(?") || /\\[dsw]/.test(text)) return;
  const key = kind + "\0" + text;
  let r = records.get(key);
  if (!r) {
    const bits = text.split(/\s*·\s*/);
    r = {
      id: "",
      kind,
      current: text,
      english: /[A-Za-z]/.test(bits[0]) ? bits[0] : "",
      chinese: bits
        .slice(1)
        .filter((s) => /[\u3400-\u9fff]/u.test(s))
        .join(" · "),
      correction: "",
      occurrences: [],
    };
    records.set(key, r);
  }
  r.occurrences.push({ file: file.replaceAll("\\", "/"), line });
}
function html(text, file, base = 0) {
  const tree = parseTemplate(text, file, { preserveWhitespaces: false });
  const seen = new Set();
  function visit(n) {
    if (!n || seen.has(n)) return;
    seen.add(n);
    const line = base + (n.sourceSpan?.start.line ?? 0) + 1;
    if (n.constructor?.name === "Text") add(n.value, file, line, "interface");
    for (const a of n.attributes ?? [])
      if (/^(title|placeholder|aria-label|label|alt)$/.test(a.name))
        add(
          a.value,
          file,
          base + (a.sourceSpan?.start.line ?? 0) + 1,
          "interface",
        );
    if (n.value?.source)
      for (const m of n.value.source.matchAll(/(['"])(.*?)\1/g))
        add(m[2], file, line, "dynamic");
    for (const key of ["children", "branches", "cases"])
      for (const c of n[key] ?? []) visit(c);
    for (const key of ["placeholder", "empty", "loading", "error"])
      if (n[key]) visit(n[key]);
  }
  for (const n of tree.nodes ?? []) visit(n);
}
function walk(dir) {
  for (const e of fs.readdirSync(dir, { withFileTypes: true })) {
    if (["bin", "obj", "Migrations", "node_modules"].includes(e.name)) continue;
    const file = path.join(dir, e.name);
    if (e.isDirectory()) walk(file);
    else if (/\.(html|ts|cs)$/.test(file)) {
      const source = fs.readFileSync(file, "utf8");
      if (file.endsWith(".html")) html(source, file);
      else if (file.endsWith(".ts") && !file.endsWith(".spec.ts")) {
        const sf = ts.createSourceFile(
          file,
          source,
          ts.ScriptTarget.Latest,
          true,
        );
        function visit(n) {
          if (ts.isStringLiteralLike(n) || ts.isTemplateExpression(n)) {
            const line =
              sf.getLineAndCharacterOfPosition(n.getStart(sf)).line + 1;
            const raw = ts.isTemplateExpression(n)
              ? n.getText(sf).slice(1, -1)
              : n.text;
            if (
              raw.includes("<") &&
              raw.includes(">") &&
              /template\s*:/.test(n.parent.getText(sf).slice(0, 30))
            )
              html(raw, file, line - 1);
            else if (
              /\s|[\u10a0-\u10ff\u3400-\u9fff]/u.test(raw) ||
              /^(Save|Cancel|Delete|Edit|Close|Active|Blocked|Cancelled|Error|Warning|Supervisor|Editor|Published|Ready|Archived)$/.test(
                raw,
              )
            )
              add(raw, file, line, "dynamic");
          }
          ts.forEachChild(n, visit);
        }
        visit(sf);
      } else if (file.endsWith(".cs")) {
        for (const m of source.matchAll(/\$?"((?:\\.|[^"\\\r\n])*)"/g)) {
          if (
            /\s|[\u10a0-\u10ff\u3400-\u9fff]/u.test(m[1]) &&
            /throw new|return (BadRequest|NotFound|Conflict|Problem)|message\s*=|errors\.Add/i.test(
              source.slice(Math.max(0, m.index - 220), m.index),
            )
          )
            add(
              m[1],
              file,
              source.slice(0, m.index).split("\n").length,
              "backend-message",
            );
        }
      }
    }
  }
}
walk("frontend/editorial-panel/src/app");
walk("src");
for (const item of JSON.parse(
  fs.readFileSync(
    "frontend/editorial-panel/tools/real-vocabularies.json",
    "utf8",
  ),
))
  add(
    item.code + " · " + item.label,
    "frontend/editorial-panel/tools/real-vocabularies.json",
    1,
    "controlled-vocabulary",
  );
let i = 0;
const rows = [...records.values()]
  .sort(
    (a, b) =>
      a.kind.localeCompare(b.kind) || a.current.localeCompare(b.current),
  )
  .map((r) => ({ ...r, id: "UI-" + String(++i).padStart(4, "0") }));
const out = {
  description:
    "Source catalogue for editorial English-Chinese review. Interface/dynamic literals and backend message candidates; some dynamic entries include technical text and require human review. Article content and secrets are excluded.",
  generated: "2026-12-03",
  total: rows.length,
  items: rows,
};
fs.writeFileSync(
  "docs/ui-text-catalog.json",
  JSON.stringify(out, null, 2) + "\n",
);
const escape = (s) => s.replaceAll("|", "\\|").replaceAll("<", "&lt;");
fs.writeFileSync(
  "docs/ui-text-catalog.md",
  "# Interface text review catalogue\n\nGenerated from frontend templates, component strings and backend messages. Dynamic/backend candidates may contain technical text. Edit the Correction column or the JSON correction field; IDs and source locations allow changes to be applied accurately. Dictionary article text and credentials are excluded.\n\n| ID | Kind | Current text | Correction | Source |\n|---|---|---|---|---|\n" +
    rows
      .map(
        (r) =>
          `| ${r.id} | ${r.kind} | ${escape(r.current)} | | ${r.occurrences.map((o) => o.file + ":" + o.line).join("; ")} |`,
      )
      .join("\n") +
    "\n",
);
console.log(
  JSON.stringify({
    texts: rows.length,
    kinds: rows.reduce((a, r) => ((a[r.kind] = (a[r.kind] ?? 0) + 1), a), {}),
  }),
);
