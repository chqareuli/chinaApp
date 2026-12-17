import { CrossReference, EditorialMarker, GramGroup, SaveEntryContentRequest, Sense, VocabularyItem } from './entry.models';
import { validationText as text } from '../i18n/entry-validation-messages';

export interface EntryValidationIssue { path: string; message: string; }
export function isReferenceOnlySense(sense: Sense): boolean {
  const valid = (sense.crossReferences ?? []).some(r => ['see','seeAlso','equivalent','antonym','illustration'].includes(r.type) &&
    (r.targets?.length ? r.targets.every(t => (t.targetEntryId ?? 0) > 0) : (r.targetEntryId ?? 0) > 0));
  if (!valid) return false;
  if (!sense.definition.trim()) return true;
  const ranges = (sense.crossReferences ?? []).filter(r => r.placement === 'Inline' && r.textField === 'definition')
    .map(r => ({ offset: r.textOffset ?? -1, text: r.displayText || r.label || '' })).sort((a,b) => a.offset - b.offset);
  let cursor = 0;
  for (const range of ranges) {
    if (range.offset < cursor || !range.text || sense.definition.slice(range.offset, range.offset + range.text.length) !== range.text ||
      sense.definition.slice(cursor,range.offset).trim()) return false;
    cursor = range.offset + range.text.length;
  }
  return ranges.length > 0 && !sense.definition.slice(cursor).trim();
}

export function duplicatePosIssues(content: SaveEntryContentRequest): EntryValidationIssue[] {
  const issues: EntryValidationIssue[] = [];
  function check(groups: {pos:string|null;path:string}[]) {
    const seen = new Set<string>();
    for (const group of groups) {
      const code = group.pos?.trim().normalize();
      if (code && seen.has(code)) issues.push({path:group.path+'/pos',message:text.DuplicatePos});
      if (code) seen.add(code);
    }
  }
  check([...content.gramGroups.map((g,i)=>({pos:g.pos,path:`entry/G${i+1}`})),
    ...content.directPoses.map((p,i)=>({pos:p.pos,path:`entry/POS${i+1}`}))]);
  content.homonyms.forEach((h,i)=>check(h.gramGroups.map((g,j)=>({pos:g.pos,path:`H${i+1}/G${j+1}`}))));
  return issues;
}
export function entryStructureIssues(content: SaveEntryContentRequest, vocabulary: VocabularyItem[]): EntryValidationIssue[] {
  const issues = duplicatePosIssues(content);
  const add = (path: string, message: string) => issues.push({path, message});
  const pos = (value: string | null) => vocabulary.some(v => v.category === 'pos' && v.code === value);
  const style = (markers: EditorialMarker[] = []) => markers.some(m => m.category === 'Style' &&
    vocabulary.some(v => v.category === 'style' && v.code === m.value));
  const xr = (values: CrossReference[] = []) => values.some(r => ['see','seeAlso','equivalent','antonym','illustration'].includes(r.type) &&
    (r.targets?.length ? r.targets.every(t => (t.targetEntryId ?? 0) > 0) : (r.targetEntryId ?? 0) > 0));
  if (!content.pinyins.length) add('pinyins', text.MissingPinyin);
  if (content.homonyms.length === 1) add('H1', text.SingleHomograph);
  if (content.homonyms.length && (content.gramGroups.length || content.directPoses.length || content.senses.length)) add('entry', text.MixedStructure);
  if (!content.homonyms.length && !content.gramGroups.length && !content.directPoses.length && !content.senses.length) add('entry', text.EmptyEntry);
  function senses(values: Sense[], path: string, hasPos: boolean, hasStyle: boolean, hasXr: boolean) {
    values.forEach((s,i) => {
      const sp = `${path}/S${i+1}`;
      if (!s.definition.trim()) { if (!hasXr && !xr(s.crossReferences)) add(sp, values.length === 1 ? text.EmptySense : text.EmptyOwnSense); }
      else if (!hasPos && !hasStyle && !style(s.markers) && !isReferenceOnlySense(s)) add(`${sp}/definition`, text.DefinitionClassification);
      s.examples.forEach((e,j) => {
        const ep = `${sp}/E${j+1}`;
        if (!e.zh.trim()) add(`${ep}/zh`, text.MissingChinese);
        else if (!/[\u3400-\u4dbf\u4e00-\u9fff\uf900-\ufaff\u{20000}-\u{323af}]/u.test(e.zh)) add(`${ep}/zh`, text.ChineseCharacter);
        if (!e.ka.trim()) add(`${ep}/ka`, text.MissingGeorgian);
      });
    });
  }
  function groups(values: GramGroup[], path: string, hasStyle: boolean, hasXr: boolean) {
    values.forEach((g,i) => {
      const gp = `${path}/G${i+1}`;
      if (!pos(g.pos)) add(`${gp}/pos`, text.MissingPos);
      if (!g.senses.length && !xr(g.crossReferences)) add(gp, text.EmptyGroup);
      senses(g.senses, gp, pos(g.pos), hasStyle || style(g.markers), hasXr || (g.senses.length === 1 && xr(g.crossReferences)));
    });
  }
  const rootStyle = style(content.markers);
  senses(content.senses, 'entry', false, rootStyle, false);
  groups(content.gramGroups, 'entry', rootStyle, false);
  content.directPoses.forEach((p,i) => {
    const path = `entry/POS${i+1}`;
    if (!pos(p.pos)) add(`${path}/pos`, text.MissingPos);
    if (!p.senses.length && !xr(p.crossReferences)) add(path, text.EmptyGroup);
    senses(p.senses, path, pos(p.pos), rootStyle || style(p.markers), p.senses.length === 1 && xr(p.crossReferences));
  });
  content.homonyms.forEach((h,i) => {
    const path = `H${i+1}`;
    const ids = h.pinyinIds?.length ? h.pinyinIds : h.pinyinId ? [h.pinyinId] : [];
    const orders = h.pinyinOrders?.length ? h.pinyinOrders : h.pinyinOrder != null ? [h.pinyinOrder] : [];
    if ((!ids.length && !orders.length) || ids.some(id => !content.pinyins.some(p => p.id === id)) ||
      orders.some(order => !content.pinyins.some(p => p.order === order))) add(`${path}/pinyin`, text.HomographPinyin);
    if (!h.gramGroups.length && !h.directSenses?.length && !xr(h.crossReferences)) add(path, text.EmptyHomograph);
    const singleSense = (h.directSenses?.length ?? 0) + h.gramGroups.reduce((sum, g) => sum + g.senses.length, 0) === 1;
    senses(h.directSenses ?? [], path, false, rootStyle || style(h.markers), singleSense && xr(h.crossReferences));
    groups(h.gramGroups, path, rootStyle || style(h.markers), singleSense && xr(h.crossReferences));
  });
  return issues;
}

export function entrySaveIssues(content: SaveEntryContentRequest): EntryValidationIssue[] {
  const issues = duplicatePosIssues(content);
  if (!content.lemma.trim()) issues.push({path:'lemma',message:text.Headword});
  for (const [path,values,maximum,limit,duplicate] of [
    ['pinyins',content.pinyins,6,text.PinyinLimit,text.DuplicatePinyin],
    ['complexForms',content.complexForms,3,text.TraditionalLimit,text.DuplicateTraditional],
  ] as const) {
    if (values.length > maximum) issues.push({path,message:limit});
    const normalized = values.map(v => v.value.trim().normalize().toLowerCase());
    if (new Set(normalized).size !== normalized.length) issues.push({path,message:duplicate});
  }
  return issues;
}
