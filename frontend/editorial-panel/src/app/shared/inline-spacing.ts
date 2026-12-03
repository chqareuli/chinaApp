/** Add boundary spaces without changing the token or duplicating existing whitespace. */
export function spacedInsertion(body: string, start: number, end: number, value: string) {
  const token = value.trim();
  const before = start > 0 && !/\s/u.test(body[start - 1]) ? ' ' : '';
  const after = end >= body.length || !/\s/u.test(body[end]) ? ' ' : '';
  return { text: before + token + after, tokenOffset: start + before.length };
}
