import { canSearchContent } from './content-search';
describe('Entry content search threshold', () => {
  it.each(['中', '测试', 'ab', 'ქა', 'a-b', '#680', ' #000680 ', '#2147483647'])('accepts %s', (value) =>
    expect(canSearchContent(value)).toBe(true),
  );
  it.each(['', 'a', 'ქ', '12', 'a1', '!?', '#0', '#2147483648', '#', '#-1', '#1.2'])('does not search for %s', (value) =>
    expect(canSearchContent(value)).toBe(false),
  );
});
