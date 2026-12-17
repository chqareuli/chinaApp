import { TestBed } from '@angular/core/testing';
import { FormBuilder } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { EntryDetail } from '../../../core/models/entry.models';
import { EntriesService } from '../../../core/services/entries.service';
import { AuthService } from '../../../core/services/auth.service';
import { CollaborationService } from '../../../core/services/collaboration.service';
import { MediaService } from '../../../core/services/media.service';
import { EntryDetailPage } from './entry-detail-page';

describe('New entry in the full editor', () => {
  let component: EntryDetailPage;
  const navigate = vi.fn().mockResolvedValue(true);
  const create = vi.fn();
  const saveContent = vi.fn();
  const saveReferenceMaterial = vi.fn();
  let persisted: EntryDetail;

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        FormBuilder,
        { provide: ActivatedRoute, useValue: { snapshot: { data: { newEntry: true } } } },
        { provide: Router, useValue: { navigate } },
        {
          provide: EntriesService,
          useValue: {
            create,
            saveContent,
            getVocabularies: () => of([]),
            getHistory: () => of([]),
          },
        },
        {
          provide: AuthService,
          useValue: { editor: () => ({ role: 'Editor', displayName: 'Editor' }) },
        },
        { provide: CollaborationService, useValue: { saveReferenceMaterial } },
        { provide: MediaService, useValue: {} },
      ],
    });
    component = TestBed.runInInjectionContext(() => new EntryDetailPage());
    component.ngOnInit();
    persisted = { ...component.entry()!, id: 24, rowVersion: 3 };
    saveReferenceMaterial.mockImplementation((_id, body) => of(body));
    create.mockReturnValue(of(persisted));
    saveContent.mockImplementation((_id, body) => of({ ...persisted, ...body, rowVersion: 4 }));
  });

  it('does not create a server entry merely by opening the editor', () => {
    expect(component.isNew()).toBe(true);
    expect(component.loading()).toBe(false);
    expect(create).not.toHaveBeenCalled();
  });

  it('shows the lexical-content warning on the very first successful Save with only a headword and pinyin', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('草稿');
    component.pinyins.push(new FormBuilder().group({id:[null],value:['cǎogǎo'],order:[0]}));
    component.saveContent();
    expect(create).toHaveBeenCalledOnce();
    expect(saveContent).toHaveBeenCalledOnce();
    expect(component.validationIssues().some(i=>i.message===component.validationText.EmptyEntry)).toBe(true);
    expect(component.draftWarning()).toBe(component.validationText.SavedIncomplete);
    expect(component.isNew()).toBe(false);
  });

  it('saves structure entered before the first save using the created row version', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('测试');
    component.startStructure('sense');
    component.rootSenses.at(0).get('definition')!.setValue('ტესტი');
    component.saveContent();
    expect(create).toHaveBeenCalledOnce();
    expect(saveContent).toHaveBeenCalledWith(
      24,
      expect.objectContaining({
        lemma: '测试',
        rowVersion: 3,
        senses: [expect.objectContaining({ definition: 'ტესტი' })],
      }),
    );
    expect(navigate).toHaveBeenCalledWith(['/adminpanel/entries', 24], { replaceUrl: true });
  });

  it('saves G1–G5 with the main Save on a new entry', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('测试');
    component.referenceForm.setValue({g1:'ერთი',g2:'ორი',g3:'სამი',g4:'ოთხი',g5:'ხუთი'});
    component.referenceForm.markAsDirty();
    component.saveContent();
    expect(saveReferenceMaterial).toHaveBeenCalledWith(24, {g1:'ერთი',g2:'ორი',g3:'სამი',g4:'ოთხი',g5:'ხუთი'});
    expect(component.referenceForm.pristine).toBe(true);
    expect(component.saveSuccess()).toBe(true);
  });

  it('retains reference text and updated version when reference save fails, then retries', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('测试');
    component.referenceForm.controls.g1.setValue('შენარჩუნდეს');
    component.referenceForm.markAsDirty();
    saveReferenceMaterial.mockReturnValueOnce(throwError(() => new HttpErrorResponse({status:500})));
    component.saveContent();
    expect(component.editing()).toBe(true);
    expect(component.referenceForm.controls.g1.value).toBe('შენარჩუნდეს');
    expect(component.entry()?.rowVersion).toBe(4);
    expect(navigate).not.toHaveBeenCalled();
    component.saveContent();
    expect(create).toHaveBeenCalledOnce();
    expect(component.saveSuccess()).toBe(true);
  });

  it('retains edits and retries the same draft if saving content fails after creation', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('测试');
    saveContent.mockReturnValueOnce(throwError(() => new HttpErrorResponse({ status: 500 })));
    component.saveContent();
    expect(component.editing()).toBe(true);
    expect(component.entry()?.id).toBe(24);
    expect(component.entryForm.controls.lemma.value).toBe('测试');
    expect(navigate).not.toHaveBeenCalled();
    component.saveContent();
    expect(create).toHaveBeenCalledOnce();
    expect(saveContent).toHaveBeenCalledTimes(2);
    expect(component.saveSuccess()).toBe(true);
    expect(component.editing()).toBe(false);
  });
  it('keeps unsaved definitions and examples when preview is opened and closed', () => {
    component.startEditing();
    component.entryForm.controls.lemma.setValue('累');
    component.startStructure('sense');
    const sense = component.rootSenses.at(0);
    sense.get('definition')!.setValue('შეუნახავი განმარტება');
    const examples = component.formArrayAt(sense, 'examples');
    component.addExampleTo(examples);
    examples.at(0).patchValue({ zh: '累年而成', ka: 'შეუნახავი თარგმანი' });
    const draft = component.entryForm.getRawValue();
    component.toggleReaderPreview();
    expect(component.readerPreview()).toBe(true);
    expect(component.canEditFields()).toBe(false);
    expect(component.editing()).toBe(true);
    expect(component.entryForm.getRawValue()).toEqual(draft);
    component.toggleReaderPreview();
    expect(component.canEditFields()).toBe(true);
    expect(component.entryForm.getRawValue()).toEqual(draft);
    expect(create).not.toHaveBeenCalled();
  });

});
