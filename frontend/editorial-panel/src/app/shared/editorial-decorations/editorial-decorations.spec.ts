import { TestBed } from '@angular/core/testing';
import { ChangeDetectionStrategy, ChangeDetectorRef, Component } from '@angular/core';
import { By } from '@angular/platform-browser';
import { FormArray, FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { of } from 'rxjs';
import { EntriesService } from '../../core/services/entries.service';
import { EditorialDecorations } from './editorial-decorations';

class EntriesServiceStub {
  readonly queries: string[] = [];

  search(query: string) {
    this.queries.push(query);
    return of([
      {
        id: 4,
        lemma: '中国',
        pinyin: 'Zhōngguó',
        status: 'Published',
        mainAuthorDisplayName: null,
        lastEditorDisplayName: 'Editor',
        updatedAtUtc: '2026-08-03T00:00:00Z',
      },
    ]);
  }
}

@Component({
  changeDetection: ChangeDetectionStrategy.Default,
  imports: [EditorialDecorations],
  template: `
    <app-editorial-decorations class="preview" [markers]="markers" [crossReferences]="references" [readonly]="true" />
    <app-editorial-decorations class="editor" [markers]="markers" [crossReferences]="references" [vocabularies]="vocabulary" />
  `,
})
class LiveMarkersHost {
  markers = new FormArray<FormGroup>([]);
  references = new FormArray<FormGroup>([]);
  vocabulary = [
    { id: 1, category: 'style' as const, code: '文', label: '文言', sortOrder: 1 },
    { id: 2, category: 'domain' as const, code: '法', label: '法律', sortOrder: 1 },
  ];
}

describe('EditorialDecorations live preview', () => {
  it('renders a nonblocking inherited-style warning after adding the repeated marker', () => {
    TestBed.configureTestingModule({providers:[{provide:EntriesService,useValue:new EntriesServiceStub()}]});
    const fixture=TestBed.createComponent(EditorialDecorations);
    fixture.componentRef.setInput('markers',new FormArray<FormGroup>([]));
    fixture.componentRef.setInput('crossReferences',new FormArray<FormGroup>([]));
    fixture.componentRef.setInput('vocabularies',[{id:1,category:'style',code:'成',label:'成',sortOrder:1}]);
    fixture.componentRef.setInput('inheritedMarkers',[{id:2,category:'Style',value:'成'}]);
    fixture.detectChanges();fixture.componentInstance.openMarkerAdd('Style');fixture.componentInstance.saveMarker();fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('.inherited-style-warning').textContent).toContain('This style label is already inherited');
    expect(fixture.componentInstance.markers.at(0).get('value')!.value).toBe('成');
  });
  it('looks up the first Chinese character during IME composition without waiting for Space', async () => {
    const entries=new EntriesServiceStub();
    TestBed.configureTestingModule({providers:[{provide:EntriesService,useValue:entries}]});
    const fixture=TestBed.createComponent(EditorialDecorations);
    fixture.componentRef.setInput('markers',new FormArray<FormGroup>([]));
    fixture.componentRef.setInput('crossReferences',new FormArray<FormGroup>([]));
    fixture.detectChanges();
    fixture.componentInstance.openXrAdd();
    fixture.detectChanges();
    const input=fixture.nativeElement.querySelector('input[formControlName="target"]') as HTMLInputElement;
    input.dispatchEvent(new CompositionEvent('compositionstart',{bubbles:true}));
    input.value='弥';
    input.dispatchEvent(new InputEvent('input',{bubbles:true,isComposing:true}));
    await new Promise(resolve=>setTimeout(resolve,200));
    expect(entries.queries).toEqual(['弥']);
    input.value='弥勒';
    input.dispatchEvent(new InputEvent('input',{bubbles:true,isComposing:true}));
    await new Promise(resolve=>setTimeout(resolve,200));
    expect(entries.queries).toEqual(['弥','弥勒']);
    input.dispatchEvent(new CompositionEvent('compositionend',{bubbles:true}));
    input.value='弥勒 ';
    input.dispatchEvent(new InputEvent('input',{bubbles:true}));
    await new Promise(resolve=>setTimeout(resolve,200));
    expect(entries.queries).toEqual(['弥','弥勒']);
  });
  it('updates a separate readonly preview on add, edit, remove and form replacement before Save', async () => {
    TestBed.configureTestingModule({ providers: [{ provide: EntriesService, useClass: EntriesServiceStub }] });
    const fixture = TestBed.createComponent(LiveMarkersHost);
    fixture.detectChanges();
    const editor = fixture.debugElement.queryAll(By.directive(EditorialDecorations))[1].componentInstance as EditorialDecorations;
    const preview = () => fixture.nativeElement.querySelector('.preview').textContent as string;
    const select = (category: 'Style' | 'Domain', value: string) =>
      editor.selectMarker(category, { target: { value } } as unknown as Event);

    select('Style', '文');
    select('Domain', '法');
    await fixture.whenStable();
    fixture.detectChanges();
    expect(preview()).toContain('〈文〉');
    expect(preview()).toContain('【法】');

    editor.openMarkerEdit(0);
    editor.markerDraft.patchValue({ value: '口' });
    editor.saveMarker();
    await fixture.whenStable();
    fixture.detectChanges();
    expect(preview()).toContain('〈口〉');
    expect(preview()).not.toContain('〈文〉');

    editor.removeMarker(1);
    await fixture.whenStable();
    fixture.detectChanges();
    expect(preview()).not.toContain('【法】');

    // Cancel/reloading an article replaces the form arrays. Observe the new arrays too.
    fixture.componentInstance.markers = new FormArray<FormGroup>([]);
    fixture.changeDetectorRef.markForCheck();
    fixture.detectChanges();
    expect(preview()).not.toContain('〈口〉');
    select('Domain', '法');
    await fixture.whenStable();
    fixture.detectChanges();
    expect(preview()).toContain('【法】');
  });
});

describe('EditorialDecorations XR linking', () => {
  it('keeps a custom link label and independent clarification across save, reopen and target edits', () => {
    component.openXrAdd();
    component.xrDraft.controls.type.setValue('seeAlso');
    component.selectTarget({id:73,lemma:'飞行'} as any);
    component.xrDraft.controls.targetDisplayText.setValue('飞行记录仪');
    component.xrDraft.controls.targetSuffix.setValue('II 2');
    component.saveXr();
    component.openXrEdit(0);
    expect(component.xrDraft.controls.targetDisplayText.value).toBe('飞行记录仪');
    expect(component.xrDraft.controls.targetSuffix.value).toBe('II 2');
    component.xrDraft.controls.targetSuffix.setValue('');
    component.saveXr();
    component.openXrEdit(0);
    expect(component.xrDraft.controls.targetDisplayText.value).toBe('飞行记录仪');
    expect(component.xrDraft.controls.targetSuffix.value).toBe('');
    const saved=component.crossReferences.at(0).getRawValue();
    expect(saved.targets[0].displayText).toBe('飞行记录仪');
    expect(saved.targets[0].targetEntryId).toBe(73);
    expect(saved.targets[0].target).toBe('飞行');
    expect(saved).not.toHaveProperty('targetDisplayText');
  });
  it('preserves an existing custom display label that starts with the target lemma and its segment anchor', () => {
    const text='(ასევე 飞行记录仪)';
    component.crossReferences.push(fb.group({id:[71],type:['seeAlso'],label:['ასევე'],target:['飞行'],targetEntryId:[73],targetEntryLemma:['飞行'],displayText:[text],placement:['Attached'],
      targets:[[{id:'saved',target:'飞行',targetEntryId:73,targetEntryLemma:'飞行',targetSegmentId:91,displayText:'飞行记录仪',textOffset:text.indexOf('飞行')}]]}));
    component.openXrEdit(0);
    expect(component.xrDraft.controls.targetDisplayText.value).toBe('飞行记录仪');
    expect(component.xrDraft.controls.targetSuffix.value).toBe('');
    component.saveXr();
    expect(component.crossReferences.at(0).getRawValue().targets[0].targetSegmentId).toBe(91);
    expect(component.crossReferences.at(0).getRawValue().displayText).toBe(text);
  });
  it.each(['(ასევე 不下', '((ასევე 不下))'])('repairs malformed outer brackets and keeps linked target identities: %s', initial => {
    const targetId='saved-target';
    component.textControl=new FormControl('წინ '+initial+' შემდეგ');
    component.textField=document.createElement('textarea');
    component.crossReferences.push(fb.group({id:[5378],type:['seeAlso'],label:['ასევე'],target:['不下'],targetEntryId:[73],targetEntryLemma:['不下'],
      displayText:[initial],placement:['Inline'],textField:['definition'],textOffset:[4],
      targets:[[{id:targetId,target:'不下',targetEntryId:73,targetEntryLemma:'不下',displayText:'不下',textOffset:initial.indexOf('不下')}]]}));
    component.ngOnChanges();
    for (const suffix of ['1','2','𠀀','']) {
      component.openXrEdit(0);component.xrDraft.controls.targetSuffix.setValue(suffix);component.saveXr();
      const saved=component.crossReferences.at(0).getRawValue();
      const expected='(ასევე 不下'+(suffix?' '+suffix:'')+')';
      expect(saved.displayText).toBe(expected);
      expect(component.textControl.value).toBe('წინ '+expected+' შემდეგ');
      expect(saved.targets[0].id).toBe(targetId);
      expect(saved.targetEntryId).toBe(73);
      expect(expected.slice(saved.targets[0].textOffset,saved.targets[0].textOffset+saved.targets[0].displayText.length)).toBe(saved.targets[0].displayText);
    }
  });
  it('sends only API reference fields when inserting and editing an inline target suffix', () => {
    component.textControl = new FormControl('წინ (იხ. 史记 _1) შემდეგ');
    component.textField = document.createElement('textarea');
    component.textField.value = component.textControl.value!;
    component.textField.setSelectionRange(4, 16);
    component.ngOnChanges();
    component.openXrAdd();
    component.selectTarget({ id: 73, lemma: '史记' } as any);
    component.xrDraft.controls.targetSuffix.setValue('1');
    component.saveXr();
    const allowed = ['id','type','label','target','targetEntryId','targetEntryLemma','displayText','placement','textOffset','textField','targets'];
    for (const suffix of ['1', 'II 2']) {
      component.openXrEdit(0);
      component.xrDraft.controls.targetSuffix.setValue(suffix);
      component.saveXr();
      const wire = JSON.parse(JSON.stringify(component.crossReferences.getRawValue()[0]));
      expect(Object.keys(wire).sort()).toEqual(allowed.sort());
      expect(wire.targets[0].displayText).toBe('史记 '+suffix);
      expect(component.textControl.value!.slice(wire.textOffset, wire.textOffset + wire.displayText.length)).toBe(wire.displayText);
    }
  });
  it('keeps legacy illustration links editable while omitting the type from new links', () => {
    expect(component.xrTypes.some(type=>type.value==='illustration')).toBe(false);
    component.crossReferences.push(fb.group({id:[71],type:['illustration'],label:['იხ. სურ.'],target:['中国'],targetEntryId:[4],targetEntryLemma:['中国'],displayText:['იხ. სურ. 中国'],placement:['Attached']}));
    component.openXrEdit(0);
    component.saveXr();
    expect(component.crossReferences.at(0).get('type')?.value).toBe('illustration');
    expect(component.crossReferences.at(0).get('label')?.value).toBe('იხ. სურ.');
  });
  let component: EditorialDecorations;
  let entries: EntriesServiceStub;
  const fb = new FormBuilder();
  it('adds, changes and removes a target clarification while preserving the link and UTF-16 offsets', () => {
    component.textControl = new FormControl('');
    component.textField = document.createElement('textarea');
    component.ngOnChanges();
    component.openXrAdd();
    component.xrDraft.controls.type.setValue('seeAlso');
    component.selectTarget({id:73,lemma:'不下'} as any);
    component.xrDraft.controls.targetSuffix.setValue('1');
    component.saveXr();
    const node = component.crossReferences.at(0);
    node.get('id')?.setValue(271);
    for (const suffix of ['II 2','𠀀 bùxià','']) {
      component.openXrEdit(0);
      component.xrDraft.controls.targetSuffix.setValue(suffix);
      component.saveXr();
      const value = node.getRawValue();
      const expected = '不下' + (suffix ? ' '+suffix : '');
      expect(value.targetEntryId).toBe(73);
      expect(value.id).toBe(271);
      expect(value.targets[0].displayText).toBe(expected);
      expect(value.displayText).toBe('(ასევე '+expected+')');
      const target = value.targets[0];
      expect(value.displayText.slice(target.textOffset,target.textOffset+target.displayText.length)).toBe(expected);
      expect(component.textControl.value).toBe(value.displayText+' ');
    }
  });
  it('warns about an inherited style while still adding and retaining the marker', () => {
    component.vocabularies=[{id:1,category:'style',code:'成',label:'成',sortOrder:1}];
    component.inheritedMarkers=[{id:9,category:'Style',value:'成'}];
    component.openMarkerAdd('Style');component.saveMarker();
    expect(component.markers.length).toBe(1);
    expect(component.inheritedStyleRepeated()).toBe(true);
    expect(component.validationText.InheritedStyle).toBe('This style label is already inherited from a higher level. · 此语体标记已继承自上级。');
    component.removeMarker(0);expect(component.inheritedStyleRepeated()).toBe(false);
    component.inheritedMarkers=[{id:9,category:'Domain',value:'成'}];
    component.openMarkerAdd('Style');component.saveMarker();
    expect(component.inheritedStyleRepeated()).toBe(false);
  });
  it('asks for an existing target without adding an XR when target selection is missing', () => {
    component.openXrAdd();component.xrDraft.controls.target.setValue('unknown');
    component.saveXr();
    expect(component.xrError()).toBe('Select an existing target entry for this cross-reference. · 请为此交叉引用选择已存在的目标词目。');
    expect(component.crossReferences.length).toBe(0);
    expect(component.xrDraft.controls.target.value).toBe('unknown');
  });
  it.each([2, 3, 4, 5])('saves %i targets under one label and preserves their order', (count) => {
    component.textControl = new FormControl('');
    component.textField = document.createElement('textarea');
    component.ngOnChanges();
    component.openXrAdd();
    component.xrDraft.controls.type.setValue('seeAlso');
    const words = ['巴儿狗', '叭儿狗', '狮子狗', '中国', '学习'].slice(0, count);
    for (const [i, word] of words.entries()) {
      component.selectTarget({ id: i + 1, lemma: word } as any);
      component.addXrTarget();
    }
    component.saveXr();
    const xr = component.crossReferences.at(0).getRawValue();
    expect(component.crossReferences.length).toBe(1);
    expect(xr.targets.map((t: { displayText: string }) => t.displayText)).toEqual(words);
    expect(component.textControl.value).toBe('(ასევე ' + words.join(', ') + ') ');
    for (const target of xr.targets)
      expect(
        xr.displayText.slice(target.textOffset, target.textOffset + target.displayText.length),
      ).toBe(target.displayText);
  });
  it('reorders, edits and removes targets without replacing the XR or surviving target identities', () => {
    component.crossReferences.push(
      fb.group({
        id: [14],
        type: ['seeAlso'],
        label: ['ასევე.'],
        target: ['中国'],
        targetEntryId: [4],
        targetEntryLemma: ['中国'],
        displayText: ['ასევე. 中国, 学习'],
        placement: ['Attached'],
        targets: [
          [
            {
              id: 'first',
              target: '中国',
              targetEntryId: 4,
              targetEntryLemma: '中国',
              displayText: '中国',
              textOffset: 7,
            },
            {
              id: 'second',
              target: '学习',
              targetEntryId: 9,
              targetEntryLemma: '学习',
              displayText: '学习',
              textOffset: 11,
            },
          ],
        ],
      }),
    );
    component.openXrEdit(0);
    component.moveXrTarget(1, -1);
    component.editXrTarget(0);
    component.selectTarget({ id: 10, lemma: '圣母' } as any);
    component.addXrTarget();
    component.removeXrTarget(1);
    component.saveXr();
    const xr = component.crossReferences.at(0).getRawValue();
    expect(xr.id).toBe(14);
    expect(xr.targets).toHaveLength(1);
    expect(xr.targets[0]).toMatchObject({ id: 'second', target: '圣母', targetEntryId: 10 });
  });
  it('preserves the source group prefix, separators and suffix when saved unchanged', () => {
    const text = '（ასევე 中国、学习）';
    component.crossReferences.push(
      fb.group({
        id: [14],
        type: ['seeAlso'],
        label: ['ასევე'],
        target: ['中国'],
        targetEntryId: [4],
        targetEntryLemma: ['中国'],
        displayText: [text],
        placement: ['Attached'],
        targets: [
          [
            {
              id: 'first',
              target: '中国',
              targetEntryId: 4,
              targetEntryLemma: '中国',
              displayText: '中国',
              textOffset: text.indexOf('中国'),
            },
            {
              id: 'second',
              target: '学习',
              targetEntryId: 9,
              targetEntryLemma: '学习',
              displayText: '学习',
              textOffset: text.indexOf('学习'),
            },
          ],
        ],
      }),
    );
    component.openXrEdit(0);
    component.saveXr();
    expect(component.crossReferences.at(0).get('displayText')?.value).toBe(text);
  });
  it('edits the inline target and text without duplicating its prefix or losing its identity', () => {
    component.textControl = new FormControl('იხ. 中国 tail');
    component.textField = document.createElement('textarea');
    component.textField.value = 'იხ. 中国 tail';
    component.ngOnChanges();
    component.crossReferences.push(
      fb.group({
        id: 14,
        type: 'see',
        label: 'იხ.',
        target: '中国',
        targetEntryId: 4,
        targetEntryLemma: '中国',
        displayText: 'იხ. 中国',
        placement: 'Inline',
        textField: 'definition',
        textOffset: 0,
      }),
    );
    component.openXrEdit(0);
    component.selectTarget({ id: 9, lemma: '学习' } as any);
    component.saveXr();
    expect(component.textControl.value).toBe('იხ. 学习 tail');
    expect(component.crossReferences.at(0).get('id')?.value).toBe(14);
    expect(component.crossReferences.at(0).get('targetEntryId')?.value).toBe(9);
  });
  it('moves annotations with edits and clears metadata when the marked text is removed', () => {
    component.fieldName = 'ka';
    component.markers.push(
      fb.group({
        textField: 'ka',
        textOffset: 2,
        displayText: 'abc',
        category: 'Abbr',
        value: 'a',
      }),
    );
    component.reconcileText('x abc z', 'new x abc z');
    expect(component.markers.at(0).get('textOffset')?.value).toBe(6);
    component.reconcileText('new x abc z', 'new x z');
    expect(component.markers.length).toBe(0);
  });
  it('removes inline abbreviation text using its visible remove control', () => {
    component.textControl = fb.control('x abc z');
    component.fieldName = 'ka';
    component.markers.push(
      fb.group({
        textField: 'ka',
        textOffset: 2,
        displayText: 'abc',
        category: 'Abbr',
        value: 'a',
      }),
    );
    component.removeMarker(0);
    expect(component.textControl.value).toBe('x  z');
    expect(component.markers.length).toBe(0);
  });
  it('inserts an abbreviation into the selected Georgian text and preserves formatting metadata', () => {
    component.vocabularies = [
      { id: 9, category: 'abbr', code: 'ჩვეულ.', label: 'ჩვეულ.', sortOrder: 1 },
    ];
    component.textField = document.createElement('textarea');
    component.textField.value = 'წინ შემდეგ';
    component.textField.setSelectionRange(4, 4);
    component.textControl = fb.control('წინ შემდეგ');
    component.fieldName = 'ka';
    component.selectMarker('Abbr', { target: { value: 'ჩვეულ.' } } as unknown as Event);
    expect(component.textControl.value).toBe('წინ ჩვეულ. შემდეგ');
    expect(component.markers.at(0).getRawValue()).toMatchObject({
      textField: 'ka',
      textOffset: 4,
      displayText: 'ჩვეულ.',
    });
  });
  it('adds controlled Style values without duplicates and limits them to two', () => {
    component.vocabularies = [
      { id: 1, category: 'style', sortOrder: 0, code: 'a', label: 'A' },
      { id: 2, category: 'style', sortOrder: 0, code: 'b', label: 'B' },
      { id: 3, category: 'style', sortOrder: 0, code: 'c', label: 'C' },
    ];
    const choose = (value: string) =>
      component.selectMarker('Style', { target: { value } } as unknown as Event);
    choose('a');
    choose('a');
    choose('b');
    choose('c');
    expect(component.markers.getRawValue().map((m) => m['value'])).toEqual(['a', 'b']);
    component.readonly = true;
    choose('c');
    expect(component.markers.length).toBe(2);
  });

  beforeEach(() => {
    entries = new EntriesServiceStub();
    TestBed.configureTestingModule({
      providers: [
        { provide: EntriesService, useValue: entries },
        { provide: ChangeDetectorRef, useValue: { markForCheck: () => {} } },
      ],
    });
    component = TestBed.runInInjectionContext(() => new EditorialDecorations());
    component.markers = new FormArray<FormGroup>([]);
    component.crossReferences = new FormArray<FormGroup>([]);
  });

  it('recognizes an exact entry match while the target is typed', async () => {
    component.openXrAdd();
    component.xrDraft.controls.target.setValue('中国');
    component.targetChanged();
    await new Promise((resolve) => setTimeout(resolve, 300));

    expect(entries.queries).toEqual(['中国']);
    expect(component.xrDraft.controls.targetEntryId.value).toBe(4);
    expect(component.xrDraft.controls.targetEntryLemma.value).toBe('中国');
  });

  it('marks a selected target as linked before the article is saved', async () => {
    component.openXrAdd();
    component.xrDraft.controls.target.setValue('中国');
    component.targetChanged();
    await new Promise((resolve) => setTimeout(resolve, 300));
    component.saveXr();

    expect(component.crossReferences.length).toBe(1);
    expect(component.xrLinkState(0)).toBe('linked');
    expect(component.xrLinkText(0)).toContain('中国');
  });

  it('marks a persisted reference without a target entry as unresolved', () => {
    component.crossReferences.push(
      fb.group({
        id: [12],
        type: ['see'],
        label: ['იხ.'],
        target: ['不存在'],
        targetEntryId: [null],
        targetEntryLemma: [null],
        displayText: [''],
        placement: ['Standalone'],
      }),
    );

    expect(component.xrLinkState(0)).toBe('unresolved');
    expect(component.xrLinkText(0)).toBe('ვერ დალინკდა');
  });
});
