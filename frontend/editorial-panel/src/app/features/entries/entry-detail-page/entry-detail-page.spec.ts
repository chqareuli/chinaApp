import { TestBed } from '@angular/core/testing';
import { FormArray, FormBuilder, FormGroup, FormControl } from '@angular/forms';
import { ActivatedRoute, convertToParamMap } from '@angular/router';
import { BehaviorSubject, of, Subject, throwError } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { EntryDetail } from '../../../core/models/entry.models';
import { AuthService } from '../../../core/services/auth.service';
import { CollaborationService } from '../../../core/services/collaboration.service';
import { EntriesService } from '../../../core/services/entries.service';
import { MediaService } from '../../../core/services/media.service';
import { EntryDetailPage } from './entry-detail-page';

const entry: EntryDetail = {
  id: 14,
  lemma: '中国',
  pinyin: 'Zhōngguó',
  pinyins: [{ id: 1, value: 'Zhōngguó', order: 0 }],
  complexForms: [{ id: 2, value: '中國', order: 0 }],
  status: 'NewEntry',
  mainAuthorDisplayName: 'რედაქტორი',
  lastEditorDisplayName: 'რედაქტორი',
  updatedAtUtc: '2026-07-24T00:00:00Z',
  createdAtUtc: '2026-07-24T00:00:00Z',
  rowVersion: 1,
  homonyms: [],
  gramGroups: [],
  directPoses: [],
  senses: [],
  capabilities: {
    canEditContent: true,
    allowedStatusTransitions: ['ZhReview'],
  },
};

class EntriesServiceStub {
  historyRequests = 0;
  readonly statusRequests: Array<{ id: number; targetStatus: string }> = [];

  changeStatus(id: number, targetStatus: string) {
    this.statusRequests.push({ id, targetStatus });
    return of({ ...entry, status: targetStatus });
  }

  getHistory() {
    this.historyRequests++;
    return of([]);
  }
}

class CollaborationServiceStub {
  readonly deletedComments: number[] = [];
  readonly deletedSupportMaterials: Array<{ entryId: number; id: number }> = [];

  deleteComment(id: number) {
    this.deletedComments.push(id);
    return of(undefined);
  }

  deleteSupportMaterial(entryId: number, id: number) {
    this.deletedSupportMaterials.push({ entryId, id });
    return of(undefined);
  }
}

describe('EntryDetailPage status confirmation', () => {
  it('limits comment editing to the author even for management roles', () => {
    const auth = TestBed.inject(AuthService);
    const editor = vi.spyOn(auth, 'editor');
    const comment = {id: 31, authorEditorId: 7, commentText: 'Original'} as any;
    for (const role of ['Editor','ZhEditor','KaEditor','DeputyChiefEditor','ChiefEditor','SuperAdmin']) {
      editor.mockReturnValue({id: 9, role} as any);
      expect(component.canEditComment(comment)).toBe(false);
      component.startCommentEdit(comment);
      expect(component.editingCommentId()).toBeNull();
      editor.mockReturnValue({id: 7, role} as any);
      expect(component.canEditComment(comment)).toBe(true);
    }
    component.startCommentEdit(comment);
    expect(component.editingCommentId()).toBe(31);
  });
  it('loads the note of the whole article and sends it back, empty when it was cleared', () => {
    const page = component as any;
    page.populateEntryForm({ ...entry, note: 'შენიშვნა' });
    expect(page.toSaveRequest(1).note).toBe('შენიშვნა');
    page.entryForm.controls.note.setValue('  ');
    expect(page.toSaveRequest(1).note).toBe('');
    page.populateEntryForm(entry);
    expect(page.toSaveRequest(1).note).toBe('');
  });
  it('opens the note field for an article that has a note and lets the editor toggle it', () => {
    component.entry.set({ ...entry, note: 'შენიშვნა' } as any);
    expect(component.noteFieldOpen()).toBe(true);
    component.toggleNoteField();
    expect(component.noteFieldOpen()).toBe(false);
  });
  it('keeps the note field closed without a note until its button is pressed', () => {
    component.entry.set({ ...entry, note: null } as any);
    expect(component.noteFieldOpen()).toBe(false);
    component.toggleNoteField();
    expect(component.noteFieldOpen()).toBe(true);
  });
  it('toggles reading tools on a second click without entering edit mode', () => {
    const node=new FormGroup({definition:new FormControl('ტექსტი')});
    component.activateEditorNode(node);
    expect(component.activeReadingNode()).toBe(node);
    component.activateEditorFromFocus(node,new Event('focusin'));
    expect(component.activeReadingNode()).toBe(node);
    component.activateEditorNode(node);
    expect(component.activeReadingNode()).toBe(null);
    expect(component.canEditFields()).toBe(false);
  });
  let component: EntryDetailPage;
  let entriesService: EntriesServiceStub;
  let collaborationService: CollaborationServiceStub;
  it('clears the unsaved-stage blocker on Cancel and restores the saved draft warning', () => {
    (component as any).populateEntryForm(entry);
    component.startEditing();
    component.entryForm.controls.lemma.setValue('changed');
    component.entryForm.markAsDirty();
    component.changeStatus('ZhReview');
    expect(component.statusError()).toBeTruthy();
    vi.spyOn(window,'confirm').mockReturnValue(true);
    component.cancelEditing();
    expect(component.statusError()).toBeNull();
    expect(component.blockedStage()).toBeNull();
    expect(component.entryForm.pristine).toBe(true);
    expect(component.validationIssues().some(i=>i.message===component.validationText.EmptyEntry)).toBe(true);
  });
  it('keeps the lexical-content warning on the first unchanged draft Save and after reopening', () => {
    (component as any).populateEntryForm(entry);
    component.startEditing();
    component.saveContent();
    expect(component.draftWarning()).toBe(component.validationText.SavedIncomplete);
    expect(component.validationIssues().some(i=>i.message===component.validationText.EmptyEntry)).toBe(true);
    (component as any).populateEntryForm(entry);
    expect(component.draftWarning()).toBe(component.validationText.SavedIncomplete);
  });
  it('hides saved warnings on an unsaved form, then shows lexical-content issues after its first save', () => {
    (component as any).populateEntryForm({...entry,id:0,lemma:'',pinyins:[],rowVersion:0});
    expect(component.draftWarning()).toBeNull();
    expect(component.validationIssues()).toEqual([]);
    expect(component.validationBannerTitle()).toBeNull();
    (component as any).populateEntryForm({...entry,id:0,lemma:'草稿'});
    expect(component.draftWarning()).toBeNull();
    // A successful first save returns a persisted ID, as does reopening it.
    for (let i=0;i<2;i++) {
      (component as any).populateEntryForm(entry);
      expect(component.draftWarning()).toBe(component.validationText.SavedIncomplete);
      expect(component.validationIssues().some(issue=>issue.message===component.validationText.EmptyEntry)).toBe(true);
    }
  });
  it('saves and reloads separate pronunciation choices and numbers only shared pronunciations', () => {
    const model = {...entry,pinyins:[{id:1,value:'dīdā',order:0},{id:2,value:'dīdādī',order:1}],homonyms:[
      {id:80,text:'',pinyinIds:[],gramGroups:[],directSenses:[]},
      {id:81,text:'',pinyinIds:[],gramGroups:[],directSenses:[]},
      {id:82,text:'',pinyinIds:[],gramGroups:[],directSenses:[]},
    ]};
    (component as any).populateEntryForm(model);
    expect(component.homographPronunciationIndex(component.homonyms.at(0))).toBe('');
    ['0','0','1'].forEach((value,i)=>component.linkHomographPronunciation(component.homonyms.at(i),value));
    const saved = (component as any).toSaveRequest(1);
    (component as any).populateEntryForm({...model,homonyms:saved.homonyms});
    expect(component.homonyms.controls.map(h=>component.homographPronunciationIndex(h))).toEqual(['0','0','1']);
    expect([0,1,2].map(i=>component.homographLabel(i))).toEqual(['dīdā 1','dīdā 2','dīdādī']);
  });
  it('shows a target-specific blocked banner and replaces it with the saved warning', () => {
    component.changeStatus('ZhReview');
    expect(component.validationBannerTitle()).toBe('Cannot move to CHT-review. · 无法转入中文审核。');
    expect(component.validationBannerMessage()).toBeNull();
    component.statusError.set(null);
    component.draftWarning.set(component.validationText.SavedIncomplete);
    expect(component.validationBannerTitle()).toBe(component.validationText.SavedIncomplete);
  });
  it('automatically links the only pronunciation without replacing a Chinese homograph label', () => {
    const model = { ...entry, homonyms: [
      { id: 80, text: '介', labelMode: 'independent', pinyinIds: [], gramGroups: [], directSenses: [] },
      { id: 81, text: '介', labelMode: 'independent', pinyinIds: [], gramGroups: [], directSenses: [] },
    ] };
    (component as any).populateEntryForm(model);
    const saved = (component as any).toSaveRequest(1);
    expect(saved.homonyms.map((h: any) => h.pinyinIds)).toEqual([[1],[1]]);
    expect(saved.homonyms.map((h: any) => h.text)).toEqual(['介','介']);
    expect(component.entryForm.pristine).toBe(true);
  });
  it('preserves shared decorations and compound pronunciation links on save', () => {
    const markers = [{ id: 901, category: 'Style', value: '成' }];
    const model = { ...entry, markers, crossReferences: [],
      homonyms: [{ id: 902, text: 'lào; luò', labelMode: 'independent', pinyinIds: [2, 3],
        markers: [], crossReferences: [], gramGroups: [], directSenses: [] }] };
    (component as any).populateEntryForm(model);
    const saved = (component as any).toSaveRequest(1);
    expect(saved.markers).toHaveLength(1);
    expect(saved.markers[0]).toMatchObject(markers[0]);
    expect(saved.homonyms[0].pinyinIds).toEqual([2, 3]);
  });

  it('preserves the complete save payload when only the visual mode and active row change', () => {
    const xr = { id: 81, type: 'see', label: 'იხ.', target: '中国', targetEntryId: 14,
      targetEntryLemma: '中国', displayText: 'იხ. 中国', placement: 'Inline', textField: 'ka', textOffset: 0 };
    const marker = { id: 82, category: 'Style', value: '口' };
    const sense = { id: 83, definitionId: 84, number: 1, definition: 'განმარტება',
      markers: [{ id: 85, category: 'Domain', value: '医' }], crossReferences: [],
      examples: [{ id: 86, zhSegmentId: 87, kaSegmentId: 88, zh: '中国', ka: 'იხ. 中国',
        markers: [marker], crossReferences: [xr] }] };
    const model = { ...entry, markers: [marker], crossReferences: [xr],
      homonyms: [{ id: 89, text: 'ჩანაწერი', labelMode: 'labelWithPinyin', pinyinId: 1,
        pinyinIds: [1], markers: [marker], crossReferences: [xr], directSenses: [],
        gramGroups: [{ id: 90, number: 1, pos: '名', markers: [marker], crossReferences: [xr], senses: [sense] }] }],
      gramGroups: [], directPoses: [], senses: [] };
    (component as any).populateEntryForm(model);
    component.startEditing();
    const baseline = (component as any).toSaveRequest(entry.rowVersion);
    const raw = component.entryForm.getRawValue();
    const node = component.formArrayAt(component.formArrayAt(component.homonyms.at(0), 'gramGroups').at(0), 'senses').at(0);
    component.activeEditorNode.set(node);
    component.toggleReaderPreview();
    expect(component.activeEditorNode()).toBeNull();
    component.toggleReaderPreview();
    component.activeEditorNode.set(null);
    expect(component.entryForm.getRawValue()).toEqual(raw);
    expect((component as any).toSaveRequest(entry.rowVersion)).toEqual(baseline);
    expect(baseline.homonyms[0]).toMatchObject({ id: 89, labelMode: 'labelWithPinyin', pinyinId: 1, pinyinIds: [1] });
    expect(baseline.homonyms[0].gramGroups[0].senses[0].examples[0]).toMatchObject({ id: 86, zh: '中国', ka: 'იხ. 中国', crossReferences: [expect.objectContaining({ targetEntryId: 14 })] });
  });

  it('keeps block comments available without entering content editing', () => {
    expect(component.editing()).toBe(false);
    const sense = new FormBuilder().group({ id: [83], definition: ['განმარტება'] });
    component.commentOn(sense);
    expect(component.commentTarget()).toBe(83);
    expect(component.notesTab()).toBe('comments');
    expect(component.notesExpanded()).toBe(true);
    expect(component.editing()).toBe(false);
  });

  it('activates a clicked row without changing its form values and ignores preview clicks', () => {
    component.startStructure('sense');
    const node = component.rootSenses.at(0);
    const original = component.entryForm.getRawValue();
    component.editing.set(false);
    component.activateEditorNode(node);
    expect(component.editing()).toBe(false);
    expect(component.activeEditorNode()).toBeNull();
    component.startEditing();
    component.activateEditorNode(node);
    expect(component.editing()).toBe(true);
    expect(component.activeEditorNode()).toBe(node);
    expect(component.entryForm.getRawValue()).toEqual(original);
    component.toggleReaderPreview();
    component.activateEditorNode(node);
    expect(component.activeEditorNode()).toBeNull();
    expect(component.entryForm.getRawValue()).toEqual(original);
  });
  it('keeps a stored POS selectable when the vocabulary response omits it', () => {
    component.startStructure('grammar');
    const node = component.rootGramGroups.at(0);
    node.get('pos')!.setValue('素');
    component.vocabularies.set([{id: 1, category: 'pos', code: '动', label: 'Verb', sortOrder: 1}]);
    expect(component.posOptions().map(item => item.code)).toEqual(['动', '素']);
    expect(component.vocabularies()).toHaveLength(1);
    expect(node.get('pos')!.value).toBe('素');
  });
  it('removes only the obsolete link through the preservation endpoint', () => {
    const obsolete = { id: 12, hasMissingTarget: true } as any;
    const working = { id: 22, hasMissingTarget: false } as any;
    component.media.set([obsolete, working]);
    const detachStaleLink = vi.fn().mockReturnValue(of(undefined)),
      permanentDelete = vi.fn();
    Object.assign(TestBed.inject(MediaService), { detachStaleLink, delete: permanentDelete });
    component.detachStaleMedia(working);
    expect(detachStaleLink).not.toHaveBeenCalled();
    component.detachStaleMedia(obsolete);
    expect(detachStaleLink).toHaveBeenCalledWith(12);
    expect(component.media().map((m) => m.id)).toEqual([22]);
    expect(permanentDelete).not.toHaveBeenCalled();
  });

  beforeEach(() => {
    entriesService = new EntriesServiceStub();
    collaborationService = new CollaborationServiceStub();
    TestBed.configureTestingModule({
      providers: [
        FormBuilder,
        { provide: EntriesService, useValue: entriesService },
        { provide: CollaborationService, useValue: collaborationService },
        { provide: MediaService, useValue: {} },
        { provide: AuthService, useValue: { editor: () => ({ role: 'SuperAdmin' }) } },
        {
          provide: ActivatedRoute,
          useValue: { snapshot: { paramMap: { get: () => String(entry.id) } } },
        },
      ],
    });

    component = TestBed.runInInjectionContext(() => new EntryDetailPage());
    Object.assign(component, { entryId: entry.id });
    component.entry.set(entry);
  });

  it('does not send a status request before confirmation', () => {
    (component as any).populateEntryForm({...entry, senses:[{number:1,definition:'',examples:[],markers:[],crossReferences:[{type:'see',targetEntryId:9}]}]});
    component.changeStatus('ZhReview');

    expect(component.statusConfirmation()).toBe('ZhReview');
    expect(entriesService.statusRequests).toHaveLength(0);
  });

  it('rejects a duplicate POS selection immediately and keeps the previous value', () => {
    component.vocabularies.set([{id:1,category:'pos',code:'名',label:'名',sortOrder:1},{id:2,category:'pos',code:'动',label:'动',sortOrder:2}]);
    component.addGroupTo(component.rootGramGroups);
    component.rootGramGroups.at(0).get('pos')!.setValue('名');
    component.addGroupTo(component.rootGramGroups);
    const second=component.rootGramGroups.at(1);
    second.get('pos')!.setValue('动');second.get('pos')!.setValue('名');
    expect(second.get('pos')!.value).toBe('动');
    expect(component.posError()).toBe(component.validationText.DuplicatePos);
    expect(component.isPosTaken(second,'名')).toBe(true);
    const count=component.rootGramGroups.length;
    component.addGroupTo(component.rootGramGroups);
    expect(component.rootGramGroups.length).toBe(count);
    component.removeGroupFrom(component.rootGramGroups,1);
    expect(component.posError()).toBeNull();
  });

  it('keeps POS uniqueness local to each homograph', () => {
    component.startStructure('homonym');
    component.addGroupTo(component.gramGroupsAt(0));component.addGroupTo(component.gramGroupsAt(1));
    component.gramGroupsAt(0).at(0).get('pos')!.setValue('名');
    component.gramGroupsAt(1).at(0).get('pos')!.setValue('名');
    expect(component.gramGroupsAt(1).at(0).get('pos')!.value).toBe('名');
    expect(component.posError()).toBeNull();
  });

  it('blocks saving an unchanged loaded POS duplicate and every working-stage transition', () => {
    const group:any={id:1,posSegmentId:2,number:1,pos:'名',markers:[],crossReferences:[],senses:[{number:1,definition:'meaning',examples:[],markers:[],crossReferences:[]}]};
    const model={...entry,gramGroups:[group,{...group,id:3,posSegmentId:4,number:2}]};
    component.entry.set(model);(component as any).populateEntryForm(model);component.startEditing();
    component.vocabularies.set([{id:1,category:'pos',code:'名',label:'名',sortOrder:1}]);
    const save=vi.fn();Object.assign(entriesService,{saveContent:save});
    component.saveContent();
    expect(save).not.toHaveBeenCalled();expect(component.saveError()).toBe(component.validationText.DuplicatePos);
    for (const target of ['ZhReview','KaReview','Ready','Published']) {
      component.changeStatus(target);
      expect(component.statusConfirmation()).toBeNull();
      expect(component.validationIssues().filter(i=>i.path==='entry/G2/pos')).toHaveLength(1);
    }
    expect(entriesService.statusRequests).toEqual([]);
  });

  it('offers the latest CE return destinations from Published when capabilities are absent', () => {
    Object.assign(TestBed.inject(AuthService),{editor:()=>({role:'Editor'})});
    component.entry.set({...entry,status:'Published',capabilities:undefined} as any);
    expect(component.allowedTransitions()).toEqual(['NewEntry','ZhReview','KaReview','Ready']);
  });

  it('translates the complete obsolete-image audit note without splitting its semicolon', () => {
    const notes='Entry 53: obsolete image link detached; image retained in media library.';
    const text=component.historyDetail({action:'Other',notes} as any)!;
    expect(text).toContain('已解除失效的图片关联');
    expect(text.match(/53/g)).toHaveLength(1);
    expect(notes).toBe('Entry 53: obsolete image link detached; image retained in media library.');
  });

  it('exposes the specific archiving progress label while retaining other deletion text', () => {
    const pending=new Subject<void>();Object.assign(collaborationService,{deleteComment:()=>pending});
    component.deleteComment(9);
    expect(component.deletingCommentId()).toBe(9);
    expect(component.validationText.Archiving).toBe('Archiving… · 正在归档…');
    expect(component.uiText('text_d6f008b31431')).toBe('Deleting… · 正在删除…');
    pending.next();pending.complete();expect(component.deletingCommentId()).toBeNull();
  });

  it('preserves a one-homograph edit when the return dialog is cancelled or the server rejects it', () => {
    component.entry.set({...entry,status:'ZhReview',capabilities:{canEditContent:true,allowedStatusTransitions:['NewEntry']}});
    component.startEditing();
    component.startStructure('homonym');
    component.homonyms.removeAt(1);
    component.entryForm.controls.lemma.setValue('unsaved');
    component.entryForm.markAsDirty();
    const before=component.entryForm.getRawValue();
    const save=vi.fn();Object.assign(entriesService,{saveContent:save});
    component.saveContent();
    expect(save).not.toHaveBeenCalled();expect(component.returnToNewEntry()).toBe(true);
    component.returnToNewEntry.set(false);
    expect(component.entryForm.getRawValue()).toEqual(before);
    component.saveContent();
    Object.assign(entriesService,{changeStatus:()=>throwError(()=>new HttpErrorResponse({status:403,error:{message:'Denied'}}))});
    component.confirmReturnToNewEntry();
    expect(component.entryForm.getRawValue()).toEqual(before);
    expect(component.entryForm.dirty).toBe(true);
    expect(component.entry()?.status).toBe('ZhReview');
  });

  it('discards unsaved edits only after a successful return of the saved version', () => {
    component.entry.set({...entry,status:'ZhReview',capabilities:{canEditContent:true,allowedStatusTransitions:['NewEntry']}});
    component.startEditing();component.startStructure('homonym');component.homonyms.removeAt(1);
    component.entryForm.controls.lemma.setValue('unsaved');component.entryForm.markAsDirty();
    Object.assign(collaborationService,{getReferenceMaterial:()=>of(null)});
    const result=new Subject<EntryDetail>();
    Object.assign(entriesService,{changeStatus:()=>result});
    component.saveContent();component.confirmReturnToNewEntry();
    expect(component.entryForm.controls.lemma.value).toBe('unsaved');
    result.next({...entry,status:'NewEntry',rowVersion:8});result.complete();
    expect(component.entryForm.controls.lemma.value).toBe(entry.lemma);
    expect(component.homonyms.length).toBe(0);
    expect(component.entryForm.pristine).toBe(true);
    expect(component.entry()?.rowVersion).toBe(8);
    expect(component.editing()).toBe(true);
  });
  it('refreshes the entry history each time it opens and labels status transitions', () => {
    component.setTab('history');
    component.setTab('content');
    component.setTab('history');
    expect(entriesService.historyRequests).toBe(2);
    expect(component.historyActionLabel('CommentAdded')).toBe('Comment added · 已添加评论');
    expect(component.historyDetail({ action: 'StatusChanged', oldValue: '{"status":"ZhReview"}',
      newValue: '{"status":"KaReview"}', notes: null } as any)).toBe(
        component.statusLabel('ZhReview') + ' → ' + component.statusLabel('KaReview'));
  });
  it('displays the assigned pronunciation while preserving a stored Chinese label', () => {
    component.startStructure('homonym');
    const node = component.homonyms.at(0);
    node.get('text')?.setValue('介');
    component.pinyins.push(new FormBuilder().group({ id: [1], value: ['jiè'], order: [0] }));
    component.setHomographLabelMode(node, 'labelWithPinyin');
    component.linkHomographPronunciation(node, '0');
    expect(component.homographParts(0).text).toBe('jiè');
    expect(node.getRawValue()).toMatchObject({
      text: '介',
      pinyinId: 1,
      labelMode: 'labelWithPinyin',
    });
  });
  it('shows inherited markers without adding copies to the child form', () => {
    component.startStructure('homonym');
    const homonym = component.homonyms.at(0),
      fb = new FormBuilder();
    component
      .formArrayAt(homonym, 'markers')
      .push(fb.group({ id: [1], category: ['Style'], value: ['文'] }));
    const groups = component.formArrayAt(homonym, 'gramGroups');
    component.addGroupTo(groups);
    component
      .formArrayAt(groups.at(0), 'markers')
      .push(fb.group({ id: [2], category: ['Domain'], value: ['法'] }));
    const senses = component.formArrayAt(groups.at(0), 'senses');
    if (!senses.length) component.addSenseTo(senses);
    expect(component.inheritedNodeMarkers(senses.at(0)).map((m) => m.value)).toEqual(['文', '法']);
    expect(component.formArrayAt(senses.at(0), 'markers').length).toBe(0);
  });
  it('loads route changes and ignores a delayed response from the previous entry', () => {
    const params = new BehaviorSubject(convertToParamMap({ id: '14' }));
    const oldResponse = new Subject<EntryDetail>(),
      newResponse = new Subject<EntryDetail>();
    const getById = vi.fn((id: number) => (id === 14 ? oldResponse : newResponse));
    Object.assign(TestBed.inject(ActivatedRoute), {
      paramMap: params,
      snapshot: {
        data: {},
        queryParamMap: convertToParamMap({}),
        paramMap: convertToParamMap({ id: '14' }),
      },
    });
    Object.assign(entriesService, { getById, getVocabularies: () => of([]) });
    Object.assign(collaborationService, {
      getComments: () => of([]),
      getSupportMaterials: () => of([]),
      getReferenceMaterial: () => of(null),
    });
    Object.assign(TestBed.inject(MediaService), { listForEntry: () => of([]) });
    component.ngOnInit();
    params.next(convertToParamMap({ id: '29' }));
    newResponse.next({ ...entry, id: 29, lemma: '空测' });
    oldResponse.next(entry);
    expect(getById.mock.calls).toEqual([[14], [29]]);
    expect(component.entry()?.id).toBe(29);
    expect(component.entryForm.controls.lemma.value).toBe('空测');
  });
  it('reattaches the selected image without creating a new media identity', () => {
    component.entryForm.markAsPristine();
    const asset = {
      id: 12,
      entryId: 14,
      originalFilename: 'image.png',
      placement: 'sense:138',
    } as any;
    component.media.set([asset]);
    component.startMediaReattachment(asset);
    component.startStructure('sense');
    const sense = component.rootSenses.at(0);
    sense.get('id')?.setValue(71);
    const textarea = document.createElement('textarea');
    textarea.value = 'before after';
    textarea.setSelectionRange(7, 7);
    component.openNodeMedia('sense', sense, textarea, 'definition');
    const reattach = vi
      .fn()
      .mockReturnValue(of({ ...asset, placement: component.mediaPlacement() }));
    Object.assign(TestBed.inject(MediaService), { reattach });
    component.entryForm.markAsPristine();
    component.confirmMediaReattachment();
    expect(reattach).toHaveBeenCalledWith(12, component.mediaPlacement());
    expect(component.media().map((m) => m.id)).toEqual([12]);
    expect(component.reattachingMedia()).toBeNull();
  });
  it('blocks publishing without Pinyin even when a definition is complete', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('中国');
    component.startStructure('sense');
    component.rootSenses.at(0).get('definition')?.setValue('განმარტება');
    component.pinyins.clear();
    component.entryForm.markAsPristine();
    component.changeStatus('Published');
    expect(component.statusConfirmation()).toBeNull();
    expect(component.validationIssues().some(i=>i.path==='pinyins' && i.message.includes('pinyin'))).toBe(true);
    expect(entriesService.statusRequests).toHaveLength(0);
  });
  it('accepts a reference-only sense for publication and rejects its empty target', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('中国');
    component.startStructure('sense');
    const fb = TestBed.inject(FormBuilder);
    component.pinyins.clear();
    component.pinyins.push(fb.group({ id: [1], value: ['Zhōngguó'], order: [0] }));
    const references = component.rootSenses.at(0).get('crossReferences') as FormArray<FormGroup>;
    references.push(
      fb.group({
        type: ['equivalent'],
        target: ['测试'],
        targetEntryId: [9],
        placement: ['Attached'],
      }),
    );
    component.entryForm.markAsPristine();
    component.changeStatus('Published');
    expect(component.statusError()).toBeNull();
    expect(component.statusConfirmation()).toBe('Published');
    component.cancelStatusChange();
    references.at(0).patchValue({ target: '', targetEntryId: null });
    component.entryForm.markAsPristine();
    component.changeStatus('Published');
    expect(component.statusConfirmation()).toBeNull();
    expect(component.validationIssues().some(i=>i.message === component.validationText.EmptySense)).toBe(true);
  });
  it('keeps the draft editable when its title duplicates another entry', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('duplicate');
    Object.assign(entriesService, {
      saveContent: () =>
        throwError(
          () =>
            new HttpErrorResponse({
              status: 409,
              error: { code: 'duplicate_title', message: 'სტატია ამ სათაურით უკვე არსებობს.' },
            }),
        ),
    });
    component.saveContent();
    expect(component.saveError()).toBe('This headword already exists. · 该词目已存在。');
    expect(component.concurrencyConflict()).toBe(false);
    expect(component.editing()).toBe(true);
    expect(component.entryForm.controls.lemma.value).toBe('duplicate');
  });
  it('saves incomplete new-entry structure with a warning instead of blocking the draft', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('草稿');
    component.startStructure('grammar');
    const save = vi.fn().mockReturnValue(of(entry));
    Object.assign(entriesService, { saveContent: save });
    component.saveContent();
    expect(save).toHaveBeenCalled();
    expect(component.draftWarning()).toContain('Changes saved. Some fields are incomplete.');
  });
  it('collapses reference groups independently and opens a private message for the selected author', () => {
    component.toggleReferenceGroup('g1');
    component.toggleReferenceGroup('g3');
    component.toggleReferenceGroup('g1');
    expect(component.collapsedReferenceGroups()).toEqual(['g3']);
    component.openPrivateMessage({ authorEditorId: 9, authorDisplayName: 'Editor' } as any);
    expect(component.privateMessageRecipient()).toEqual({ id: 9, name: 'Editor' });
    expect(component.privateMessageText()).toBe('');
  });

  it('cancels a pending status change without sending a request', () => {
    component.changeStatus('ZhReview');
    component.cancelStatusChange();

    expect(component.statusConfirmation()).toBeNull();
    expect(entriesService.statusRequests).toHaveLength(0);
  });

  it('sends the status request only after confirmation', () => {
    (component as any).populateEntryForm({...entry, senses:[{number:1,definition:'',examples:[],markers:[],crossReferences:[{type:'see',targetEntryId:9}]}]});
    component.changeStatus('ZhReview');
    component.confirmStatusChange();

    expect(entriesService.statusRequests).toEqual([{ id: entry.id, targetStatus: 'ZhReview' }]);
    expect(component.statusConfirmation()).toBeNull();
    expect(component.entry()?.status).toBe('ZhReview');
  });

  it('starts exactly two empty homographs and lets the editor choose POS or direct sense', () => {
    component.startStructure('homonym');
    expect(component.homonyms.length).toBe(2);
    const first = component.homonyms.at(0);
    expect(component.formArrayAt(first, 'gramGroups').length).toBe(0);
    component.addSenseTo(component.formArrayAt(first, 'directSenses'));
    expect(component.formArrayAt(first, 'directSenses').length).toBe(1);
    component.addGroupTo(component.formArrayAt(component.homonyms.at(1), 'gramGroups'));
    expect(component.formArrayAt(component.homonyms.at(1), 'gramGroups').length).toBe(1);
    component.removeHomonym(0);
    expect(component.homonyms.length).toBe(2);
    expect(component.pendingHomonymRemoval()).toBe(0);
    component.confirmHomonymRemoval();
    expect(component.homonyms.length).toBe(1);
  });
  it('keeps numbering separate from manually entered homograph suffixes and recalculates it', () => {
    component.startStructure('homonym');
    component.homonyms.at(0).get('text')!.setValue('XINGHUA 1');
    component.homonyms.at(1).get('text')!.setValue('XINGHUA 2');
    expect(component.homographParts(0)).toEqual({ text: 'XINGHUA', number: 1 });
    expect(component.homographParts(1)).toEqual({ text: 'XINGHUA', number: 2 });
    component.removeHomonym(0);
    component.pendingHomonymRemoval.set(null);
    expect(component.homonyms.length).toBe(2);
    component.removeHomonym(0);
    component.confirmHomonymRemoval();
    expect(component.homographParts(0)).toEqual({ text: 'XINGHUA', number: null });
  });
  it('groups late and nested replies with their original topic while new topics remain separate', () => {
    const comment = (id: number, parent: number | null, time: number) =>
      ({ id, replyToCommentId: parent, createdAtUtc: `2026-10-28T10:0${time}:00Z` }) as any;
    component.comments.set([
      comment(1, null, 0),
      comment(2, null, 1),
      comment(3, 1, 2),
      comment(4, 3, 3),
      comment(5, 2, 4),
    ]);
    expect(
      component.commentThreads().map((thread) => thread.comments.map((comment) => comment.id)),
    ).toEqual([
      [1, 3, 4],
      [2, 5],
    ]);
  });
  it('includes the entered homonym text in the save request', () => {
    component.startStructure('homonym');
    component.homonyms.at(0).get('text')?.setValue('同形词');

    const request = (
      component as unknown as {
        toSaveRequest: (rowVersion: number) => { homonyms: Array<{ text: string }> };
      }
    ).toSaveRequest(entry.rowVersion);

    expect(request.homonyms[0].text).toBe('同形词');
  });

  it('cancels unsaved nested changes and returns to read-only', () => {
    expect(component.canEditFields()).toBe(false);
    component.startEditing();
    expect(component.canEditFields()).toBe(true);
    component.entryForm.controls.lemma.setValue('unsaved');
    component.startStructure('homonym');
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    component.cancelEditing();
    expect(component.entryForm.controls.lemma.value).toBe(entry.lemma);
    expect(component.homonyms.length).toBe(entry.homonyms.length);
    expect(component.canEditFields()).toBe(false);
  });

  it('toggles frames without modifying entry content', () => {
    const before = component.entryForm.getRawValue();
    const visible = component.framesVisible();
    component.toggleFrames();
    expect(component.framesVisible()).toBe(!visible);
    expect(component.entryForm.getRawValue()).toEqual(before);
    component.toggleFrames();
  });

  it('limits homographs and prevents mixed direct-sense/POS structures', () => {
    component.startStructure('homonym');
    for (let i = 0; i < 12; i++) component.addHomonym();
    expect(component.homonyms.length).toBe(10);
    const h = component.homonyms.at(0);
    const groups = component.formArrayAt(h, 'gramGroups');
    const senses = component.formArrayAt(h, 'directSenses');
    component.addSenseTo(senses);
    component.addGroupTo(groups);
    expect(groups.length).toBe(0);
    component.removeSenseFrom(senses, 0);
    component.addGroupTo(groups);
    component.addSenseTo(senses);
    expect(senses.length).toBe(0);
    const childSenses = component.formArrayAt(groups.at(0), 'senses');
    component.removeSenseFrom(childSenses, 0);
    expect(childSenses.length).toBe(1);
  });

  it('updates linked homograph labels when pronunciation changes and preserves the selection', () => {
    component.startStructure('homonym');
    component.pinyins.push(
      new FormGroup({
        id: new FormControl(7),
        value: new FormControl('hé'),
        order: new FormControl(0),
      }),
    );
    const node = component.homonyms.at(0);
    component.linkHomographPronunciation(node, '0');
    expect(component.homographLabel(0)).toBe('hé');
    component.pinyins.at(0).get('value')?.setValue('huó');
    expect(component.homographLabel(0)).toBe('huó');
    expect(node.get('pinyinId')?.value).toBe(7);
    expect(component.homographPronunciationIndex(node)).toBe('0');
  });
  it('preserves existing POS and sense controls when adding homographs', () => {
    component.startStructure('grammar');
    const group = component.rootGramGroups.at(0);
    group.get('pos')?.setValue('名');
    component.addHomonym();
    expect(component.homonyms.length).toBe(2);
    expect(component.rootGramGroups.length).toBe(0);
    expect(component.formArrayAt(component.homonyms.at(0), 'gramGroups').at(0)).toBe(group);
  });

  it('preserves the typed image name when selecting an image file', () => {
    component.mediaDisplayName.set('ჩემი სურათი');
    const input = document.createElement('input');
    Object.defineProperty(input, 'files', {
      value: [new File(['image'], 'different-filename.png', { type: 'image/png' })],
    });
    vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:test');
    component.selectMedia({ target: input } as unknown as Event);
    expect(component.mediaDisplayName()).toBe('ჩემი სურათი');
  });

  it('uses the last focused field of each example for the single image button', () => {
    const first = new FormGroup({}),
      second = new FormGroup({});
    const chinese = document.createElement('textarea'),
      georgian = document.createElement('textarea');
    const open = vi.spyOn(component, 'openNodeMedia').mockImplementation(() => {});
    component.openExampleMedia(first, chinese, georgian);
    expect(open).not.toHaveBeenCalled();
    component.rememberExampleMediaField(first, 'zh');
    component.rememberExampleMediaField(second, 'ka');
    component.openExampleMedia(first, chinese, georgian);
    expect(open).toHaveBeenLastCalledWith('example', first, chinese, 'zh');
    component.rememberExampleMediaField(first, 'ka');
    component.openExampleMedia(first, chinese, georgian);
    expect(open).toHaveBeenLastCalledWith('example', first, georgian, 'ka');
  });

  it('uploads an image at the cursor and resolves its saved placement on reload', () => {
    component.startEditing();
    component.startStructure('sense');
    const sense = component.rootSenses.at(0);
    sense.get('id')?.setValue(71);
    const field = document.createElement('textarea');
    field.value = 'before after';
    field.setSelectionRange(7, 7);
    sense.get('definition')?.setValue(field.value);
    component.openNodeMedia('sense', sense, field, 'definition');
    const file = new File(['image'], 'image.png', { type: 'image/png' });
    const asset = {
      id: 19,
      originalFilename: 'image.png',
      placement: component.mediaPlacement(),
      storageUrl: '/media/19/content',
    };
    const upload = vi.fn().mockReturnValue(of(asset));
    Object.assign(TestBed.inject(MediaService), {
      upload,
      getContent: () => of(new Blob(['image'])),
    });
    vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:test');
    component.selectedMedia.set(file);
    component.mediaDisplayName.set('image');
    component.uploadMedia();
    expect(upload).toHaveBeenCalledWith(
      entry.id,
      file,
      asset.placement,
      component.mediaDisplayName(),
    );
    expect(component.nodeMedia('sense', sense)).toEqual([]);
    expect(component.inlineNodeMedia('sense', sense, 'definition')).toEqual([
      { id: 19, offset: 7, url: 'blob:test', alt: 'image.png', label: 'image' },
    ]);
    const reloaded = JSON.parse(JSON.stringify(asset));
    component.media.set([reloaded]);
    sense.get('definition')?.setValue('new before after');
    expect(component.inlineNodeMedia('sense', sense, 'definition')[0].offset).toBe(11);
    expect(component.selectedMedia()).toBeNull();
    expect(component.mediaSaving()).toBe(false);
  });

  it('targets media by stable block id and blocks unsaved-block uploads', () => {
    component.startEditing();
    component.startStructure('sense');
    const sense = component.rootSenses.at(0);
    component.openNodeMedia('sense', sense, document.createElement('textarea'), 'definition');
    component.selectedMedia.set(new File(['x'], 'image.png', { type: 'image/png' }));
    component.uploadMedia();
    expect(component.mediaSaving()).toBe(false);
    sense.get('id')?.setValue(71);
    component.openNodeMedia('sense', sense, document.createElement('textarea'), 'definition');
    expect(JSON.parse(component.mediaPlacement().slice(7)).nodeId).toBe(71);
    component.media.set([
      { id: 1, placement: 'sense:71' },
      { id: 2, placement: 'example:71' },
    ] as any);
    expect(component.nodeMedia('sense', sense).map((x) => x.id)).toEqual([1]);
  });

  it('resizes paired example text within reference limits without editing content', () => {
    const first = document.createElement('textarea');
    const second = document.createElement('textarea');
    first.style.fontSize = '16px';
    second.style.fontSize = '16px';
    first.value = '中文';
    second.value = 'ქართული';
    document.body.append(first, second);
    component.resizeEditorText([first, second], 1);
    expect(first.style.fontSize).toBe('17px');
    expect(second.style.fontSize).toBe('17px');
    component.resizeEditorText([first], 100);
    component.resizeEditorText([second], -100);
    expect(first.style.fontSize).toBe('40px');
    expect(second.style.fontSize).toBe('12px');
    expect(first.value).toBe('中文');
    expect(second.value).toBe('ქართული');
    first.remove();
    second.remove();
  });

  it('blocks a status transition when reference changes are unsaved', () => {
    component.referenceForm.controls.g1.setValue('unsaved');
    component.referenceForm.markAsDirty();
    component.changeStatus('Ready');
    expect(component.statusConfirmation()).toBeNull();
    expect(component.statusError()).toContain('Save');
  });

  it('shows the actual direct-sense and example hierarchy', () => {
    component.startStructure('sense');
    component.addExampleTo(component.formArrayAt(component.rootSenses.at(0), 'examples'));
    expect(component.structureLines()).toEqual(['Entry → ∅ H → ∅ POS → S1 → E (1)']);
  });

  it('opens a newly added example with both language controls available', () => {
    component.startStructure('sense');
    component.startEditing();
    const examples = component.formArrayAt(component.rootSenses.at(0), 'examples');
    component.addExampleTo(examples);
    const example = examples.at(0);
    expect(example.get('zh')?.value).toBe('');
    expect(example.get('ka')?.value).toBe('');
    expect(component.activeEditorNode()).toBe(example);
    expect(component.canEditFields()).toBe(true);
  });

  it('opens the embedded notes panel on reference material by default', () => {
    expect(component.notesTab()).toBe('reference');

    component.setNotesTab('support');

    expect(component.notesTab()).toBe('support');
    expect(component.supportLanguageLabel('Chinese')).toBe('Chinese · 中文');
  });

  it('archives a comment only after confirmation and retains its read-only thread context', () => {
    component.comments.set([{id:31,authorEditorId:7,commentText:'Keep for context',status:'Open'} as any]);
    component.requestCommentDelete(31);

    expect(component.pendingCommentDeleteId()).toBe(31);
    expect(collaborationService.deletedComments).toEqual([]);

    component.deleteComment(31);

    expect(collaborationService.deletedComments).toEqual([31]);
    expect(component.pendingCommentDeleteId()).toBeNull();
    expect(component.comments()[0].status).toBe('Archived');
    expect(component.comments()[0].commentText).toBe('Keep for context');
    expect(component.canArchiveComment(component.comments()[0])).toBe(false);
    expect(component.canEditComment(component.comments()[0])).toBe(false);
  });

  it('does not delete support material until deletion is confirmed', () => {
    component.requestSupportMaterialDelete(42);

    expect(component.pendingSupportMaterialDeleteId()).toBe(42);
    expect(collaborationService.deletedSupportMaterials).toEqual([]);

    component.deleteSupportMaterial(42);

    expect(collaborationService.deletedSupportMaterials).toEqual([{ entryId: entry.id, id: 42 }]);
    expect(component.pendingSupportMaterialDeleteId()).toBeNull();
  });

  it('starts a direct grammar group structure', () => {
    component.startStructure('grammar');

    expect(component.structureKind()).toBe('grammar');
    expect(component.rootGramGroups.length).toBe(1);
    expect(component.formArrayAt(component.rootGramGroups.at(0), 'senses').length).toBe(1);
  });

  it('keeps inline elements on the grammar group where they were added', () => {
    component.startStructure('grammar');
    component
      .formArrayAt(component.rootGramGroups.at(0), 'markers')
      .push(new FormBuilder().group({ id: [null], category: ['Style'], value: ['bookish'] }));
    component.addGroupTo(component.rootGramGroups);

    const request = (
      component as unknown as {
        toSaveRequest: (rowVersion: number) => {
          gramGroups: Array<{ markers: Array<{ category: string; value: string }> }>;
        };
      }
    ).toSaveRequest(entry.rowVersion);

    expect(request.gramGroups).toHaveLength(2);
    expect(request.gramGroups[0].markers).toEqual([
      { id: null, category: 'Style', value: 'bookish' },
    ]);
    expect(request.gramGroups[1].markers).toEqual([]);
  });

  it('starts a direct POS structure with an implicit sense', () => {
    component.startStructure('pos');

    expect(component.structureKind()).toBe('pos');
    expect(component.directPoses.length).toBe(1);
    expect(component.formArrayAt(component.directPoses.at(0), 'senses').length).toBe(1);
  });

  it('starts a direct implicit sense structure', () => {
    component.startStructure('sense');

    expect(component.structureKind()).toBe('sense');
    expect(component.rootSenses.length).toBe(1);
  });
  it('edits linked homograph text through its existing pinyin control without changing its association', () => {
    component.startStructure('homonym');
    component.pinyins.push(new FormGroup({ id: new FormControl(7), value: new FormControl('hé'), order: new FormControl(0) }));
    const node = component.homonyms.at(0);
    component.linkHomographPronunciation(node, '0');
    const mode = node.get('labelMode')?.value;
    component.homographNameControl(node).setValue('huó');
    expect(component.pinyins.at(0).get('value')?.value).toBe('huó');
    expect(node.get('pinyinId')?.value).toBe(7);
    expect(node.get('labelMode')?.value).toBe(mode);
  });

  it('keeps independent homograph names separate from pinyin', () => {
    component.startStructure('homonym');
    const node = component.homonyms.at(0);
    node.patchValue({labelMode: 'labelWithPinyin', text: '介'});
    component.homographNameControl(node).setValue('界');
    expect(node.get('text')?.value).toBe('界');
    expect(component.pinyins.getRawValue()).toEqual([]);
  });

  it('does not activate a row when its ellipsis receives focus', () => {
    component.startEditing();
    component.startStructure('homonym');
    const node = component.homonyms.at(0);
    const button = document.createElement('button');
    button.className = 'row-menu-trigger';
    const event = new Event('focusin');
    Object.defineProperty(event, 'target', {value: button});
    component.activeEditorNode.set(null);
    component.activateEditorFromFocus(node, event);
    expect(component.activeEditorNode()).toBeNull();
    component.toggleEditorTools(node, new Event('click'));
    expect(component.activeEditorNode()).toBe(node);
    component.toggleEditorTools(node, new Event('click'));
    expect(component.activeEditorNode()).toBeNull();
  });

});
