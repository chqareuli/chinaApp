export function canSearchContent(query: string): boolean {
  const term = query.trim();
  const entryId = /^#[0-9]+$/.test(term) ? Number(term.slice(1)) : 0;
  return (entryId > 0 && entryId <= 2147483647) || /\p{Script=Han}/u.test(query) || (query.match(/\p{L}/gu)?.length ?? 0) >= 2;
}
