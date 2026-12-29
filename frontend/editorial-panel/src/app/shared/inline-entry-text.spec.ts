import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { InlineEntryText } from './inline-entry-text';
import { EntrySearchHighlight } from './entry-search-highlight';

describe('InlineEntryText', () => {
  it.each(['definition', 'ka'])('colors only diamonds in %s while preserving text and reference offsets', field => {
    TestBed.configureTestingModule({providers:[provideRouter([])]});
    const fixture=TestBed.createComponent(InlineEntryText);
    const body='◊ ქართული ტექსტი ◊ იხ. 贵';
    fixture.componentRef.setInput('field',field);
    fixture.componentRef.setInput('body',body);
    fixture.componentRef.setInput('references',[{placement:'Inline',textField:field,textOffset:body.indexOf('იხ. 贵'),displayText:'იხ. 贵',targetEntryId:588,
      targets:[{displayText:'贵',textOffset:4,targetEntryId:588}]}]);
    fixture.detectChanges();
    const symbols=fixture.nativeElement.querySelectorAll('.diamond-symbol');
    expect(symbols.length).toBe(2);
    for(const symbol of symbols){expect(symbol.textContent).toBe('◊');expect(getComputedStyle(symbol).color).toBe('rgb(122, 132, 148)');}
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelector('a').getAttribute('href')).toBe('/word/588');
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
  });

  it('keeps diamond color during search highlighting without coloring surrounding Georgian text', () => {
    TestBed.configureTestingModule({providers:[provideRouter([])]});
    const fixture=TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body','ტექსტი ◊ თარგმანი');
    TestBed.inject(EntrySearchHighlight).query.set('◊');fixture.detectChanges();
    const highlighted=fixture.nativeElement.querySelector('.diamond-symbol mark');
    expect(getComputedStyle(highlighted).color).toBe('rgb(122, 132, 148)');
    expect(fixture.nativeElement.querySelector('.diamond-symbol').textContent).toBe('◊');
    expect(fixture.nativeElement.textContent).toBe('ტექსტი ◊ თარგმანი');
  });

  it('preserves reference boundaries when a diamond splits its blue label', () => {
    TestBed.configureTestingModule({providers:[provideRouter([])]});
    const fixture=TestBed.createComponent(InlineEntryText);
    const body='იხ. ◊ 贵';
    fixture.componentRef.setInput('body',body);
    fixture.componentRef.setInput('references',[{placement:'Inline',textField:'definition',textOffset:0,displayText:body,targetEntryId:588,
      targets:[{displayText:'贵',textOffset:body.indexOf('贵'),targetEntryId:588}]}]);
    fixture.detectChanges();
    expect(getComputedStyle(fixture.nativeElement.querySelector('.diamond-symbol')).color).toBe('rgb(122, 132, 148)');
    expect(fixture.nativeElement.querySelectorAll('.reference-start').length).toBe(1);
    expect(fixture.nativeElement.querySelectorAll('.reference-end').length).toBe(1);
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
    expect(fixture.nativeElement.textContent).toBe(body);
  });

  it.each(['(ასევე 不下','ასევე 不下)','(ასევე 不下)'])('does not duplicate an existing bracket on either end: %s', body => {
    TestBed.configureTestingModule({providers:[provideRouter([])]});
    const fixture=TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body',body);
    fixture.componentRef.setInput('references',[{placement:'Inline',textField:'definition',textOffset:0,displayText:body,targetEntryId:73,
      targets:[{displayText:'不下',textOffset:body.indexOf('不下'),targetEntryId:73}]}]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelectorAll('.reference-start').length).toBe(body.startsWith('(')?0:1);
    expect(fixture.nativeElement.querySelectorAll('.reference-end').length).toBe(body.endsWith(')')?0:1);
    expect(fixture.nativeElement.querySelector('a').getAttribute('href')).toBe('/word/73');
  });
  it.each([
    ['თვითმწერი (რეგისტრატორი. იხ. სურ. 贵)', 'იხ. სურ. 贵'],
    ['თვითმწერი (რეგისტრატორი. იხ. სურ. 贵)', 'იხ. სურ. 贵)'],
    ['(იხ. ანტ. 快; იხ. ანტ. 贵)', 'იხ. ანტ. 贵)'],
    ['(იხ. ანტ. 贵; იხ. ანტ. 快)', '(იხ. ანტ. 贵'],
  ])('adds no brackets to a link inside a wider bracket: %s | %s', (body, token) => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', body);
    fixture.componentRef.setInput('references', [{ placement:'Inline', textField:'definition',
      textOffset:body.indexOf(token), displayText:token, targetEntryId:588,
      targets:[{displayText:'贵',textOffset:token.indexOf('贵'),targetEntryId:588}] }]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelectorAll('.reference-start, .reference-end').length).toBe(0);
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
    expect(fixture.nativeElement.textContent).toBe(body);
  });
  it('formats typed and legacy abbreviations without changing text or link offsets', () => {
    TestBed.configureTestingModule({providers:[provideRouter([])]});
    const fixture=TestBed.createComponent(InlineEntryText);
    const body='სანსკრ. ლათ. ბერძ. ფრან. და ა.შ. ტექსტი იხ. 贵';
    fixture.componentRef.setInput('body',body);
    fixture.componentRef.setInput('references',[{placement:'Inline',textField:'definition',textOffset:body.indexOf('იხ. 贵'),displayText:'იხ. 贵',targetEntryId:588,
      targets:[{displayText:'贵',textOffset:4,targetEntryId:588}]}]);
    fixture.detectChanges();
    expect([...fixture.nativeElement.querySelectorAll('em')].map((e:any)=>e.textContent)).toEqual(['სანსკრ.','ლათ.','ბერძ.','ფრან.','და ა.შ.']);
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
  });
  it.each(['იხ. 贵', '(იხ. 贵)', 'ტექსტიიხ. 贵ბოლო'])('adds one visual pair of parentheses without changing editable source offsets: %s', body => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const token = body.startsWith('(') ? '(იხ. 贵)' : 'იხ. 贵';
    fixture.componentRef.setInput('body', body);
    fixture.componentRef.setInput('references', [{ placement:'Inline', textField:'definition',
      textOffset:body.indexOf(token), displayText:token, targetEntryId:588,
      targets:[{displayText:'贵',textOffset:token.indexOf('贵'),targetEntryId:588}] }]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelectorAll('.reference-start').length).toBe(body.startsWith('(') ? 0 : 1);
    expect(fixture.nativeElement.querySelectorAll('.reference-end').length).toBe(body.startsWith('(') ? 0 : 1);
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
  });
  it('colors the full reference but makes only its destination text clickable', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const body = 'იგივეა, რაც 贵';
    fixture.componentRef.setInput('body', body);
    fixture.componentRef.setInput('references', [{ placement:'Inline', textField:'definition',
      textOffset:0, displayText:body, targetEntryId:588,
      targets:[{displayText:'贵',textOffset:body.indexOf('贵'),targetEntryId:588}] }]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.inline-reference-label').textContent).toBe('იგივეა, რაც ');
    expect(fixture.nativeElement.querySelector('a').textContent).toBe('贵');
    expect(fixture.nativeElement.querySelector('a').getAttribute('href')).toBe('/word/588');
    expect(fixture.nativeElement.textContent).toBe(body);
  });

  it('adds visual image spacing only where the saved text has no whitespace', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', '左右');
    fixture.componentRef.setInput('images', [{offset:1,url:'blob:test',alt:'图'}]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.inline-image').classList.contains('image-space-before')).toBe(true);
    expect(fixture.nativeElement.querySelector('.inline-image').classList.contains('image-space-after')).toBe(true);
    fixture.componentRef.setInput('body', '左 右');
    fixture.componentRef.setInput('images', [{offset:2,url:'blob:test',alt:'图'}]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.inline-image').classList.contains('image-space-before')).toBe(false);
    expect(fixture.nativeElement.textContent).toBe('左 右');
  });

  it('does not add a second break before circled points already starting a saved line', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const body = 'განმარტება\n① პირველი\n② მეორე';
    fixture.componentRef.setInput('body', body);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelectorAll('.definition-number').length).toBe(2);
    expect(fixture.nativeElement.querySelectorAll('.definition-number-break').length).toBe(0);
  });

  it('gives legacy circled points a visual break without adding characters to the content', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const body = 'განმარტება① პირველი② მეორე';
    fixture.componentRef.setInput('body', body);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelectorAll('.definition-number-break').length).toBe(2);
  });

  it('renders one shared label and separately clickable grouped targets in source order', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const body = 'ასევე 巴儿狗, 叭儿狗, 狮子狗';
    fixture.componentRef.setInput('body', body);
    fixture.componentRef.setInput('references', [
      {
        placement: 'Inline',
        textField: 'definition',
        textOffset: 0,
        targetEntryId: 1,
        displayText: body,
        targets: ['巴儿狗', '叭儿狗', '狮子狗'].map((word, i) => ({
          displayText: word,
          textOffset: body.indexOf(word),
          targetEntryId: i + 1,
        })),
      },
    ]);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toBe(body);
    const links = [...fixture.nativeElement.querySelectorAll('a')] as HTMLAnchorElement[];
    expect(links.map((a) => a.textContent)).toEqual(['巴儿狗', '叭儿狗', '狮子狗']);
    expect(links.map((a) => a.getAttribute('href'))).toEqual(['/word/1', '/word/2', '/word/3']);
  });
  it('renders search matches as marks inside Chinese examples without changing their text', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    TestBed.inject(EntrySearchHighlight).query.set('靜');
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', '河深流靜');
    fixture.componentRef.setInput('field', 'zh');
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('mark').textContent).toBe('靜');
    expect(fixture.nativeElement.textContent).toBe('河深流靜');
  });
  it('opens a legacy illustration from its text and links to the requested entry section', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    const body = 'იხ. სურ. 十二生肖 · 阴历 2';
    fixture.componentRef.setInput('body', body);
    fixture.componentRef.setInput('route', '/adminpanel/entries');
    fixture.componentRef.setInput('images', [
      { offset: body.indexOf('十二生肖'), text: '十二生肖', alt: '十二生肖', url: 'blob:test' },
    ]);
    fixture.componentRef.setInput('references', [
      { placement: 'Inline', textField: 'definition', textOffset: 0, displayText: 'იხ. სურ. 十二生肖',
        targets: [{ displayText: '十二生肖', textOffset: body.indexOf('十二生肖'), targetEntryId: 1 }] },
      { placement: 'Inline', textField: 'definition', textOffset: body.indexOf('阴历'), displayText: '阴历 2',
        targets: [{ displayText: '阴历 2', textOffset: 0, targetEntryId: 2, targetSegmentId: 42 }] },
    ]);
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toBe(body);
    expect(fixture.nativeElement.querySelector('img')).toBeNull();
    expect(fixture.nativeElement.querySelector('a').getAttribute('href'))
      .toBe('/adminpanel/entries/2#segment-42');
    const dialog = fixture.nativeElement.querySelector('dialog') as HTMLDialogElement;
    dialog.showModal = () => { dialog.open = true; };
    fixture.nativeElement.querySelector('button.image-thumbnail').click();
    fixture.detectChanges();
    expect(dialog.open).toBe(true);
    expect(dialog.querySelector('img')?.alt).toBe('十二生肖');
  });
  it('renders multiple images at the start, middle and end without losing formatted text', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', 'ab');
    fixture.componentRef.setInput('markers', [
      { textField: 'definition', textOffset: 0, displayText: 'ab' },
    ]);
    fixture.componentRef.setInput(
      'images',
      [0, 1, 2].map((offset) => ({ offset, url: 'blob:test', alt: 'image' + offset })),
    );
    fixture.detectChanges();
    expect(fixture.nativeElement.textContent).toBe('ab');
    expect(Array.from(fixture.nativeElement.children).map((x: any) => x.tagName)).toEqual([
      'SPAN',
      'EM',
      'SPAN',
      'EM',
      'SPAN',
      'DIALOG',
    ]);
    expect(fixture.nativeElement.querySelectorAll('.image-thumbnail svg').length).toBe(3);
  });
  it('renders abbreviations in italics and links at their position without injecting HTML', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', 'ჩვეულ. იხ. 中国 <script>');
    fixture.componentRef.setInput('markers', [
      { textField: 'definition', textOffset: 0, displayText: 'ჩვეულ.' },
    ]);
    fixture.componentRef.setInput('references', [
      {
        placement: 'Inline',
        textField: 'definition',
        textOffset: 7,
        displayText: 'იხ. 中国',
        targetEntryId: 2,
      },
    ]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('em').textContent).toBe('ჩვეულ.');
    expect(fixture.nativeElement.querySelector('a').getAttribute('href')).toBe('/word/2');
    expect(fixture.nativeElement.querySelector('script')).toBeNull();
    expect(fixture.nativeElement.textContent).toBe('ჩვეულ. იხ. 中国 <script>');
  });
  it('does not guess which repeated token to link when its saved position no longer matches', () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(InlineEntryText);
    fixture.componentRef.setInput('body', 'prefix 中国 中国');
    fixture.componentRef.setInput('references', [
      {
        placement: 'Inline',
        textField: 'definition',
        textOffset: 0,
        displayText: '中国',
        targetEntryId: 2,
      },
    ]);
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('a')).toBeNull();
    expect(fixture.nativeElement.textContent).toBe('prefix 中国 中国');
  });
});
