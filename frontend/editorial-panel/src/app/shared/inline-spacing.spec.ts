import { spacedInsertion } from './inline-spacing';

describe('spacedInsertion', () => {
  it('separates a token from adjacent text and gives its actual annotation offset', () => {
    expect(spacedInsertion('左右', 1, 1, 'იხ. 是')).toEqual({ text: ' იხ. 是 ', tokenOffset: 2 });
  });
  it('keeps existing whitespace without doubling it', () => {
    expect(spacedInsertion('左 右', 2, 2, 'ჩვეულ. ')).toEqual({ text: 'ჩვეულ. ', tokenOffset: 2 });
    expect(spacedInsertion('左 右', 1, 1, 'ჩვეულ. ')).toEqual({ text: ' ჩვეულ.', tokenOffset: 2 });
  });
  it('keeps a typing space at the end without a leading space at the start', () => {
    expect(spacedInsertion('', 0, 0, 'ფრან.')).toEqual({ text: 'ფრან. ', tokenOffset: 0 });
  });
});
