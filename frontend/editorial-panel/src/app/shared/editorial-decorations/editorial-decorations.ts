import { uiText } from '../../core/i18n/ui-text';
import { validationText } from '../../core/i18n/entry-validation-messages';
import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  DestroyRef,
  EventEmitter,
  inject,
  Input,
  OnChanges,
  Output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  AbstractControl,
  FormArray,
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import {
  catchError,
  debounceTime,
  distinctUntilChanged,
  finalize,
  map,
  of,
  Subject,
  switchMap,
  Subscription,
} from 'rxjs';
import {
  CrossReferenceTarget,
  EditorialMarker,
  EntrySummary,
  VocabularyItem,
} from '../../core/models/entry.models';
import { CrossReferenceText } from '../cross-reference-text';
import { spacedInsertion } from '../inline-spacing';
import { EntriesService } from '../../core/services/entries.service';

type MarkerCategory = EditorialMarker['category'];

@Component({
  selector: 'app-editorial-decorations',
  imports: [ReactiveFormsModule, CrossReferenceText],
  templateUrl: './editorial-decorations.html',
  styleUrl: './editorial-decorations.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EditorialDecorations implements OnChanges {
  readonly validationText = validationText;
  inheritedStyleRepeated(): boolean {
    const inherited = new Set(this.inheritedMarkers.filter(m => m.category === 'Style').map(m => m.value));
    return this.markers.controls.some(m => m.get('category')?.value === 'Style' && inherited.has(m.get('value')?.value)) ||
      (this.markerEditorOpen() && this.markerDraft.controls.category.value === 'Style' && inherited.has(this.markerDraft.controls.value.value ?? ''));
  }
  readonly uiText = uiText;

  private readonly fb = new FormBuilder();
  private readonly entries = inject(EntriesService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly targetQueries = new Subject<string>();

  @Input({ required: true }) markers!: FormArray<FormGroup>;
  @Input({ required: true }) crossReferences!: FormArray<FormGroup>;
  @Input() vocabularies: VocabularyItem[] = [];
  @Input() readonly = false;
  @Input() inheritedMarkers: EditorialMarker[] = [];
  @Input() scopeOnly = false;
  @Input() textField?: HTMLTextAreaElement;
  @Input() textControl: AbstractControl | null = null;
  @Input() fieldName = 'definition';
  private insertionRange: { start: number; end: number } | null = null;
  private observedControl: AbstractControl | null = null;
  private textSubscription?: Subscription;
  private observedAnnotations: FormArray<FormGroup>[] = [];
  private annotationSubscription?: Subscription;
  ngOnChanges(): void {
    // Editor and readonly preview share mutable form arrays, so OnPush needs
    // notification even when the input array identity stays the same.
    const annotations = [this.markers, this.crossReferences];
    if (annotations.some((array, index) => array !== this.observedAnnotations[index])) {
      this.annotationSubscription?.unsubscribe();
      this.observedAnnotations = annotations;
      this.annotationSubscription = new Subscription();
      for (const array of annotations) {
        this.annotationSubscription.add(array?.valueChanges
          .pipe(takeUntilDestroyed(this.destroyRef))
          .subscribe(() => this.changeDetector.markForCheck()));
      }
    }
    if (this.observedControl === this.textControl) return;
    this.textSubscription?.unsubscribe();
    this.observedControl = this.textControl;
    let previous = String(this.textControl?.value ?? '');
    this.textSubscription = this.textControl?.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        const next = String(value ?? '');
        this.reconcileText(previous, next);
        previous = next;
      });
  }
  reconcileText(previous: string, next: string): void {
    let start = 0;
    while (start < previous.length && start < next.length && previous[start] === next[start])
      start++;
    let oldEnd = previous.length,
      newEnd = next.length;
    while (oldEnd > start && newEnd > start && previous[oldEnd - 1] === next[newEnd - 1]) {
      oldEnd--;
      newEnd--;
    }
    for (const annotations of [this.markers, this.crossReferences]) {
      for (let i = annotations.length - 1; i >= 0; i--) {
        const item = annotations.at(i);
        if (item.get('textField')?.value !== this.fieldName) continue;
        const offset = item.get('textOffset')?.value,
          text = item.get('displayText')?.value;
        if (typeof offset !== 'number' || !text) continue;
        if (offset >= oldEnd) item.get('textOffset')?.setValue(offset + newEnd - oldEnd);
        else if (offset + text.length > start) annotations.removeAt(i);
      }
    }
  }
  private insertText(text: string): number | null {
    if (!this.textControl || !this.textField) return null;
    const value = String(this.textControl.value ?? '');
    const range = this.insertionRange ?? {
      start: this.textField.selectionStart,
      end: this.textField.selectionEnd,
    };
    const insertion = spacedInsertion(value, range.start, range.end, text);
    text = insertion.text;
    const shift = text.length - (range.end - range.start);
    for (const annotation of this.observedControl === this.textControl
      ? []
      : [...this.markers.controls, ...this.crossReferences.controls]) {
      if (annotation.get('textField')?.value !== this.fieldName) continue;
      const offset = annotation.get('textOffset')?.value;
      if (typeof offset === 'number' && offset >= range.end)
        annotation.get('textOffset')?.setValue(offset + shift);
    }
    this.textControl.setValue(value.slice(0, range.start) + text + value.slice(range.end));
    this.textControl.markAsDirty();
    this.textField.focus();
    this.textField.setSelectionRange(range.start + text.length, range.start + text.length);
    this.insertionRange = null;
    return insertion.tokenOffset;
  }
  @Input() layout: 'default' | 'definition' | 'example' = 'default';
  selectMarker(category: MarkerCategory, event: Event): void {
    const select = event.target as HTMLSelectElement;
    const value = select.value;
    select.value = '';
    if (!value || this.readonly || !this.valuesFor(category).some((v) => v.code === value)) return;
    if (category === 'Abbr' && this.textControl) {
      const displayText = this.markerValueLabel(category, value);
      const textOffset = this.insertText(displayText + ' ');
      this.markers.push(
        this.fb.group({
          id: [null],
          category: [category],
          value: [value],
          displayText: [displayText],
          textOffset: [textOffset],
          textField: [this.fieldName],
        }),
      );
      this.contentChanged.emit();
      return;
    }
    const same = this.markers.controls.filter((m) => m.get('category')?.value === category);
    if (
      same.some((m) => m.get('value')?.value === value) ||
      ((category === 'Style' || category === 'Domain') && same.length >= 2)
    )
      return;
    this.markers.push(
      this.fb.group({ id: [null as number | null], category: [category], value: [value] }),
    );
    this.contentChanged.emit();
  }
  markerLimit(category: MarkerCategory): boolean {
    return (
      (category === 'Style' || category === 'Domain') &&
      this.markers.controls.filter((m) => m.get('category')?.value === category).length >= 2
    );
  }
  @Output() readonly contentChanged = new EventEmitter<void>();

  readonly markerEditorOpen = signal(false);
  readonly markerEditingIndex = signal<number | null>(null);
  readonly xrEditorOpen = signal(false);
  readonly xrEditingIndex = signal<number | null>(null);
  readonly xrSuggestions = signal<EntrySummary[]>([]);
  readonly xrSearching = signal(false);
  readonly xrError = signal('');
  readonly xrTargets = signal<CrossReferenceTarget[]>([]);
  private editingTarget: number | null = null;
  private singleTargetId: string | null = null;

  readonly markerDraft = this.fb.group({
    category: ['Style' as MarkerCategory, Validators.required],
    value: ['', Validators.required],
  });
  readonly xrDraft = this.fb.group({
    type: ['see', Validators.required],
    target: ['', [Validators.maxLength(500)]],
    targetEntryId: [null as number | null],
    targetEntryLemma: [null as string | null],
    displayText: ['', Validators.maxLength(500)],
    targetSuffix: ['', Validators.maxLength(200)],
    targetDisplayText: ['', Validators.maxLength(500)],
    placement: ['Standalone', Validators.required],
  });

  readonly categories: Array<{ value: MarkerCategory; label: string }> = [
    { value: 'Style', get label() { return uiText('text_cb86eb2d914d'); } },
    { value: 'Domain', get label() { return uiText('text_f2ff83860a4d'); } },
    { value: 'Abbr', get label() { return uiText('text_7c6c8c44e82e'); } },
    { value: 'Lang', get label() { return uiText('text_e556285552ae'); } },
  ];
  readonly xrTypes = [
    { value: 'see', get label() { return uiText('text_2822b8ca3a75'); } },
    { value: 'seeAlso', get label() { return uiText('text_024d959d51f8'); } },
    { value: 'equivalent', get label() { return uiText('text_e4e0cfcc1b10'); } },
    { value: 'antonym', get label() { return uiText('text_e59a5d6837b2'); } },
  ];

  constructor() {
    this.targetQueries
      .pipe(
        map(query => query.trim()),
        debounceTime(150),
        distinctUntilChanged(),
        switchMap((query) => {
          const term = query.trim();
          if (!term) {
            this.xrSearching.set(false);
            return of([] as EntrySummary[]);
          }
          this.xrSearching.set(true);
          return this.entries.search(term, 6).pipe(
            catchError(() => of([] as EntrySummary[])),
            finalize(() => this.xrSearching.set(false)),
          );
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((suggestions) => {
        this.xrSuggestions.set(suggestions);
        const target = this.normalizeTarget(this.xrDraft.controls.target.value ?? '');
        const exactMatches = suggestions.filter(
          (item) => this.normalizeTarget(item.lemma) === target,
        );
        const exact = exactMatches.length === 1 ? exactMatches[0] : null;
        if (exact) {
          this.xrDraft.patchValue(
            { targetEntryId: exact.id, targetEntryLemma: exact.lemma },
            { emitEvent: false },
          );
        }
      });
  }

  valuesFor(
    category: MarkerCategory = this.markerDraft.controls.category.value ?? 'Style',
  ): VocabularyItem[] {
    return this.vocabularies.filter((item) => item.category === category.toLocaleLowerCase());
  }

  markerCategoryChanged(): void {
    this.markerDraft.controls.value.setValue(this.valuesFor()[0]?.code ?? '');
  }

  openMarkerAdd(category: MarkerCategory = 'Style'): void {
    this.xrEditorOpen.set(false);
    this.markerEditingIndex.set(null);
    this.markerDraft.setValue({ category, value: this.valuesFor(category)[0]?.code ?? '' });
    this.markerEditorOpen.set(true);
  }

  openMarkerEdit(index: number): void {
    const item = this.markers.at(index).getRawValue() as EditorialMarker;
    this.markerEditingIndex.set(index);
    this.markerDraft.setValue({ category: item.category, value: item.value });
    this.markerEditorOpen.set(true);
  }

  saveMarker(): void {
    if (this.markerDraft.invalid) return;
    const value = this.markerDraft.getRawValue();
    const editing = this.markerEditingIndex();
    if (editing === null) {
      this.markers.push(
        this.fb.group({
          id: [null as number | null],
          category: [value.category],
          value: [value.value],
        }),
      );
    } else {
      this.markers.at(editing).patchValue(value);
    }
    this.markerEditorOpen.set(false);
    this.contentChanged.emit();
  }

  removeMarker(index: number): void {
    const item = this.markers.at(index);
    const value = String(this.textControl?.value ?? '');
    const offset = item.get('textOffset')?.value;
    const text = item.get('displayText')?.value;
    this.markers.removeAt(index);
    if (
      item.get('textField')?.value === this.fieldName &&
      typeof offset === 'number' &&
      text &&
      value.slice(offset, offset + text.length) === text
    ) {
      this.textControl?.setValue(value.slice(0, offset) + value.slice(offset + text.length));
      this.textControl?.markAsDirty();
    }
    this.contentChanged.emit();
  }

  openXrAdd(): void {
    if (this.readonly) return;
    this.insertionRange = this.textField
      ? { start: this.textField.selectionStart, end: this.textField.selectionEnd }
      : null;
    this.markerEditorOpen.set(false);
    this.xrError.set('');
    this.xrEditingIndex.set(null);
    this.xrTargets.set([]);
    this.editingTarget = null;
    this.singleTargetId = null;
    this.xrDraft.setValue({
      type: 'see',
      target: '',
      targetEntryId: null,
      targetEntryLemma: null,
      displayText: '',
      targetSuffix: '',
      targetDisplayText: '',
      placement: this.textControl && this.textField ? 'Inline' : 'Attached',
    });
    this.xrSuggestions.set([]);
    this.xrEditorOpen.set(true);
  }

  openXrEdit(index: number): void {
    this.xrError.set('');
    const item = this.crossReferences.at(index).getRawValue();
    const grouped = (item.targets ?? []) as CrossReferenceTarget[];
    const lemma = grouped[0]?.targetEntryLemma || item.targetEntryLemma || grouped[0]?.target || item.target || '';
    const legacyStart = String(item.displayText ?? '').indexOf(lemma);
    const singleDisplay = grouped[0]?.displayText || (legacyStart >= 0
      ? String(item.displayText).slice(legacyStart).replace(/[)）]\s*$/, '').trim() : item.target || lemma);
    this.xrTargets.set(grouped.length > 1 ? structuredClone(grouped) : []);
    this.singleTargetId = grouped.length === 1 ? grouped[0].id : null;
    this.editingTarget = null;
    this.xrEditingIndex.set(index);
    this.xrDraft.setValue({
      type: item.type ?? 'see',
      target: grouped.length > 1 ? '' : lemma,
      targetEntryId: grouped.length > 1 ? null : (grouped[0]?.targetEntryId ?? item.targetEntryId ?? null),
      targetEntryLemma: grouped.length > 1 ? null : (grouped[0]?.targetEntryLemma ?? item.targetEntryLemma ?? null),
      displayText: item.displayText ?? '',
      targetSuffix: grouped.length > 1 ? '' : this.targetSuffix(grouped[0] ?? { target: lemma, displayText: singleDisplay } as CrossReferenceTarget),
      targetDisplayText: grouped.length > 1 ? '' : this.targetLabel(grouped[0] ?? { target: lemma, displayText: singleDisplay } as CrossReferenceTarget),
      placement: item.placement ?? 'Standalone',
    });
    this.xrSuggestions.set([]);
    this.targetQueries.next(grouped.length > 1 ? '' : (item.target ?? ''));
    this.xrEditorOpen.set(true);
  }

  targetChanged(inputValue?: string): void {
    // Read the visible IME input: Angular buffers formControlName until the
    // composition is committed (often by Space), but lookup must not wait.
    const target = inputValue ?? this.xrDraft.controls.target.value ?? '';
    if (inputValue !== undefined)
      this.xrDraft.controls.target.setValue(inputValue, { emitEvent:false, emitModelToViewChange:false });
    this.xrDraft.patchValue({ targetEntryId: null, targetEntryLemma: null }, { emitEvent: false });
    this.targetQueries.next(target);
  }

  selectTarget(entry: EntrySummary): void {
    this.xrError.set('');
    this.xrDraft.patchValue({
      target: entry.lemma,
      targetEntryId: entry.id,
      targetEntryLemma: entry.lemma,
      targetSuffix: '',
      targetDisplayText: '',
    });
    this.xrSuggestions.set([]);
  }

  private targetSuffix(target: CrossReferenceTarget): string {
    const lemma = target.targetEntryLemma || target.target;
    return target.clarification ?? (target.displayText.startsWith(lemma + ' ') ? target.displayText.slice(lemma.length).trim() : '');
  }

  private targetLabel(target: CrossReferenceTarget): string {
    const suffix = this.targetSuffix(target);
    const label = suffix ? target.displayText.slice(0, -(suffix.length + 1)) : target.displayText;
    return label === (target.targetEntryLemma || target.target) ? '' : label;
  }

  addXrTarget(): boolean {
    if (this.xrDraft.invalid) {
      this.xrDraft.markAllAsTouched();
      return false;
    }
    const value = this.xrDraft.getRawValue();
    if (!value.targetEntryId || !value.target?.trim()) {
      this.xrError.set(validationText.SelectExistingTarget);
      return false;
    }
    const targets = [...this.xrTargets()];
    const originalTargets = this.xrEditingIndex() === null ? [] : this.crossReferences.at(this.xrEditingIndex()!).getRawValue().targets ?? [];
    const old = this.editingTarget === null ? originalTargets.find((t: CrossReferenceTarget) => t.id === this.singleTargetId) : targets[this.editingTarget];
    const target: CrossReferenceTarget = {
      ...(old ?? {}),
      targetSegmentId: old?.targetEntryId === value.targetEntryId ? old?.targetSegmentId : undefined,
      id: old?.id ?? this.singleTargetId,
      target: value.target.trim(),
      targetEntryId: value.targetEntryId,
      targetEntryLemma: value.targetEntryLemma,
      displayText: (value.targetDisplayText?.trim() || value.target.trim()) + (value.targetSuffix?.trim() ? ' ' + value.targetSuffix.trim() : ''),
      clarification: value.targetSuffix?.trim() || '',
      textOffset: 0,
    };
    if (this.editingTarget === null) targets.push(target);
    else targets[this.editingTarget] = target;
    this.xrTargets.set(targets);
    this.editingTarget = null;
    this.singleTargetId = null;
    this.xrDraft.patchValue({ target: '', targetEntryId: null, targetEntryLemma: null, targetSuffix: '', targetDisplayText: '' });
    this.xrError.set('');
    this.xrSuggestions.set([]);
    return true;
  }
  editXrTarget(index: number): void {
    const target = this.xrTargets()[index];
    this.editingTarget = index;
    this.xrDraft.patchValue({ ...target, targetSuffix: this.targetSuffix(target), targetDisplayText: this.targetLabel(target) });
  }
  removeXrTarget(index: number): void {
    this.xrTargets.update((targets) => targets.filter((_, i) => i !== index));
    this.editingTarget = null;
    this.xrDraft.patchValue({ target: '', targetEntryId: null, targetEntryLemma: null, targetSuffix: '', targetDisplayText: '' });
  }
  moveXrTarget(index: number, delta: number): void {
    const targets = [...this.xrTargets()],
      next = index + delta;
    if (next < 0 || next >= targets.length) return;
    [targets[index], targets[next]] = [targets[next], targets[index]];
    this.xrTargets.set(targets);
    this.editingTarget = null;
    this.xrDraft.patchValue({ target: '', targetEntryId: null, targetEntryLemma: null, targetSuffix: '', targetDisplayText: '' });
  }

  saveXr(): void {
    if (this.xrDraft.invalid) {
      this.xrDraft.markAllAsTouched();
      return;
    }
    if (this.xrDraft.controls.target.value || this.editingTarget !== null) {
      if (!this.addXrTarget()) return;
    }
    if (!this.xrTargets().length || this.xrTargets().some(target => !target.targetEntryId)) {
      this.xrError.set(validationText.SelectExistingTarget);
      return;
    }
    const value = this.xrDraft.getRawValue();
    const editing = this.xrEditingIndex();
    const original = editing === null ? null : this.crossReferences.at(editing).getRawValue();
    const oldTargets = (original?.targets ?? []) as CrossReferenceTarget[];
    const oldText = String(original?.displayText ?? '');
    const label =
      original?.type === value.type
        ? original.label
        : (this.xrTypes.find((item) => item.value === value.type)?.label ?? uiText('text_2822b8ca3a75'));
    const opening = original ? /^\s*([（(])/.exec(oldText)?.[1] ?? '' : '(';
    const closing = opening === '（' ? '）' : opening ? ')' : '';
    let inlineText =
      oldTargets.length && original?.type === value.type
        ? oldText.slice(0, oldTargets[0].textOffset).replace(/^\s*[（(]+\s*/, opening)
        : label
          ? opening + label + ' '
          : opening;
    const defaultSeparator =
      oldTargets.length > 1
        ? oldText.slice(
            oldTargets[0].textOffset + oldTargets[0].displayText.length,
            oldTargets[1].textOffset,
          )
        : ', ';
    const targets = this.xrTargets().map((target, index) => {
      if (index) {
        const oldIndex = oldTargets.findIndex((t) => t.id && t.id === target.id);
        const previous = this.xrTargets()[index - 1];
        inlineText +=
          oldIndex > 0 && previous.id && oldTargets[oldIndex - 1].id === previous.id
            ? oldText.slice(
                oldTargets[oldIndex - 1].textOffset + oldTargets[oldIndex - 1].displayText.length,
                oldTargets[oldIndex].textOffset,
              )
            : defaultSeparator;
      }
      const textOffset = inlineText.length;
      inlineText += target.displayText;
      return { ...target, textOffset };
    });
    if (oldTargets.length) {
      const last = oldTargets[oldTargets.length - 1];
      inlineText += oldText.slice(last.textOffset + last.displayText.length).replace(/[）)]+\s*$/, '') + closing;
    } else { inlineText += closing; }
    let offset = editing === null ? this.insertText(inlineText) : null;
    let editedGroup: FormGroup | null = null;
    if (editing !== null) {
      editedGroup = this.crossReferences.at(editing);
      const old = editedGroup.getRawValue();
      if (this.textControl && old.textField === this.fieldName && old.displayText) {
        const body = String(this.textControl.value ?? '');
        let start = old.textOffset;
        if (
          typeof start !== 'number' ||
          body.slice(start, start + old.displayText.length) !== old.displayText
        ) {
          start = body.indexOf(old.displayText);
          if (start < 0 || body.indexOf(old.displayText, start + 1) >= 0) {
            this.xrError.set(
              uiText('text_9f8334696530'),
            );
            return;
          }
        }
        this.crossReferences.removeAt(editing);
        this.insertionRange = { start, end: start + old.displayText.length };
        offset = this.insertText(inlineText);
      }
    }
    // targetSuffix is editor state; the API accepts only the reference contract.
    const { targetSuffix: _targetSuffix, targetDisplayText: _targetDisplayText, ...reference } = value;
    const payload = {
      ...reference,
      label,
      target: targets[0].target,
      targetEntryId: targets[0].targetEntryId,
      targetEntryLemma: targets[0].targetEntryLemma,
      targets,
      displayText: inlineText,
      ...(offset !== null
        ? { textOffset: offset, textField: this.fieldName, displayText: inlineText }
        : {}),
    };
    if (editing === null) {
      this.crossReferences.push(
        this.fb.group({
          id: [null as number | null],
          ...Object.fromEntries(Object.entries(payload).map(([key, item]) => [key, [item]])),
        }),
      );
    } else {
      if (!editedGroup!.get('targets'))
        editedGroup!.addControl('targets', this.fb.control(targets));
      editedGroup!.patchValue(payload);
      if (this.crossReferences.controls.indexOf(editedGroup!) < 0)
        this.crossReferences.insert(Math.min(editing, this.crossReferences.length), editedGroup!);
    }
    this.xrEditorOpen.set(false);
    this.contentChanged.emit();
  }

  removeXr(index: number): void {
    const item = this.crossReferences.at(index).getRawValue();
    this.crossReferences.removeAt(index);
    if (this.textControl && item.textField === this.fieldName && item.displayText) {
      const value = String(this.textControl.value ?? '');
      const offset = item.textOffset;
      if (
        typeof offset === 'number' &&
        value.slice(offset, offset + item.displayText.length) === item.displayText
      )
        this.textControl.setValue(
          value.slice(0, offset) + value.slice(offset + item.displayText.length),
        );
    }
    this.contentChanged.emit();
  }

  orderedMarkerIndices(): number[] {
    const rank: Record<string, number> = { Style: 0, Domain: 1, Lang: 2 };
    return this.markers.controls
      .map((_, i) => i)
      .sort(
        (a, b) =>
          (rank[this.markers.at(a).get('category')?.value] ?? 3) -
          (rank[this.markers.at(b).get('category')?.value] ?? 3),
      );
  }
  visibleInheritedMarkers(): EditorialMarker[] {
    const own = new Set(
      (this.markers.getRawValue() as EditorialMarker[]).map((m) => `${m.category}:${m.value}`),
    );
    return this.inheritedMarkers.filter((marker) => !own.has(`${marker.category}:${marker.value}`));
  }
  inheritedMarkerText(marker: EditorialMarker): string {
    return marker.category === 'Style'
      ? `〈${marker.value.replace(/[〈〉<>]/g, '')}〉`
      : `【${marker.value.replace(/[【】\[\]]/g, '')}】`;
  }
  markerText(index: number): string {
    const item = this.markers.at(index).getRawValue();
    const label = this.markerValueLabel(item.category, item.value);
    const symbol = /[\u3400-\u9fff]/u.test(item.value) ? item.value : label.split(' · ')[0].trim();
    return item.category === 'Style'
      ? `〈${symbol.replace(/[〈〉<>]/g, '')}〉`
      : item.category === 'Domain'
        ? `【${symbol.replace(/[【】\[\]]/g, '')}】`
        : label;
  }

  private markerValueLabel(category: MarkerCategory, value: string): string {
    if (category === 'Abbr' || category === 'Lang') return value;
    return (
      this.vocabularies.find(
        (item) => item.category === category.toLowerCase() && item.code === value,
      )?.label ?? value
    );
  }

  xrText(index: number): string {
    const item = this.crossReferences.at(index).getRawValue();
    return item.textField ? item.displayText : `${item.label} ${item.displayText || item.target}`;
  }

  xrLinkState(index: number): 'linked' | 'unresolved' | 'pending' {
    const item = this.crossReferences.at(index);
    if (item.get('targetEntryId')?.value) return 'linked';
    return item.get('id')?.value ? 'unresolved' : 'pending';
  }

  xrLinkText(index: number): string {
    const item = this.crossReferences.at(index).getRawValue();
    if (item.targetEntryId) return uiText('text_af89d69817ae', { p0: item.targetEntryLemma || item.target });
    return item.id ? uiText('text_1dc44c65e24d') : uiText('text_e89c3841c7b1');
  }

  private normalizeTarget(value: string): string {
    return value.trim().replace(/，/g, ',');
  }
}
