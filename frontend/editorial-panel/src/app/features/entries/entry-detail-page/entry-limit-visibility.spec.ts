import { TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { FormBuilder } from '@angular/forms';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { EntryDetailPage } from './entry-detail-page';
import { RepeatableTextList } from '../../../shared/repeatable-text-list/repeatable-text-list';
import { AuthService } from '../../../core/services/auth.service';
import { EntriesService } from '../../../core/services/entries.service';
import { CollaborationService } from '../../../core/services/collaboration.service';
import { MediaService } from '../../../core/services/media.service';
import { validationText } from '../../../core/i18n/entry-validation-messages';

it('hides both quantity hints in reading and Preview, shows them only after an extra-add attempt in Edit, and preserves article data', () => {
  // Exercise the actual page and both child templates without connecting to or editing production data.
  const lifecycle = vi.spyOn(EntryDetailPage.prototype, 'ngOnInit').mockImplementation(() => {});
  const preferenceKey='cx-entry-editor-show-structure';
  const originalPreference=localStorage.getItem(preferenceKey);
  localStorage.removeItem(preferenceKey);
  const saveContent = vi.fn();
  TestBed.configureTestingModule({providers:[
    FormBuilder, provideRouter([]),
    {provide:ActivatedRoute,useValue:{snapshot:{data:{},paramMap:{get:()=> '17'}}}},
    {provide:AuthService,useValue:{editor:()=>({id:1,role:'SuperAdmin',displayName:'Test editor'})}},
    {provide:EntriesService,useValue:{saveContent}},
    {provide:CollaborationService,useValue:{}},
    {provide:MediaService,useValue:{}},
  ]});
  const fixture=TestBed.createComponent(EntryDetailPage);
  const page=fixture.componentInstance;
  const article:any={id:17,lemma:'测试',pinyin:'cèshì',pinyins:[{id:1,value:'cèshì',order:0}],
    complexForms:[{id:2,value:'測試',order:0}],status:'NewEntry',mainAuthorDisplayName:null,lastEditorDisplayName:'Test editor',
    updatedAtUtc:'2026-12-11T05:00:00Z',createdAtUtc:'2026-12-11T05:00:00Z',rowVersion:1,
    homonyms:[],gramGroups:[],directPoses:[],senses:[],markers:[],crossReferences:[],
    capabilities:{canEditContent:true,allowedStatusTransitions:['ZhReview']}};
  page.entry.set(article);page.loading.set(false);(page as any).populateEntryForm(article);
  const original=page.entryForm.getRawValue();
  const check=(visible:boolean, editable=false) => {
    fixture.detectChanges();
    const lists=fixture.debugElement.queryAll(By.directive(RepeatableTextList));
    expect(lists).toHaveLength(2);
    for(const [index,text] of [validationText.PinyinLimit,validationText.TraditionalLimit].entries()) {
      expect(lists[index].nativeElement.textContent.includes(text)).toBe(visible);
      expect(lists[index].componentInstance.readonly).toBe(!editable);
    }
  };
  try {
    check(false); // Reading: editing has not been entered.
    page.startEditing();check(false, true);
    const lists=fixture.debugElement.queryAll(By.directive(RepeatableTextList));
    for (const list of lists) {
      const child=list.componentInstance as RepeatableTextList;
      child.maxItems=child.items.length;
      list.nativeElement.querySelector('.compact-add').click();
      expect(child.editorOpen()).toBe(false);
    }
    check(true, true);
    page.toggleReaderPreview();check(false);
    page.toggleReaderPreview();check(true, true);
    const confirmation=vi.spyOn(window,'confirm').mockReturnValue(true);
    page.cancelEditing();check(false);confirmation.mockRestore();
    expect(page.entryForm.getRawValue()).toEqual(original);
    expect(saveContent).not.toHaveBeenCalled();
    expect(page.structureVisible()).toBe(false);
    page.toggleStructure();
    const nextPage=TestBed.createComponent(EntryDetailPage);
    expect(nextPage.componentInstance.structureVisible()).toBe(true);
    nextPage.componentInstance.toggleStructure();
    nextPage.destroy();
    const reloadedPage=TestBed.createComponent(EntryDetailPage);
    expect(reloadedPage.componentInstance.structureVisible()).toBe(false);
    reloadedPage.destroy();
  } finally {
    lifecycle.mockRestore();fixture.destroy();
    if(originalPreference===null)localStorage.removeItem(preferenceKey);
    else localStorage.setItem(preferenceKey,originalPreference);
  }
});
