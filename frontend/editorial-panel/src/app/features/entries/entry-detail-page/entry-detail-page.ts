import { EditorialValidationBanner } from '../../../shared/editorial-validation-banner';
import { validationText } from '../../../core/i18n/entry-validation-messages';
import { EntryValidationIssue, entrySaveIssues, entryStructureIssues } from '../../../core/models/entry-validation';
import { uiText, serverUiText } from '../../../core/i18n/ui-text';
import { EntrySearchHighlight } from '../../../shared/entry-search-highlight';
import { DatePipe, DecimalPipe, NgTemplateOutlet } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  DestroyRef,
  Component,
  computed,
  ElementRef,
  Injector,
  afterNextRender,
  inject,
  OnDestroy,
  OnInit,
  signal,
  ViewChild,
  ViewChildren,
  QueryList,
} from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  catchError,
  distinctUntilChanged,
  finalize,
  map,
  of,
  Subject,
  switchMap,
  takeUntil,
  tap,
} from 'rxjs';
import {
  CommentSummary,
  ReferenceMaterialDetail,
  SupportMaterialLanguage,
  SupportMaterialSummary,
} from '../../../core/models/collaboration.models';
import {
  ApiProblem,
  ComplexFormItem,
  CrossReference,
  DirectPos,
  EditorialMarker,
  EntryDetail,
  EntryHistoryItem,
  Example,
  GramGroup,
  Homonym,
  MediaAssetItem,
  PinyinItem,
  SaveEntryContentRequest,
  Sense,
  VocabularyItem,
} from '../../../core/models/entry.models';
import { AuthService } from '../../../core/services/auth.service';
import { CollaborationService } from '../../../core/services/collaboration.service';
import { EntriesService } from '../../../core/services/entries.service';
import { MediaService } from '../../../core/services/media.service';
import {
  captureMediaPlacement,
  readMediaPlacement,
  resolveMediaOffset,
} from '../../../shared/inline-media';
import { getStatusMeta } from '../../../shared/status-badge/status-badge';
import { EditorialDecorations } from '../../../shared/editorial-decorations/editorial-decorations';
import { RepeatableTextList } from '../../../shared/repeatable-text-list/repeatable-text-list';
import { InlineEntryImage, InlineEntryText } from '../../../shared/inline-entry-text';
import { LinkedMessageBody } from '../../../shared/linked-message-body/linked-message-body';
import { ReferenceText } from '../../../shared/reference-text';
import { InlineRichField } from '../../../shared/inline-rich-field';

type EntryTab = 'content' | 'reference' | 'media' | 'history';
type EntryNotesTab = 'reference' | 'comments' | 'support';

@Component({
  selector: 'app-entry-detail-page',
  imports: [
    RouterLink,
    EditorialValidationBanner,
    DatePipe,
    DecimalPipe,
    NgTemplateOutlet,
    ReactiveFormsModule,
    EditorialDecorations,
    RepeatableTextList,
    InlineEntryText,
    LinkedMessageBody,
    ReferenceText,
    InlineRichField,
  ],
  templateUrl: './entry-detail-page.html',
  styleUrl: './entry-detail-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class EntryDetailPage implements OnInit, OnDestroy {
  readonly uiText = uiText;
  readonly validationText = validationText;
  readonly validationIssues = signal<EntryValidationIssue[]>([]);
  readonly blockedStage = signal<string | null>(null);
  readonly validationBannerTitle = computed(() => {
    if (this.statusError()) return this.blockedStage()
      ? uiText('validation_cannot_move', { stageEn: this.statusLabel(this.blockedStage()!).split(' · ')[0], stageZh: this.statusLabel(this.blockedStage()!).split(' · ')[1] ?? this.statusLabel(this.blockedStage()!) })
      : validationText.StageBlocked;
    if (this.saveError()) return uiText('validation_save_blocked');
    return this.draftWarning();
  });
  readonly validationBannerMessage = computed(() => {
    const message = this.statusError() || this.saveError();
    if (!message || message === validationText.StageBlocked ||
        this.validationIssues().some(issue => issue.message === message)) return null;
    return message;
  });
  readonly returnToNewEntry = signal(false);
  readonly posError = signal<string | null>(null);

  private readonly searchHighlight = inject(EntrySearchHighlight);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly entriesService = inject(EntriesService);
  private readonly collaboration = inject(CollaborationService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly mediaService = inject(MediaService);
  private readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);

  @ViewChild('mediaInput') private mediaInput?: ElementRef<HTMLInputElement>;
  @ViewChildren(InlineRichField) private richFields?: QueryList<InlineRichField>;
  @ViewChildren(RepeatableTextList) private writtenForms?: QueryList<RepeatableTextList>;

  private entryId = 0;
  private readonly entryChanges = new Subject<void>();
  readonly isNew = signal(false);
  readonly framesVisible = signal(
    localStorage.getItem('cx-entry-editor-hierarchy-frames') !== 'off',
  );
  readonly editing = signal(false);
  readonly readerPreview = signal(false);
  readonly canEditFields = computed(() => this.canEdit() && this.editing() && !this.readerPreview());
  toggleReaderPreview(): void {
    if (this.writtenForms?.some(list => !list.flushInline())) {
      this.saveError.set(uiText('text_2e3d984c4f59'));
      return;
    }
    this.activeEditorNode.set(null);
    this.readerPreview.update(value => !value);
  }
  startEditing(): void {
    if (!this.canEdit() || this.saving()) return;
    this.saveSuccess.set(false);
    this.readerPreview.set(false);
    this.editing.set(true);
  }
  cancelEditing(): void {
    if (this.saving() || !window.confirm(uiText('text_1ccc59bada2e'))) return;
    const item = this.entry();
    if (item) this.populateEntryForm(item);
    this.referenceForm.reset(this.referenceBaseline);
    this.saveError.set(null);
    this.statusError.set(null);
    this.blockedStage.set(null);
    if (item) this.updateSavedValidation(item);
    this.statusConfirmation.set(null);
    this.editing.set(false);
    this.reattachingMedia.set(null);
  }
  toggleFrames(): void {
    this.framesVisible.update((value) => !value);
    localStorage.setItem('cx-entry-editor-hierarchy-frames', this.framesVisible() ? 'on' : 'off');
  }
  readonly structureVisible = signal(this.readStructurePreference());
  private readStructurePreference(): boolean {
    try { return localStorage.getItem('cx-entry-editor-show-structure') === 'on'; }
    catch { return false; }
  }
  toggleStructure(): void {
    this.structureVisible.update(value => !value);
    try { localStorage.setItem('cx-entry-editor-show-structure', this.structureVisible() ? 'on' : 'off'); }
    catch { /* Storage may be unavailable; keep the preference for this page. */ }
  }
  readonly editingHomograph = signal<number | null>(null);
  readonly activeEditorNode = signal<FormGroup | null>(null);
  readonly activeReadingNode = signal<FormGroup | null>(null);
  @ViewChildren('homographName') private homographNames?: QueryList<ElementRef<HTMLInputElement>>;
  homographNameControl(node: FormGroup) {
    if (node.get('labelMode')?.value !== 'labelWithPinyin') {
      const index = this.homographPronunciationIndex(node);
      if (index !== '') return this.pinyins.at(Number(index)).get('value')!;
    }
    return node.get('text')!;
  }
  editHomographName(index: number, node: FormGroup): void {
    this.activateEditorNode(node);
    if (!this.canEditFields()) return;
    afterNextRender(() => { const input = this.homographNames?.get(index)?.nativeElement; input?.focus(); input?.select(); }, {injector: this.injector});
  }
  activateEditorFromFocus(node: FormGroup, event: Event): void {
    event.stopPropagation();
    if (!this.canEditFields()) return;
    if (event.target instanceof Element && event.target.closest('.row-menu-trigger')) return;
    this.activateEditorNode(node);
  }
  toggleEditorTools(node: FormGroup, event: Event): void {
    event.stopPropagation();
    if (this.readerPreview()) return;
    if (this.activeEditorNode() === node) this.activeEditorNode.set(null);
    else this.activateEditorNode(node);
  }
  activateEditorNode(node: FormGroup, target?: HTMLElement): void {
    if (!this.canEditFields()) {
      if (!target) this.activeReadingNode.update(current => current === node ? null : node);
      return;
    }
    const changed = this.activeEditorNode() !== node;
    this.activeEditorNode.set(node);
    if (changed && target) afterNextRender(() => {
      if (target instanceof HTMLTextAreaElement) this.richFields?.find(field => field.bridge() === target)?.focusEditor();
      else if (target) target.focus();
      else this.richFields?.find(field => field.control() === (node.get('definition') ?? node.get('ka')))?.focusEditor();
    }, { injector: this.injector });
  }
  closeEditorOnBackground(event: Event): void {
    const target = event.target;
    if (target instanceof Element && target.closest('.definition-line, .sense-head, .example, .scope-head, .grammar-row, .add-row, .mode, .row-menu-trigger, .pronunciation-settings')) return;
    this.activeEditorNode.set(null);
    this.activeReadingNode.set(null);
  }
  homographLabel(index: number): string {
    const label = this.homographParts(index);
    return label.number ? `${label.text} ${label.number}` : label.text;
  }
  normalizeHomographName(value: unknown): string {
    return String(value ?? '')
      .normalize('NFC')
      .trim()
      .replace(/(?:\s+\d+)+$/u, '')
      .trim();
  }
  normalizeHomograph(node: FormGroup): void {
    if (node.get('labelMode')?.value !== 'pinyin') {
      node.get('text')?.setValue(this.normalizeHomographName(node.get('text')?.value));
      this.markContentChanged();
    }
  }
  homographParts(index: number): { text: string; number: number | null } {
    const values = this.homonyms.controls.map((node) => {
      const linked =
        node.get('pinyinId')?.value != null
          ? this.pinyins.controls.find((p) => p.get('id')?.value === node.get('pinyinId')?.value)
          : node.get('pinyinOrder')?.value != null
            ? this.pinyins.at(node.get('pinyinOrder')?.value)
            : null;
      return this.normalizeHomographName(
        this.homographPronunciation(node) || (node.get('labelMode')?.value === 'labelWithPinyin'
          ? node.get('text')?.value
          : (linked?.get('value')?.value ?? node.get('text')?.value)),
      );
    });
    const value = values[index];
    if (!value) return { text: `H${index + 1}`, number: null };
    const matching = values.filter(
      (item) => item.toLocaleLowerCase() === value.toLocaleLowerCase(),
    ).length;
    return {
      text: value,
      number:
        matching > 1
          ? values
              .slice(0, index + 1)
              .filter((item) => item.toLocaleLowerCase() === value.toLocaleLowerCase()).length
          : null,
    };
  }
  homographPronunciationIndex(node: FormGroup): string {
    const id = node.get('pinyinId')?.value ?? node.get('pinyinIds')?.value?.[0];
    const index =
      id != null
        ? this.pinyins.controls.findIndex((p) => p.get('id')?.value === id)
        : node.get('pinyinOrder')?.value;
    return index != null && index >= 0 ? String(index) : '';
  }
  homographPronunciation(node: FormGroup): string {
    const linkedIds = node.get('pinyinIds')?.value as number[] | undefined;
    if (linkedIds?.length)
      return this.pinyins.controls.filter(p => linkedIds.includes(p.get('id')?.value))
        .map(p => String(p.get('value')?.value ?? '')).join('; ');
    const index = this.homographPronunciationIndex(node);
    return index === '' ? '' : String(this.pinyins.at(Number(index))?.get('value')?.value ?? '');
  }
  linkHomographPronunciation(node: FormGroup, value: string): void {
    const pinyin = value === '' ? null : this.pinyins.at(Number(value));
    node.patchValue({
      pinyinIds: [],
      pinyinId: pinyin?.get('id')?.value ?? null,
      pinyinOrder: pinyin && pinyin.get('id')?.value == null ? Number(value) : null,
      labelMode: pinyin
        ? node.get('labelMode')?.value === 'labelWithPinyin'
          ? 'labelWithPinyin'
          : 'pinyin'
        : 'independent',
      text:
        node.get('labelMode')?.value === 'labelWithPinyin'
          ? node.get('text')?.value
          : (pinyin?.get('value')?.value ?? node.get('text')?.value ?? ''),
    });
    this.markContentChanged();
    this.editingHomograph.set(null);
  }
  setHomographLabelMode(node: FormGroup, mode: string): void {
    node.get('labelMode')?.setValue(mode);
    if (mode === 'independent') node.patchValue({ pinyinId: null, pinyinOrder: null, pinyinIds: [] });
    if (mode === 'pinyin')
      this.linkHomographPronunciation(node, this.homographPronunciationIndex(node));
    this.markContentChanged();
  }
  readonly entry = signal<EntryDetail | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly activeTab = signal<EntryTab>('content');
  readonly notesTab = signal<EntryNotesTab>('reference');
  readonly referenceGroups = [
    { key: 'g1', get title() { return uiText('text_41e96ca6b829'); }, get source() { return uiText('text_e6bbdf8c73b5'); } },
    { key: 'g2', get title() { return uiText('text_288ed8d88089'); }, get source() { return uiText('text_22effe388775'); } },
    { key: 'g3', get title() { return uiText('text_d77c8262b12f'); }, get source() { return uiText('text_9325ca134149'); } },
    { key: 'g4', get title() { return uiText('text_a7dfe0118637'); }, source: '' },
    { key: 'g5', get title() { return uiText('text_53b8dd260361'); }, source: '' },
  ];
  readonly collapsedReferenceGroups = signal<string[]>([]);
  toggleReferenceGroup(group: string): void {
    this.collapsedReferenceGroups.update((groups) =>
      groups.includes(group) ? groups.filter((item) => item !== group) : [...groups, group],
    );
  }
  readonly privateMessageRecipient = signal<{ id: number; name: string } | null>(null);
  readonly privateMessageText = signal('');
  readonly privateMessageSaving = signal(false);
  readonly privateMessageError = signal<string | null>(null);
  openPrivateMessage(comment: CommentSummary): void {
    this.privateMessageRecipient.set({
      id: comment.authorEditorId,
      name: comment.authorDisplayName,
    });
    this.privateMessageText.set('');
    this.privateMessageError.set(null);
  }
  replyParent(id: number): CommentSummary | undefined {
    return this.comments().find((comment) => comment.id === id);
  }
  sendPrivateMessage(): void {
    const recipient = this.privateMessageRecipient();
    if (!recipient || !this.privateMessageText().trim() || this.privateMessageSaving()) return;
    this.privateMessageSaving.set(true);
    this.collaboration
      .sendMessage(recipient.id, this.privateMessageText().trim())
      .pipe(finalize(() => this.privateMessageSaving.set(false)))
      .subscribe({
        next: () => this.privateMessageRecipient.set(null),
        error: (error) =>
          this.privateMessageError.set(
            this.problemMessage(error, uiText('text_73fdbccdb31d')),
          ),
      });
  }
  commentRole(role?: string | null): string {
    return (
      (
        {
          get SuperAdmin() { return uiText('text_0b829efb4864'); },
          get ChiefEditor() { return uiText('text_0d538ec6462b'); },
          get DeputyChiefEditor() { return uiText('text_f0bea07bdfdb'); },
          get Editor() { return uiText('text_d8381051e29b'); },
          get KaEditor() { return uiText('text_596cfc024d2d'); },
        } as Record<string, string>
      )[role || ''] ||
      role ||
      ''
    );
  }
  readonly notesExpanded = signal(false);
  /** The article note field: open when the article has a note, until the editor toggles it. */
  private readonly noteFieldToggled = signal<boolean | null>(null);
  readonly noteFieldOpen = computed(() => this.noteFieldToggled() ?? !!this.entry()?.note);
  toggleNoteField(): void {
    this.noteFieldToggled.set(!this.noteFieldOpen());
  }
  readonly saving = signal(false);
  readonly saveSuccess = signal(false);
  readonly saveError = signal<string | null>(null);
  readonly saveNotice = signal<string | null>(null);
  private contentBaseline: { entryId: number; request: string } | null = null;
  private readonly injector = inject(Injector);
  readonly draftWarning = signal<string | null>(null);
  readonly concurrencyConflict = signal(false);
  readonly changingStatus = signal<string | null>(null);
  readonly statusError = signal<string | null>(null);
  readonly statusConfirmation = signal<string | null>(null);

  readonly comments = signal<CommentSummary[]>([]);
  readonly commentThreads = computed(() => {
    const comments = this.comments();
    const byId = new Map(comments.map((comment) => [comment.id, comment]));
    const threads = new Map<number, { id: number; comments: CommentSummary[] }>();
    for (const comment of [...comments].sort(
      (a, b) => Date.parse(a.createdAtUtc) - Date.parse(b.createdAtUtc) || a.id - b.id,
    )) {
      let root = comment;
      const visited = new Set<number>([root.id]);
      while (
        root.replyToCommentId &&
        byId.has(root.replyToCommentId) &&
        !visited.has(root.replyToCommentId)
      ) {
        root = byId.get(root.replyToCommentId)!;
        visited.add(root.id);
      }
      let thread = threads.get(root.id);
      if (!thread) {
        thread = { id: root.id, comments: [] };
        threads.set(root.id, thread);
      }
      thread.comments.push(comment);
    }
    return [...threads.values()].sort(
      (a, b) =>
        this.threadActivity(a.comments) - this.threadActivity(b.comments) || a.id - b.id,
    );
  });
  private threadActivity(comments: CommentSummary[]): number {
    return Math.max(...comments.map(c => Date.parse(c.updatedAtUtc || c.createdAtUtc)));
  }
  readonly stageClass = (status: string) => getStatusMeta(status).cssClass;
  readonly commentsLoading = signal(false);
  inheritedNodeMarkers(node: FormGroup): EditorialMarker[] {
    const ancestors: EditorialMarker[][] = [];
    for (let parent = node.parent; parent; parent = parent.parent) {
      if (parent instanceof FormGroup && parent.get('markers') instanceof FormArray)
        ancestors.unshift((parent.get('markers') as FormArray).getRawValue());
    }
    const seen = new Set<string>();
    return ancestors
      .flat()
      .filter((marker) => {
        const key = `${marker.category}:${marker.value}`;
        if (!['Style', 'Domain'].includes(marker.category) || seen.has(key)) return false;
        seen.add(key);
        return true;
      })
      .sort((a, b) => (a.category === 'Style' ? 0 : 1) - (b.category === 'Style' ? 0 : 1));
  }
  readonly commentText = signal('');
  readonly commentTarget = signal<number | null>(null);
  readonly replyingTo = signal<CommentSummary | null>(null);
  readonly commentsPinned = signal(false);
  readonly commentFontSize = signal(16);
  readonly referenceQuery = signal('');
  readonly referencePinned = signal(false);
  readonly referenceRaw = signal(false);
  readonly referenceFontSize = signal(16);
  commentOn(node: FormGroup): void {
    const id = node.get('id')?.value;
    if (!id) return;
    this.commentTarget.set(id);
    this.replyingTo.set(null);
    this.notesExpanded.set(true);
    this.setNotesTab('comments');
  }
  replyTo(comment: CommentSummary): void {
    this.replyingTo.set(comment);
    this.commentTarget.set(comment.targetSegmentId ?? null);
  }
  replyAuthor(id: number): string {
    return this.comments().find((comment) => comment.id === id)?.authorDisplayName ?? '';
  }
  commentTargetLabel(id: number): string {
    const visit = (node: FormGroup | FormArray): string | null => {
      if (node instanceof FormGroup && node.get('id')?.value === id) {
        return (
          node.get('definition')?.value ||
          [node.get('zh')?.value, node.get('ka')?.value].filter(Boolean).join(' — ') ||
          null
        );
      }
      for (const child of Object.values(node.controls)) {
        if (child instanceof FormGroup || child instanceof FormArray) {
          const result = visit(child);
          if (result) return result;
        }
      }
      return null;
    };
    return visit(this.entryForm) ?? uiText('text_3660db45f50e');
  }
  resizeNotes(kind: 'comments' | 'reference', delta: number): void {
    const size = kind === 'comments' ? this.commentFontSize : this.referenceFontSize;
    size.update((value) => Math.min(40, Math.max(12, value + delta)));
  }
  selectReferenceGroup(group: string): void {
    if (group === 'all') {
      this.collapsedReferenceGroups.update((items) =>
        items.length ? [] : this.referenceGroups.map(({ key }) => key),
      );
    } else {
      this.toggleReferenceGroup(group);
    }
  }
  referenceVisible(group: string): boolean {
    const query = this.referenceQuery().trim().toLocaleLowerCase();
    return (
      !query ||
      String(this.referenceForm.get(group)?.value ?? '')
        .toLocaleLowerCase()
        .includes(query)
    );
  }
  readonly commentSaving = signal(false);
  rawReferenceText(): string {
    return this.referenceGroups.map(({ key }, index) => {
      const body = String(this.referenceForm.get(key)?.value ?? '')
        .replace(/(^|\n)([●•]{1,2})(?=\s)/g, (_, line, bullets) => line + '/'.repeat(bullets.length + 1))
        .replace(/[ \t]*(\/{2,3})(?=\s|$)/g, (_, slashes, offset, text) =>
          (offset === 0 || text[offset - 1] === '\n' ? '' : '\n') + slashes);
      return index === 0 ? body : '*'.repeat(index + 1) + '\n' + body;
    }).join('\n');
  }
  readonly editingCommentId = signal<number | null>(null);
  readonly editingCommentText = signal('');
  readonly commentError = signal<string | null>(null);
  readonly pendingCommentDeleteId = signal<number | null>(null);
  readonly deletingCommentId = signal<number | null>(null);

  readonly supportMaterials = signal<SupportMaterialSummary[]>([]);
  readonly sortedSupportMaterials = computed(() => {
    const languageOrder: Record<SupportMaterialLanguage, number> = {
      Chinese: 0,
      English: 1,
      Russian: 2,
      Other: 3,
    };

    return [...this.supportMaterials()].sort(
      (left, right) => languageOrder[left.language] - languageOrder[right.language],
    );
  });
  readonly supportMaterialsLoading = signal(false);
  readonly supportMaterialSaving = signal(false);
  readonly supportMaterialError = signal<string | null>(null);
  readonly pendingSupportMaterialDeleteId = signal<number | null>(null);
  readonly deletingSupportMaterialId = signal<number | null>(null);

  readonly referenceLoading = signal(false);
  readonly referenceSaving = signal(false);
  readonly referenceError = signal<string | null>(null);

  readonly history = signal<EntryHistoryItem[]>([]);
  readonly historyLoading = signal(false);
  readonly historyError = signal<string | null>(null);

  readonly media = signal<MediaAssetItem[]>([]);
  readonly mediaUrls = signal<Record<number, string>>({});
  readonly mediaLoading = signal(false);
  readonly mediaSaving = signal(false);
  readonly mediaError = signal<string | null>(null);
  readonly selectedMedia = signal<File | null>(null);
  readonly mediaDisplayName = signal('');
  readonly selectedMediaPreview = signal<string | null>(null);
  readonly mediaTarget = signal<{ kind: 'sense' | 'example'; node: FormGroup } | null>(null);
  readonly useExistingMedia = signal(false);
  readonly mediaLibraryItems = signal<MediaAssetItem[]>([]);
  readonly mediaLibraryLoading = signal(false);
  readonly mediaLibraryPage = signal(1);
  readonly mediaLibraryTotal = signal(0);
  private mediaLibraryQuery = '';
  private mediaLibraryRequest = 0;
  browseMedia(query = this.mediaLibraryQuery, page = 1): void {
    this.useExistingMedia.set(true);
    this.mediaLibraryQuery = query;
    this.mediaLibraryLoading.set(true);
    this.mediaError.set(null);
    const request = ++this.mediaLibraryRequest;
    this.mediaService
      .library(page, query)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (result) => {
          if (request !== this.mediaLibraryRequest) return;
          this.mediaLibraryItems.set(result.items);
          this.mediaLibraryPage.set(result.page);
          this.mediaLibraryTotal.set(result.total);
          this.mediaLibraryLoading.set(false);
          result.items.forEach((item) => this.loadMediaUrl(item));
        },
        error: () => {
          if (request === this.mediaLibraryRequest) {
            this.mediaLibraryLoading.set(false);
            this.mediaError.set(uiText('text_740c7a592185'));
          }
        },
      });
  }
  insertExistingMedia(asset: MediaAssetItem): void {
    if (
      !this.entryId ||
      !this.canEditFields() ||
      this.mediaSaving() ||
      !this.mediaTarget()?.node.get('id')?.value
    )
      return;
    this.mediaSaving.set(true);
    this.mediaError.set(null);
    this.mediaService
      .reuse(this.entryId, asset.id, this.mediaPlacement())
      .pipe(
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.mediaSaving.set(false)),
      )
      .subscribe({
        next: (item) => {
          this.media.update((items) => [item, ...items]);
          this.loadMediaUrl(item);
          this.mediaTarget.set(null);
        },
        error: (error: HttpErrorResponse) =>
          this.mediaError.set(this.problemMessage(error, uiText('text_6fcdfe03092b'))),
      });
  }
  readonly exampleMediaFields = signal(new Map<FormGroup, 'zh' | 'ka'>());
  readonly reattachingMedia = signal<MediaAssetItem | null>(null);
  readonly pendingStaleMediaId = signal<number | null>(null);
  detachStaleMedia(asset: MediaAssetItem): void {
    if (!this.canEdit() || !asset.hasMissingTarget || this.mediaSaving()) return;
    this.mediaSaving.set(true);
    this.mediaService
      .detachStaleLink(asset.id)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.mediaSaving.set(false)),
      )
      .subscribe({
        next: () => {
          this.media.update((items) => items.filter((item) => item.id !== asset.id));
          this.pendingStaleMediaId.set(null);
        },
        error: (error) =>
          this.mediaError.set(
            this.problemMessage(
              error,
              uiText('text_7aeff633a731'),
            ),
          ),
      });
  }
  startMediaReattachment(asset: MediaAssetItem): void {
    if (!this.canEdit() || this.entryForm.dirty || this.referenceForm.dirty || this.saving()) {
      this.mediaError.set(uiText('text_66352e40d882'));
      return;
    }
    this.startEditing();
    this.reattachingMedia.set(asset);
    this.activeTab.set('content');
  }
  confirmMediaReattachment(): void {
    const asset = this.reattachingMedia();
    if (!asset || !this.mediaTarget() || this.mediaSaving()) return;
    if (this.entryForm.dirty || this.referenceForm.dirty) {
      this.mediaError.set(
        uiText('text_84f858b2c8b4'),
      );
      return;
    }
    this.mediaSaving.set(true);
    this.mediaService
      .reattach(asset.id, this.mediaPlacement())
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.mediaSaving.set(false)),
      )
      .subscribe({
        next: (updated) => {
          this.media.update((items) =>
            items.map((item) => (item.id === updated.id ? updated : item)),
          );
          this.reattachingMedia.set(null);
          this.mediaTarget.set(null);
        },
        error: (error) =>
          this.mediaError.set(
            this.problemMessage(error, uiText('text_524186078640')),
          ),
      });
  }
  rememberExampleMediaField(node: FormGroup, field: 'zh' | 'ka'): void {
    this.exampleMediaFields.update((fields) => new Map(fields).set(node, field));
  }
  openExampleMedia(
    node: FormGroup,
    chinese: HTMLTextAreaElement,
    georgian: HTMLTextAreaElement,
  ): void {
    const field = this.exampleMediaFields().get(node);
    if (field) this.openNodeMedia('example', node, field === 'zh' ? chinese : georgian, field);
  }
  openNodeMedia(
    kind: 'sense' | 'example',
    node: FormGroup,
    field: HTMLTextAreaElement,
    fieldName: 'definition' | 'zh' | 'ka',
  ): void {
    if (!this.canEditFields()) return;
    this.clearSelectedMedia();
    this.mediaError.set(null);
    this.useExistingMedia.set(false);
    this.mediaDisplayName.set('');
    this.mediaTarget.set({ kind, node });
    this.mediaPlacement.set(
      captureMediaPlacement(
        kind,
        node.get('id')?.value,
        fieldName,
        field.value,
        field.selectionStart ?? field.value.length,
      ),
    );
  }
  closeNodeMedia(): void {
    if (this.mediaSaving()) return;
    this.clearSelectedMedia();
    this.mediaTarget.set(null);
  }
  nodeMedia(kind: 'sense' | 'example', node: FormGroup): MediaAssetItem[] {
    const id = node.get('id')?.value;
    return id ? this.media().filter((item) =>
      item.placement === kind + ':' + id &&
      !this.legacyImageLink(item, node.get(kind === 'sense' ? 'definition' : 'ka')?.value || ''),
    ) : [];
  }
  private legacyImageLink(asset: MediaAssetItem, body: string) {
    const name = asset.displayName || asset.originalFilename?.replace(/\.[^.]+$/, '');
    if (!name) return null;
    const prefix = uiText('text_ea43aee6a1c7');
    const phrase = prefix + name;
    const offset = body.indexOf(phrase);
    if (offset < 0 || body.indexOf(phrase, offset + 1) >= 0) return null;
    return { offset: offset + prefix.length, text: name };
  }
  inlineNodeMedia(kind: 'sense' | 'example', node: FormGroup, field: 'definition' | 'zh' | 'ka') {
    const id = node.get('id')?.value;
    const body = node.get(field)?.value || '';
    return this.media().flatMap<InlineEntryImage>((asset) => {
      const placement = readMediaPlacement(asset.placement);
      const url = this.mediaUrl(asset.id);
      if (id && url && asset.placement === kind + ':' + id &&
          field === (kind === 'sense' ? 'definition' : 'ka')) {
        const link = this.legacyImageLink(asset, body);
        return link ? [{ ...link, id: asset.id, url, alt: link.text, label: link.text }] : [];
      }
      return placement &&
        url &&
        placement.kind === kind &&
        placement.nodeId === id &&
        placement.field === field
        ? [
            {
              id: asset.id,
              offset: resolveMediaOffset(placement, body),
              url,
              alt: asset.displayName || asset.originalFilename,
              label: asset.displayName || asset.originalFilename.replace(/\.[^.]+$/, ''),
            },
          ]
        : [];
    });
  }
  hasInlineFormatting(node: FormGroup, field: string): boolean {
    return ['markers', 'crossReferences'].some((key) =>
      this.formArrayAt(node, key).controls.some((item) => item.get('textField')?.value === field),
    );
  }
  resizeEditorText(fields: HTMLTextAreaElement[], delta: number): void {
    for (const field of fields) {
      const size = parseFloat(getComputedStyle(field).fontSize) || 16;
      field.style.fontSize = Math.min(40, Math.max(12, size + delta)) + 'px';
      const formatted = field.parentElement?.querySelector<HTMLElement>('.formatted-editor-text');
      if (formatted) formatted.style.fontSize = field.style.fontSize;
      field.style.height = 'auto';
      field.style.height = field.scrollHeight + 'px';
    }
  }
  addDefinitionPoint(field: HTMLTextAreaElement, sense: FormGroup, fieldName = 'definition'): void {
    const value = field.value;
    const count = (value.match(/[①②③④⑤⑥⑦⑧⑨⑩⑪⑫⑬⑭⑮⑯⑰⑱⑲⑳]/g) ?? []).length;
    if (count >= 20) return;
    const position = field.selectionStart ?? value.length;
    const token =
      (position && value[position - 1] !== '\n' ? '\n' : '') +
      String.fromCodePoint(0x2460 + count) +
      ' ';
    sense
      .get(fieldName)
      ?.setValue(value.slice(0, position) + token + value.slice(field.selectionEnd ?? position));
    this.markContentChanged();
    field.focus();
    field.setSelectionRange(position + token.length, position + token.length);
  }
  readonly mediaPlacement = signal('cover');
  readonly pendingMediaDeleteId = signal<number | null>(null);
  readonly deletingMediaId = signal<number | null>(null);
  readonly vocabularies = signal<VocabularyItem[]>([]);
  readonly vocabularyError = signal<string | null>(null);

  readonly entryForm = this.fb.group({
    note: [''],
    markers: this.createMarkers(),
    crossReferences: this.createCrossReferences(),
    lemma: ['', [Validators.required, Validators.maxLength(255)]],
    pinyins: this.fb.array<FormGroup>([]),
    complexForms: this.fb.array<FormGroup>([]),
    homonyms: this.fb.array<FormGroup>([]),
    gramGroups: this.fb.array<FormGroup>([]),
    directPoses: this.fb.array<FormGroup>([]),
    senses: this.fb.array<FormGroup>([]),
  });

  private referenceBaseline = { g1: '', g2: '', g3: '', g4: '', g5: '' };
  readonly referenceSaved = signal(false);
  readonly referenceForm = this.fb.group({
    g1: [''],
    g2: [''],
    g3: [''],
    g4: [''],
    g5: [''],
  });

  readonly supportMaterialForm = this.fb.nonNullable.group({
    language: ['Chinese' as SupportMaterialLanguage, Validators.required],
    commentText: ['', [Validators.required, Validators.maxLength(4000)]],
  });

  readonly canEdit = computed(() => {
    const item = this.entry();
    if (!item) return false;
    return item.capabilities?.canEditContent ?? this.fallbackCanEdit(item.status);
  });

  readonly allowedTransitions = computed(() => {
    const item = this.entry();
    if (!item) return [];
    return item.capabilities?.allowedStatusTransitions ?? this.fallbackTransitions(item.status);
  });

  readonly canManageComments = computed(() => {
    const role = this.auth.editor()?.role;
    return role === 'SuperAdmin' || role === 'ChiefEditor' || role === 'DeputyChiefEditor';
  });

  get homonyms(): FormArray<FormGroup> {
    return this.entryForm.controls.homonyms;
  }
  nodeReferences(node: FormGroup): CrossReference[] {
    return this.formArrayAt(node, 'crossReferences').getRawValue() as CrossReference[];
  }

  get pinyins(): FormArray<FormGroup> {
    return this.entryForm.controls.pinyins;
  }

  get complexForms(): FormArray<FormGroup> {
    return this.entryForm.controls.complexForms;
  }

  get rootGramGroups(): FormArray<FormGroup> {
    return this.entryForm.controls.gramGroups;
  }

  get directPoses(): FormArray<FormGroup> {
    return this.entryForm.controls.directPoses;
  }

  get rootSenses(): FormArray<FormGroup> {
    return this.entryForm.controls.senses;
  }

  ngOnInit(): void {
    if (this.route.snapshot.data['newEntry']) {
      this.isNew.set(true);
      this.editing.set(true);
      const draft: EntryDetail = {
        id: 0,
        lemma: '',
        status: 'NewEntry',
        pinyin: null,
        pinyins: [],
        complexForms: [],
        homonyms: [],
        gramGroups: [],
        directPoses: [],
        senses: [],
        rowVersion: 0,
        mainAuthorDisplayName: null,
        lastEditorDisplayName: this.auth.editor()?.displayName ?? '',
        createdAtUtc: '',
        updatedAtUtc: '',
        capabilities: { canEditContent: true, allowedStatusTransitions: [] },
      };
      this.entry.set(draft);
      this.populateEntryForm(draft);
      this.loading.set(false);
      this.loadVocabularies();
      return;
    }
    this.loadVocabularies();
    this.route.fragment?.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(() => {
      this.scrollToLinkedSegment();
    });
    this.route.paramMap
      .pipe(
        map((params) => Number(params.get('id'))),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((id) => {
        this.entryChanges.next();
        this.entryId = id;
        this.validationIssues.set([]);
        this.returnToNewEntry.set(false);
        this.posError.set(null);
        this.draftWarning.set(null);
        this.entry.set(null);
        this.noteFieldToggled.set(null);
        this.comments.set([]);
        this.supportMaterials.set([]);
        this.media.set([]);
        Object.values(this.mediaUrls()).forEach((url) => URL.revokeObjectURL(url));
        this.mediaUrls.set({});
        this.editing.set(false);
        this.statusError.set(null);
        this.blockedStage.set(null);
        this.statusConfirmation.set(null);
        this.saveError.set(null);
        this.saveNotice.set(null);
        this.saveSuccess.set(false);
        this.reattachingMedia.set(null);
        this.pendingStaleMediaId.set(null);
        this.mediaTarget.set(null);
        this.pendingMediaDeleteId.set(null);
        this.pendingHomonymRemoval.set(null);
        this.commentTarget.set(null);
        this.replyingTo.set(null);
        this.commentText.set('');
        this.privateMessageRecipient.set(null);
        this.history.set([]);
        this.referenceBaseline = { g1: '', g2: '', g3: '', g4: '', g5: '' };
        this.referenceForm.reset();
        this.entryForm.markAsPristine();
        this.searchHighlight.query.set(this.route.snapshot.queryParamMap.get('q') ?? '');
        if (!Number.isInteger(id) || id < 1) {
          this.error.set(uiText('text_28026d93c7ab'));
          this.loading.set(false);
          return;
        }
        this.loadEntry();
        this.loadComments();
        this.loadSupportMaterials();
        this.loadReferenceMaterial();
        this.loadHistory();
        this.loadMedia();
      });
  }

  ngOnDestroy(): void {
    this.entryChanges.next();
    this.entryChanges.complete();
    this.searchHighlight.query.set('');
    const selectedPreview = this.selectedMediaPreview();
    if (selectedPreview) URL.revokeObjectURL(selectedPreview);
    Object.values(this.mediaUrls()).forEach((url) => URL.revokeObjectURL(url));
  }

  setTab(tab: EntryTab): void {
    this.activeTab.set(tab);
    if (tab === 'history' && !this.isNew()) this.loadHistory();
  }

  setNotesTab(tab: EntryNotesTab): void {
    if (tab !== 'reference') this.referencePinned.set(false);
    this.notesTab.set(tab);
    this.notesExpanded.set(true);
  }

  gramGroupsAt(homonymIndex: number): FormArray<FormGroup> {
    return this.homonyms.at(homonymIndex).get('gramGroups') as FormArray<FormGroup>;
  }

  sensesAt(homonymIndex: number, gramGroupIndex: number): FormArray<FormGroup> {
    return this.gramGroupsAt(homonymIndex).at(gramGroupIndex).get('senses') as FormArray<FormGroup>;
  }

  examplesAt(
    homonymIndex: number,
    gramGroupIndex: number,
    senseIndex: number,
  ): FormArray<FormGroup> {
    return this.sensesAt(homonymIndex, gramGroupIndex)
      .at(senseIndex)
      .get('examples') as FormArray<FormGroup>;
  }

  formArrayAt(group: FormGroup, name: string): FormArray<FormGroup> {
    return group.get(name) as FormArray<FormGroup>;
  }

  posOptions(): VocabularyItem[] {
    const options = this.vocabularies().filter((item) => item.category === 'pos');
    const visit = (node: FormGroup | FormArray): void => {
      if (node instanceof FormGroup) {
        const value = node.get('pos')?.value;
        if (value && !options.some(item => item.code === value)) options.push({id: -options.length - 1, category: 'pos', code: value, label: value, sortOrder: options.length});
      }
      for (const child of Object.values(node.controls)) if (child instanceof FormGroup || child instanceof FormArray) visit(child);
    };
    visit(this.entryForm);
    return options;
  }

  private posPeers(group: FormGroup): FormGroup[] {
    if (group.parent === this.rootGramGroups || group.parent === this.directPoses)
      return [...this.rootGramGroups.controls, ...this.directPoses.controls];
    return group.parent instanceof FormArray ? group.parent.controls as FormGroup[] : [];
  }

  isPosTaken(group: FormGroup, value: string): boolean {
    const code = value.trim().normalize();
    return !!code && this.posPeers(group).some(other => other !== group &&
      String(other.get('pos')?.value ?? '').trim().normalize() === code);
  }

  private guardPos(group: FormGroup): FormGroup {
    const control = group.get('pos')!;
    let previous = control.value;
    control.valueChanges.pipe(takeUntil(this.entryChanges), takeUntilDestroyed(this.destroyRef)).subscribe(value => {
      if (value !== previous && this.isPosTaken(group, String(value ?? ''))) {
        control.setValue(previous, {emitEvent:false});
        this.posError.set(validationText.DuplicatePos);
        return;
      }
      previous = value;
      this.posError.set(null);
    });
    return group;
  }

  private canAddPosGroup(groups: FormArray<FormGroup>): boolean {
    const peers = groups === this.rootGramGroups || groups === this.directPoses
      ? [...this.rootGramGroups.controls,...this.directPoses.controls] : groups.controls;
    const options = this.posOptions();
    if (options.length && options.every(pos => peers.some(g => g.get('pos')?.value === pos.code))) {
      this.posError.set(validationText.DuplicatePos);
      return false;
    }
    this.posError.set(null);
    return true;
  }

  markContentChanged(): void {
    this.entryForm.markAsDirty();
  }

  toRoman(value: number): string {
    if (!Number.isInteger(value) || value < 1) return '';

    const numerals: ReadonlyArray<readonly [number, string]> = [
      [1000, 'M'],
      [900, 'CM'],
      [500, 'D'],
      [400, 'CD'],
      [100, 'C'],
      [90, 'XC'],
      [50, 'L'],
      [40, 'XL'],
      [10, 'X'],
      [9, 'IX'],
      [5, 'V'],
      [4, 'IV'],
      [1, 'I'],
    ];
    let remainder = value;
    let result = '';

    for (const [amount, numeral] of numerals) {
      while (remainder >= amount) {
        result += numeral;
        remainder -= amount;
      }
    }

    return result;
  }

  structureLines(): string[] {
    const lines: string[] = [];
    const senses = (items: FormArray<FormGroup>, prefix: string) =>
      items.controls.forEach((sense, i) => {
        const examples = this.formArrayAt(sense, 'examples').length;
        lines.push(prefix + ' → S' + (i + 1) + (examples ? ' → E (' + examples + ')' : ' → ∅ E'));
      });
    const groups = (items: FormArray<FormGroup>, prefix: string) =>
      items.controls.forEach((group, i) => {
        const label =
          prefix +
          ' → POS ' +
          this.toRoman(i + 1) +
          ' [' +
          (group.get('pos')?.value || uiText('text_e4cf315a1455')) +
          ']';
        const children = this.formArrayAt(group, 'senses');
        if (children.length) senses(children, label);
        else lines.push(label + ' → ∅ S');
      });
    this.homonyms.controls.forEach((h, i) => {
      const prefix = uiText('text_c03395868fa8') + (i + 1);
      const children = this.formArrayAt(h, 'gramGroups');
      const direct = this.formArrayAt(h, 'directSenses');
      groups(children, prefix);
      senses(direct, prefix + ' → ∅ POS');
      if (!children.length && !direct.length) lines.push(prefix + ' → ∅ POS → ∅ S');
    });
    groups(this.rootGramGroups, uiText('text_9f9837e1d41d'));
    groups(this.directPoses, uiText('text_9f9837e1d41d'));
    senses(this.rootSenses, uiText('text_aa94b63db0aa'));
    return lines.length ? lines : [uiText('text_5d89e8060cf9')];
  }

  structureKind(): 'homonym' | 'grammar' | 'pos' | 'sense' | null {
    if (this.homonyms.length) return 'homonym';
    if (this.rootGramGroups.length) return 'grammar';
    if (this.directPoses.length) return 'pos';
    if (this.rootSenses.length) return 'sense';
    return null;
  }

  startStructure(kind: 'homonym' | 'grammar' | 'pos' | 'sense'): void {
    if (this.structureKind() !== null) return;
    if (kind === 'homonym') {
      this.homonyms.push(this.createHomonym());
      this.homonyms.push(this.createHomonym());
    }
    if (kind === 'grammar') this.rootGramGroups.push(this.createGramGroup(1));
    if (kind === 'pos') this.directPoses.push(this.createDirectPos());
    if (kind === 'sense') this.rootSenses.push(this.createSense(1));
    this.entryForm.markAsDirty();
  }

  addHomonym(): void {
    if (!this.homonyms.length && (this.rootGramGroups.length || this.rootSenses.length)) {
      const first = this.createHomonym();
      for (const [source, key] of [
        [this.rootGramGroups, 'gramGroups'],
        [this.rootSenses, 'directSenses'],
      ] as const) {
        const destination = this.formArrayAt(first, key);
        while (source.length) {
          const control = source.at(0);
          source.removeAt(0);
          destination.push(control);
        }
      }
      this.homonyms.push(first);
    }
    if (this.homonyms.length >= 10) return;
    this.homonyms.push(this.createHomonym());
    this.entryForm.markAsDirty();
  }

  readonly pendingHomonymRemoval = signal<number | null>(null);
  removeHomonym(index: number): void {
    const node = this.homonyms.at(index);
    if (!node) return;
    if (
      node.get('text')?.value ||
      ['gramGroups', 'directSenses', 'markers', 'crossReferences'].some(
        (key) => this.formArrayAt(node, key).length,
      )
    ) {
      this.pendingHomonymRemoval.set(index);
      return;
    }
    this.deleteHomonym(index);
  }
  confirmHomonymRemoval(): void {
    const index = this.pendingHomonymRemoval();
    if (index !== null) this.deleteHomonym(index);
    this.pendingHomonymRemoval.set(null);
  }
  private deleteHomonym(index: number): void {
    this.homonyms.removeAt(index);
    this.editingHomograph.set(null);
    this.entryForm.markAsDirty();
  }

  addGramGroup(homonymIndex: number): void {
    const groups = this.gramGroupsAt(homonymIndex);
    if (!this.canAddPosGroup(groups)) return;
    groups.push(this.createGramGroup(groups.length + 1));
    this.entryForm.markAsDirty();
  }

  addGroupTo(groups: FormArray<FormGroup>): void {
    if (groups.parent?.get('directSenses')?.value?.length) return;
    if (!this.canAddPosGroup(groups)) return;
    groups.push(this.createGramGroup(groups.length + 1));
    this.entryForm.markAsDirty();
  }

  removeGroupFrom(groups: FormArray<FormGroup>, index: number): void {
    groups.removeAt(index);
    this.posError.set(null);
    groups.controls.forEach((group, groupIndex) => group.get('number')?.setValue(groupIndex + 1));
    this.entryForm.markAsDirty();
  }

  addDirectPos(): void {
    if (!this.canAddPosGroup(this.directPoses)) return;
    this.directPoses.push(this.createDirectPos());
    this.entryForm.markAsDirty();
  }

  removeDirectPos(index: number): void {
    this.directPoses.removeAt(index);
    this.posError.set(null);
    this.entryForm.markAsDirty();
  }

  addSenseTo(senses: FormArray<FormGroup>): void {
    if (
      senses.parent?.get('directSenses') === senses &&
      senses.parent?.get('gramGroups')?.value?.length
    )
      return;
    senses.push(this.createSense(senses.length + 1));
    this.entryForm.markAsDirty();
    const control = senses.at(senses.length - 1).get('definition');
    afterNextRender(() => this.richFields?.find(field => field.control() === control)?.focusEditor(), { injector: this.injector });
  }

  removeSenseFrom(senses: FormArray<FormGroup>, index: number): void {
    if (senses.parent?.get('pos') && senses.length === 1) return;
    senses.removeAt(index);
    this.renumberSenses(senses);
    this.entryForm.markAsDirty();
  }

  addExampleTo(examples: FormArray<FormGroup>): void {
    const example = this.createExample();
    examples.push(example);
    this.entryForm.markAsDirty();
    if (this.canEditFields()) {
      this.activeEditorNode.set(example);
      afterNextRender(() => this.richFields?.find(field => field.control() === example.get('zh'))?.focusEditor(), { injector: this.injector });
    }
  }

  removeExampleFrom(examples: FormArray<FormGroup>, index: number): void {
    examples.removeAt(index);
    this.entryForm.markAsDirty();
  }

  removeGramGroup(homonymIndex: number, gramGroupIndex: number): void {
    const groups = this.gramGroupsAt(homonymIndex);
    groups.removeAt(gramGroupIndex);
    this.posError.set(null);
    groups.controls.forEach((group, index) => group.get('number')?.setValue(index + 1));
    this.entryForm.markAsDirty();
  }

  addSense(homonymIndex: number, gramGroupIndex: number): void {
    const senses = this.sensesAt(homonymIndex, gramGroupIndex);
    senses.push(this.createSense(senses.length + 1));
    this.entryForm.markAsDirty();
  }

  removeSense(homonymIndex: number, gramGroupIndex: number, senseIndex: number): void {
    const senses = this.sensesAt(homonymIndex, gramGroupIndex);
    senses.removeAt(senseIndex);
    this.renumberSenses(senses);
    this.entryForm.markAsDirty();
  }

  addExample(homonymIndex: number, gramGroupIndex: number, senseIndex: number): void {
    this.examplesAt(homonymIndex, gramGroupIndex, senseIndex).push(this.createExample());
    this.entryForm.markAsDirty();
  }

  removeExample(
    homonymIndex: number,
    gramGroupIndex: number,
    senseIndex: number,
    exampleIndex: number,
  ): void {
    this.examplesAt(homonymIndex, gramGroupIndex, senseIndex).removeAt(exampleIndex);
    this.entryForm.markAsDirty();
  }

  saveContent(): void {
    const item = this.entry();
    if (!item || !this.canEdit() || !this.editing() || this.saving() || this.referenceSaving()) return;
    this.saveNotice.set(null);

    if (this.writtenForms?.some((list) => !list.flushInline())) {
      this.saveError.set(null);
      return;
    }
    this.returnToNewEntry.set(false);
    this.statusError.set(null);
    this.draftWarning.set(null);
    const content = this.toSaveRequest(item.rowVersion);
    const blocking = entrySaveIssues(content);
    if (blocking.length || this.entryForm.controls.lemma.invalid) {
      this.validationIssues.set(blocking);
      this.saveError.set(blocking[0]?.message ?? uiText('text_3531a48c52a4'));
      return;
    }
    if (content.homonyms.length === 1 && this.normalizeStatus(item.status) !== 'NewEntry') {
      this.validationIssues.set([{path:'H1',message:validationText.SingleHomograph}]);
      this.saveError.set(validationText.SingleHomographSaveBlocked);
      this.returnToNewEntry.set(this.allowedTransitions().some(s => this.normalizeStatus(s) === 'NewEntry'));
      return;
    }
    if (item.id && this.contentBaseline?.entryId === item.id &&
        this.contentBaseline.request === JSON.stringify(this.toSaveRequest(0))) {
      this.entryForm.markAsPristine();
      if (this.referenceChanged()) {
        this.saveReferenceMaterial();
        return;
      }
      this.referenceForm.markAsPristine();
      this.saveSuccess.set(false);
      this.saveError.set(null);
      this.updateSavedValidation(item);
      this.saveNotice.set(uiText('text_6f09093e69d7'));
      return;
    }

    this.entryForm.markAllAsTouched();
    this.validationIssues.set(entryStructureIssues(content, this.vocabularies()));
    this.draftWarning.set(null);

    this.saving.set(true);
    this.saveError.set(null);
    this.referenceError.set(null);
    this.saveSuccess.set(false);
    this.concurrencyConflict.set(false);

    const creating = item.id === 0;
    const source = creating
      ? this.entriesService
          .create({ lemma: this.entryForm.controls.lemma.value!.trim(), pinyins: [] })
          .pipe(
            tap((created) => {
              this.entryId = created.id;
              this.entry.set(created);
            }),
            switchMap((created) =>
              this.entriesService.saveContent(created.id, this.toSaveRequest(created.rowVersion)),
            ),
          )
      : this.entriesService.saveContent(item.id, this.toSaveRequest(item.rowVersion));
    source
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        tap((updated) => this.entry.set(updated)),
        switchMap((updated) => {
          if (!this.referenceForm.dirty) return of(updated);
          const value = this.referenceForm.getRawValue();
          return this.collaboration
            .saveReferenceMaterial(updated.id, {
              g1: value.g1 ?? '',
              g2: value.g2 ?? '',
              g3: value.g3 ?? '',
              g4: value.g4 ?? '',
              g5: value.g5 ?? '',
            })
            .pipe(
              tap((detail) => {
                this.populateReference(detail);
                this.referenceForm.markAsPristine();
                this.referenceSaved.set(true);
              }),
              switchMap(() => of(updated)),
              catchError((error) => {
                this.referenceError.set(
                  uiText('text_f41acc5c3bf3'),
                );
                throw error;
              }),
            );
        }),
        finalize(() => this.saving.set(false)),
      )
      .subscribe({
        next: (updated) => {
          this.entry.set(updated);
          this.populateEntryForm(updated);
          this.editing.set(false);
          this.updateSavedValidation(updated);
          this.saveSuccess.set(true);
          this.statusError.set(null);
          if (this.isNew()) {
            this.isNew.set(false);
            void this.router.navigate(['/adminpanel/entries', updated.id], { replaceUrl: true });
          }
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) => {
          this.validationIssues.set(error.error?.issues ?? []);
          if (error.status === 409 && error.error?.code === 'duplicate_title') {
            this.concurrencyConflict.set(false);
            this.saveError.set(validationText.DuplicateHeadword);
            return;
          }
          if (error.status === 409) {
            this.concurrencyConflict.set(true);
            this.saveError.set(uiText('text_f57d0e33bc99'));
            return;
          }
          this.saveError.set(
            this.referenceError() ?? this.problemMessage(error, uiText('text_fb5856eb02e0')),
          );
        },
      });
  }

  reloadAfterConflict(): void {
    this.concurrencyConflict.set(false);
    this.loadEntry();
  }

  changeStatus(targetStatus: string): void {
    const item = this.entry();
    if (!item || !item.id || this.changingStatus()) return;
    this.blockedStage.set(targetStatus);
    if (this.entryForm.dirty || this.referenceForm.dirty) {
      this.validationIssues.set([]);
      this.statusError.set(
        uiText('text_e0067535c54f'),
      );
      return;
    }

    const validationErrors = this.publishValidationErrors(targetStatus);
    if (validationErrors.length) {
      this.statusError.set(validationText.StageBlocked);
      return;
    }

    this.statusError.set(null);
    this.statusConfirmation.set(targetStatus);
  }

  confirmStatusChange(): void {
    const item = this.entry();
    const targetStatus = this.statusConfirmation();
    if (!item || !targetStatus || this.changingStatus()) return;

    this.statusConfirmation.set(null);
    this.changingStatus.set(targetStatus);
    this.statusError.set(null);
    this.entriesService
      .changeStatus(item.id, targetStatus)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.changingStatus.set(null)),
      )
      .subscribe({
        next: (updated) => {
          this.entry.set(updated);
          this.validationIssues.set([]);
          this.draftWarning.set(null);
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) => {
          this.validationIssues.set(error.error?.issues ?? []);
          this.statusError.set(this.problemMessage(error, uiText('text_ee9603e9c9fa')));
        },
      });
  }

  cancelStatusChange(): void {
    this.statusConfirmation.set(null);
  }

  updateCommentText(event: Event): void {
    this.commentText.set((event.target as HTMLTextAreaElement).value);
  }

  addComment(): void {
    const text = this.commentText().trim();
    if (!text || this.commentSaving()) return;

    this.commentSaving.set(true);
    this.commentError.set(null);
    this.collaboration
      .addComment(this.entryId, text, {
        targetSegmentId: this.commentTarget(),
        replyToCommentId: this.replyingTo()?.id,
      })
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.commentSaving.set(false)),
      )
      .subscribe({
        next: (comment) => {
          this.comments.update((comments) => [...comments, comment]);
          this.commentText.set('');
          this.replyingTo.set(null);
          this.commentTarget.set(null);
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) =>
          this.commentError.set(this.problemMessage(error, uiText('text_936b96a2366a'))),
      });
  }

  startCommentEdit(comment: CommentSummary): void {
    if (!this.canEditComment(comment)) return;
    this.editingCommentId.set(comment.id);
    this.editingCommentText.set(comment.commentText);
  }

  updateEditingCommentText(event: Event): void {
    this.editingCommentText.set((event.target as HTMLTextAreaElement).value);
  }

  saveCommentEdit(): void {
    const id = this.editingCommentId();
    const text = this.editingCommentText().trim();
    const comment = this.comments().find(item => item.id === id);
    if (!id || !text || !comment || !this.canEditComment(comment)) return;

    this.collaboration.updateComment(id, text).subscribe({
      next: (updated) => {
        this.comments.update((comments) =>
          comments.map((item) => (item.id === id ? updated : item)),
        );
        this.editingCommentId.set(null);
      },
      error: (error: HttpErrorResponse) =>
        this.commentError.set(this.problemMessage(error, uiText('text_1f71f83b18df'))),
    });
  }

  requestCommentDelete(id: number): void {
    this.pendingCommentDeleteId.set(id);
  }

  deleteComment(id: number): void {
    if (this.deletingCommentId()) return;
    this.deletingCommentId.set(id);
    this.commentError.set(null);
    this.collaboration
      .deleteComment(id)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deletingCommentId.set(null)),
      )
      .subscribe({
        next: () => {
          this.comments.update((comments) => comments.map((item) => item.id === id ? {...item, status: 'Archived'} : item));
          this.pendingCommentDeleteId.set(null);
        },
        error: (error: HttpErrorResponse) =>
          this.commentError.set(this.problemMessage(error, uiText('text_94f2b616c598'))),
      });
  }

  canEditComment(comment: CommentSummary): boolean {
    return comment.status !== 'Archived' && comment.authorEditorId === this.auth.editor()?.id;
  }

  canArchiveComment(comment: CommentSummary): boolean {
    return comment.status !== 'Archived' && (this.canEditComment(comment) || this.canManageComments());
  }

  addSupportMaterial(): void {
    if (this.supportMaterialForm.invalid || this.supportMaterialSaving()) {
      this.supportMaterialForm.markAllAsTouched();
      return;
    }

    const value = this.supportMaterialForm.getRawValue();
    this.supportMaterialSaving.set(true);
    this.supportMaterialError.set(null);
    this.collaboration
      .addSupportMaterial(this.entryId, {
        language: value.language,
        commentText: value.commentText.trim(),
      })
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.supportMaterialSaving.set(false)),
      )
      .subscribe({
        next: (item) => {
          this.supportMaterials.update((items) => [item, ...items]);
          this.supportMaterialForm.reset({ language: 'Chinese', commentText: '' });
        },
        error: (error: HttpErrorResponse) =>
          this.supportMaterialError.set(
            this.problemMessage(error, uiText('text_2cd0c65e962c')),
          ),
      });
  }

  requestSupportMaterialDelete(id: number): void {
    this.pendingSupportMaterialDeleteId.set(id);
  }

  deleteSupportMaterial(id: number): void {
    if (this.deletingSupportMaterialId()) return;
    this.deletingSupportMaterialId.set(id);
    this.supportMaterialError.set(null);
    this.collaboration
      .deleteSupportMaterial(this.entryId, id)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deletingSupportMaterialId.set(null)),
      )
      .subscribe({
        next: () => {
          this.supportMaterials.update((items) => items.filter((item) => item.id !== id));
          this.pendingSupportMaterialDeleteId.set(null);
        },
        error: (error: HttpErrorResponse) =>
          this.supportMaterialError.set(
            this.problemMessage(error, uiText('text_dfb3af713d64')),
          ),
      });
  }

  supportLanguageLabel(language: SupportMaterialLanguage): string {
    return {
      get English() { return uiText('text_f7d5e41d6b8f'); },
      get Chinese() { return uiText('text_3924099cc57a'); },
      get Russian() { return uiText('text_515d93b29ee2'); },
      get Other() { return uiText('text_cbad27f70cd5'); },
    }[language];
  }

  saveReferenceMaterial(): void {
    if (!this.canEdit() || !this.editing() || this.referenceSaving() || this.saving()) return;
    if (!this.entryId) {
      this.saveContent();
      return;
    }
    this.referenceSaved.set(false);
    this.referenceError.set(null);
    this.saveNotice.set(null);
    if (!this.referenceChanged()) {
      this.referenceForm.markAsPristine();
      this.saveNotice.set(uiText('text_6f09093e69d7'));
      return;
    }
    this.referenceSaving.set(true);
    const value = this.referenceForm.getRawValue();
    this.collaboration
      .saveReferenceMaterial(this.entryId, {
        g1: value.g1 ?? '',
        g2: value.g2 ?? '',
        g3: value.g3 ?? '',
        g4: value.g4 ?? '',
        g5: value.g5 ?? '',
      })
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.referenceSaving.set(false)),
      )
      .subscribe({
        next: (detail) => {
          this.populateReference(detail);
          this.referenceForm.markAsPristine();
          this.referenceSaved.set(true);
          this.statusError.set(null);
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) =>
          this.referenceError.set(
            this.problemMessage(error, uiText('text_933056b045e3')),
          ),
      });
  }

  selectMedia(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.clearSelectedMedia(false);
    this.mediaError.set(null);
    if (!file) return;

    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];
    if (!allowedTypes.includes(file.type)) {
      this.mediaError.set(uiText('text_a183ed5ea5ac'));
      input.value = '';
      return;
    }
    if (file.size <= 0 || file.size > 5 * 1024 * 1024) {
      this.mediaError.set(uiText('text_225ea322ac0e'));
      input.value = '';
      return;
    }

    this.selectedMedia.set(file);
    this.selectedMediaPreview.set(URL.createObjectURL(file));
  }

  updateMediaPlacement(event: Event): void {
    this.mediaPlacement.set((event.target as HTMLSelectElement).value);
  }

  uploadMedia(): void {
    const file = this.selectedMedia();
    if (!file || !this.canEditFields() || !this.entryId || this.mediaSaving()) return;
    if (!this.mediaDisplayName().trim()) {
      this.mediaError.set(uiText('text_5f10060fae31'));
      return;
    }
    if (this.mediaTarget() && !this.mediaTarget()!.node.get('id')?.value) return;

    this.mediaSaving.set(true);
    this.mediaError.set(null);
    this.mediaService
      .upload(this.entryId, file, this.mediaPlacement(), this.mediaDisplayName())
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.mediaSaving.set(false)),
      )
      .subscribe({
        next: (item) => {
          this.media.update((items) => [item, ...items]);
          this.loadMediaUrl(item);
          this.clearSelectedMedia();
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) =>
          this.mediaError.set(this.problemMessage(error, uiText('text_f3cc0ba262e5'))),
      });
  }

  requestMediaDelete(id: number): void {
    this.pendingMediaDeleteId.set(id);
  }

  deleteMedia(id: number): void {
    if (!this.canEdit() || this.deletingMediaId()) return;
    this.deletingMediaId.set(id);
    this.mediaError.set(null);
    this.mediaService
      .delete(id)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.deletingMediaId.set(null)),
      )
      .subscribe({
        next: () => {
          const url = this.mediaUrls()[id];
          if (url) URL.revokeObjectURL(url);
          this.mediaUrls.update((urls) => {
            const next = { ...urls };
            delete next[id];
            return next;
          });
          this.media.update((items) => items.filter((item) => item.id !== id));
          this.pendingMediaDeleteId.set(null);
          this.loadHistory();
        },
        error: (error: HttpErrorResponse) =>
          this.mediaError.set(this.problemMessage(error, uiText('text_aa9e5999ceb3'))),
      });
  }

  mediaUrl(id: number): string | null {
    return this.mediaUrls()[id] ?? null;
  }

  clearSelectedMedia(resetInput = true): void {
    const preview = this.selectedMediaPreview();
    if (preview) URL.revokeObjectURL(preview);
    this.selectedMedia.set(null);
    this.selectedMediaPreview.set(null);
    if (resetInput && this.mediaInput) this.mediaInput.nativeElement.value = '';
  }

  statusLabel(status: string): string {
    return getStatusMeta(status).label;
  }

  historyActionLabel(action: string): string {
    return (
      {
        get Created() { return uiText('text_94f698be8d6c'); },
        get StatusChanged() { return uiText('text_5a02c560603a'); },
        get ContentEdited() { return uiText('text_395894a909c3'); },
        get CommentAdded() { return uiText('text_1748497a6e9a'); },
        get Archived() { return uiText('text_5a86d5e5dac6'); },
        get Other() { return uiText('text_703bfb9fc127'); },
      }[action] ?? action
    );
  }

  historyDetail(item: EntryHistoryItem): string | null {
    if (item.action === 'StatusChanged') {
      const before = this.statusFromAuditValue(item.oldValue);
      const after = this.statusFromAuditValue(item.newValue);
      if (before && after) return `${this.statusLabel(before)} → ${this.statusLabel(after)}`;
    }
    if (item.notes) {
      const translated = serverUiText(item.notes);
      if (translated !== item.notes) return translated;
    }
    return (
      (item.notes ? item.notes.split('; ').map(serverUiText).join('; ') : null) ||
      (item.action === 'ContentEdited' ? uiText('text_7c5d47355a1b') : null)
    );
  }
  historySection(item: EntryHistoryItem): string {
    if (item.action === 'StatusChanged') return uiText('text_c5365987d8ac');
    if (item.action === 'CommentAdded') return uiText('text_1cd588b6e262');
    if (/comment/i.test(item.notes || '')) return uiText('text_1cd588b6e262');
    if (/reference/i.test(item.notes || '')) return uiText('text_d546fccc8ec5');
    return uiText('text_3660db45f50e');
  }

  private loadEntry(): void {
    this.loading.set(true);
    this.error.set(null);
    this.entriesService
      .getById(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.loading.set(false)),
      )
      .subscribe({
        next: (entry) => {
          this.entry.set(entry);
          this.populateEntryForm(entry);
          this.scrollToLinkedSegment();
        },
        error: (error: HttpErrorResponse) =>
          this.error.set(
            error.status === 404 ? uiText('text_d5a55bb10c11') : uiText('text_af4bd847d879'),
          ),
      });
  }

  private scrollToLinkedSegment(): void {
    const fragment = this.route.snapshot.fragment;
    if (!fragment || !/^segment-\d+$/.test(fragment)) return;
    this.activeTab.set('content');
    afterNextRender(() => {
      if (fragment !== this.route.snapshot.fragment) return;
      document.getElementById(fragment)?.scrollIntoView({ block: 'start' });
    }, { injector: this.injector });
  }

  private loadVocabularies(): void {
    this.entriesService.getVocabularies().subscribe({
      next: (items) => this.vocabularies.set(items),
      error: () => this.vocabularyError.set(uiText('text_30fb26365b59')),
    });
  }

  private loadComments(): void {
    this.commentsLoading.set(true);
    this.collaboration
      .getComments(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.commentsLoading.set(false)),
      )
      .subscribe({
        next: (comments) => this.comments.set(comments),
        error: () => this.commentError.set(uiText('text_abf81398f393')),
      });
  }

  private loadSupportMaterials(): void {
    this.supportMaterialsLoading.set(true);
    this.supportMaterialError.set(null);
    this.collaboration
      .getSupportMaterials(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.supportMaterialsLoading.set(false)),
      )
      .subscribe({
        next: (items) => this.supportMaterials.set(items),
        error: () => this.supportMaterialError.set(uiText('text_82a1869fa0bb')),
      });
  }

  private loadReferenceMaterial(): void {
    this.referenceLoading.set(true);
    this.collaboration
      .getReferenceMaterial(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        catchError((error: HttpErrorResponse) => {
          if (error.status === 404) return of(null);
          this.referenceError.set(uiText('text_5991c499d176'));
          return of(null);
        }),
        finalize(() => this.referenceLoading.set(false)),
      )
      .subscribe((detail) => {
        if (detail) this.populateReference(detail);
      });
  }

  private loadHistory(): void {
    this.historyLoading.set(true);
    this.historyError.set(null);
    this.entriesService
      .getHistory(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.historyLoading.set(false)),
      )
      .subscribe({
        next: (items) => this.history.set(items),
        error: () => this.historyError.set(uiText('text_0bb8e56dda4a')),
      });
  }

  private loadMedia(): void {
    this.mediaLoading.set(true);
    this.mediaError.set(null);
    this.mediaService
      .listForEntry(this.entryId)
      .pipe(
        takeUntil(this.entryChanges),
        takeUntilDestroyed(this.destroyRef),
        finalize(() => this.mediaLoading.set(false)),
      )
      .subscribe({
        next: (items) => {
          this.media.set(items);
          items.forEach((item) => this.loadMediaUrl(item));
        },
        error: (error: HttpErrorResponse) =>
          this.mediaError.set(this.problemMessage(error, uiText('text_740c7a592185'))),
      });
  }

  private loadMediaUrl(item: MediaAssetItem): void {
    this.mediaService
      .getContent(item.storageUrl)
      .pipe(takeUntil(this.entryChanges), takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (blob) => {
          const previous = this.mediaUrls()[item.id];
          if (previous) URL.revokeObjectURL(previous);
          const url = URL.createObjectURL(blob);
          this.mediaUrls.update((urls) => ({ ...urls, [item.id]: url }));
        },
        error: () => this.mediaError.set(uiText('text_b380751f8bc0', { p0: item.originalFilename })),
      });
  }

  private populateEntryForm(entry: EntryDetail): void {
    this.entryForm.setControl('markers', this.createMarkers(entry.markers));
    this.entryForm.setControl('crossReferences', this.createCrossReferences(entry.crossReferences));
    this.entryForm.controls.lemma.setValue(entry.lemma);
    this.entryForm.controls.note.setValue(entry.note ?? '');
    this.pinyins.clear();
    for (const pinyin of entry.pinyins ?? []) this.pinyins.push(this.createPinyin(pinyin));
    this.complexForms.clear();
    for (const form of entry.complexForms ?? [])
      this.complexForms.push(this.createComplexForm(form));
    this.homonyms.clear();
    for (const homonym of entry.homonyms) {
      const node = this.createHomonym(homonym);
      if (this.pinyins.length === 1 && !homonym.pinyinIds?.length && homonym.pinyinId == null && homonym.pinyinOrder == null) {
        const only = this.pinyins.at(0).getRawValue();
        node.patchValue(only.id != null ? { pinyinIds: [only.id] } : {
          pinyinOrder: only.order ?? 0, labelMode: homonym.text?.trim() ? 'labelWithPinyin' : 'pinyin',
        });
      }
      this.homonyms.push(node);
    }
    this.rootGramGroups.clear();
    for (const group of entry.gramGroups ?? [])
      this.rootGramGroups.push(this.createGramGroup(group.number, group));
    this.directPoses.clear();
    for (const pos of entry.directPoses ?? []) this.directPoses.push(this.createDirectPos(pos));
    this.rootSenses.clear();
    for (const sense of entry.senses ?? [])
      this.rootSenses.push(this.createSense(sense.number, sense));
    this.entryForm.markAsPristine();
    this.contentBaseline = { entryId: entry.id, request: JSON.stringify(this.toSaveRequest(0)) };
    this.updateSavedValidation(entry);
  }

  private updateSavedValidation(item: EntryDetail): void {
    if (!item.id) {
      this.validationIssues.set([]);
      this.draftWarning.set(null);
      return;
    }
    const issues = item.validationIssues?.map(i => ({ ...i, message: serverUiText(i.message) }))
      ?? entryStructureIssues(this.toSaveRequest(item.rowVersion), this.vocabularies());
    this.validationIssues.set(issues);
    this.draftWarning.set(issues.length ? validationText.SavedIncomplete : null);
  }

  private populateReference(detail: ReferenceMaterialDetail): void {
    this.referenceForm.setValue({
      g1: detail.g1,
      g2: detail.g2,
      g3: detail.g3,
      g4: detail.g4,
      g5: detail.g5,
    });
    this.referenceBaseline = {
      g1: detail.g1 ?? '',
      g2: detail.g2 ?? '',
      g3: detail.g3 ?? '',
      g4: detail.g4 ?? '',
      g5: detail.g5 ?? '',
    };
    this.referenceForm.markAsPristine();
  }

  private referenceChanged(): boolean {
    const current = this.referenceForm.getRawValue();
    return Object.entries(this.referenceBaseline).some(([key, value]) =>
      (current[key as keyof typeof current] ?? '') !== value,
    );
  }

  private statusFromAuditValue(value: string | null): string | null {
    if (!value) return null;
    try {
      const parsed = JSON.parse(value) as { status?: string };
      return parsed.status ?? null;
    } catch {
      return null;
    }
  }

  private createHomonym(homonym?: Homonym & { senses?: Sense[] }): FormGroup {
    return this.fb.group({
      pinyinIds: this.fb.nonNullable.control<number[]>(homonym?.pinyinIds ?? []),
      id: [homonym?.id ?? null],
      pinyinId: [homonym?.pinyinId ?? null],
      pinyinOrder: [homonym?.pinyinOrder ?? null],
      labelMode: [
        homonym?.labelMode ??
          (homonym?.pinyinId != null || homonym?.pinyinOrder != null ? 'pinyin' : 'independent'),
      ],
      text: [homonym?.text ?? ''],
      directSenses: this.fb.array<FormGroup>(
        (homonym?.directSenses ?? []).map((s) => this.createSense(s.number, s)),
      ),
      markers: this.createMarkers(homonym?.markers),
      crossReferences: this.createCrossReferences(homonym?.crossReferences),
      gramGroups: this.fb.array<FormGroup>(
        homonym
          ? (
              homonym.gramGroups ?? [
                {
                  id: null,
                  posSegmentId: null,
                  number: 1,
                  pos: null,
                  markers: [],
                  crossReferences: [],
                  senses: homonym.senses ?? [],
                },
              ]
            ).map((group) => this.createGramGroup(group.number, group))
          : [],
      ),
    });
  }

  private createPinyin(pinyin: PinyinItem): FormGroup {
    return this.fb.group({ id: [pinyin.id], value: [pinyin.value], order: [pinyin.order] });
  }

  private createComplexForm(form: ComplexFormItem): FormGroup {
    return this.fb.group({ id: [form.id], value: [form.value], order: [form.order] });
  }

  private createGramGroup(number: number, group?: GramGroup): FormGroup {
    return this.guardPos(this.fb.group({
      id: [group?.id ?? null],
      posSegmentId: [group?.posSegmentId ?? null],
      number: [number],
      pos: [group?.pos ?? '', Validators.required],
      markers: this.createMarkers(group?.markers),
      crossReferences: this.createCrossReferences(group?.crossReferences),
      senses: this.fb.array<FormGroup>(
        group
          ? group.senses.map((sense) => this.createSense(sense.number, sense))
          : [this.createSense(1)],
      ),
    }));
  }

  private createDirectPos(pos?: DirectPos): FormGroup {
    return this.guardPos(this.fb.group({
      id: [pos?.id ?? null],
      pos: [pos?.pos ?? '', Validators.required],
      markers: this.createMarkers(pos?.markers),
      crossReferences: this.createCrossReferences(pos?.crossReferences),
      senses: this.fb.array<FormGroup>(
        pos
          ? pos.senses.map((sense) => this.createSense(sense.number, sense))
          : [this.createSense(1)],
      ),
    }));
  }

  private createSense(number: number, sense?: Sense): FormGroup {
    return this.fb.group({
      id: [sense?.id ?? null],
      definitionId: [sense?.definitionId ?? null],
      number: [number],
      definition: [sense?.definition ?? ''],
      markers: this.createMarkers(sense?.markers),
      crossReferences: this.createCrossReferences(sense?.crossReferences),
      examples: this.fb.array<FormGroup>(
        (sense?.examples ?? []).map((example) => this.createExample(example)),
      ),
    });
  }

  private createExample(example?: Example): FormGroup {
    return this.fb.group({
      id: [example?.id ?? null],
      zhSegmentId: [example?.zhSegmentId ?? null],
      kaSegmentId: [example?.kaSegmentId ?? null],
      zh: [example?.zh ?? ''],
      ka: [example?.ka ?? ''],
      markers: this.createMarkers(example?.markers),
      crossReferences: this.createCrossReferences(example?.crossReferences),
    });
  }

  private createMarkers(items: EditorialMarker[] = []): FormArray<FormGroup> {
    return this.fb.array<FormGroup>(
      items.map((item) =>
        this.fb.group({
          id: [item.id],
          category: [item.category],
          value: [item.value],
          textOffset: [item.textOffset ?? null],
          textField: [item.textField ?? null],
          displayText: [item.displayText ?? null],
        }),
      ),
    );
  }

  private createCrossReferences(items: CrossReference[] = []): FormArray<FormGroup> {
    return this.fb.array<FormGroup>(
      items.map((item) =>
        this.fb.group({
          id: [item.id],
          type: [item.type],
          label: [item.label],
          target: [item.target],
          targetEntryId: [item.targetEntryId ?? null],
          targetEntryLemma: [item.targetEntryLemma ?? null],
          targets: [item.targets ?? []],
          displayText: [item.displayText ?? ''],
          placement: [item.placement],
          textOffset: [item.textOffset ?? null],
          textField: [item.textField ?? null],
        }),
      ),
    );
  }

  private renumberSenses(senses: FormArray<FormGroup>): void {
    senses.controls.forEach((sense, index) => sense.get('number')?.setValue(index + 1));
  }

  private toSaveRequest(rowVersion: number): SaveEntryContentRequest {
    const raw = this.entryForm.getRawValue();
    const homonyms = (raw.homonyms ?? []) as unknown as Homonym[];
    const gramGroups = (raw.gramGroups ?? []) as unknown as GramGroup[];
    const directPoses = (raw.directPoses ?? []) as unknown as DirectPos[];
    const senses = (raw.senses ?? []) as unknown as Sense[];
    const pinyins = (raw.pinyins ?? []) as unknown as PinyinItem[];
    const complexForms = (raw.complexForms ?? []) as unknown as ComplexFormItem[];

    const mapExample = (example: Example): Example => ({
      id: example.id ?? null,
      zhSegmentId: example.zhSegmentId ?? null,
      kaSegmentId: example.kaSegmentId ?? null,
      zh: example.zh ?? '',
      ka: example.ka ?? '',
      markers: example.markers ?? [],
      crossReferences: example.crossReferences ?? [],
    });
    const mapSense = (sense: Sense, index: number): Sense => ({
      id: sense.id ?? null,
      definitionId: sense.definitionId ?? null,
      number: index + 1,
      definition: sense.definition ?? '',
      markers: sense.markers ?? [],
      crossReferences: sense.crossReferences ?? [],
      examples: (sense.examples ?? []).map(mapExample),
    });
    const mapGroup = (group: GramGroup, index: number): GramGroup => ({
      id: group.id ?? null,
      posSegmentId: group.posSegmentId ?? null,
      number: index + 1,
      pos: group.pos?.trim() || null,
      markers: group.markers ?? [],
      crossReferences: group.crossReferences ?? [],
      senses: (group.senses ?? []).map(mapSense),
    });
    const mapDirectPos = (pos: DirectPos): DirectPos => ({
      id: pos.id ?? null,
      pos: pos.pos?.trim() ?? '',
      markers: pos.markers ?? [],
      crossReferences: pos.crossReferences ?? [],
      senses: (pos.senses ?? []).map(mapSense),
    });

    return {
      lemma: raw.lemma?.trim() ?? '',
      pinyins: pinyins.map((item, index) => ({
        id: item.id ?? null,
        value: item.value.trim(),
        order: index,
      })),
      complexForms: complexForms.map((item, index) => ({
        id: item.id ?? null,
        value: item.value.trim(),
        order: index,
      })),
      rowVersion,
      note: raw.note?.trim() ?? '',
      markers: (raw.markers ?? []) as unknown as EditorialMarker[],
      crossReferences: (raw.crossReferences ?? []) as unknown as CrossReference[],
      homonyms: homonyms.map((homonym) => ({
        pinyinIds: homonym.pinyinIds ?? [],
        pinyinId: homonym.pinyinId ?? null,
        pinyinOrder: homonym.pinyinOrder ?? null,
        labelMode: homonym.labelMode ?? null,
        id: homonym.id ?? null,
        text: homonym.text?.trim() ?? '',
        directSenses: (homonym.directSenses ?? []).map(mapSense),
        markers: homonym.markers ?? [],
        crossReferences: homonym.crossReferences ?? [],
        gramGroups: (homonym.gramGroups ?? []).map(mapGroup),
      })),
      gramGroups: gramGroups.map(mapGroup),
      directPoses: directPoses.map(mapDirectPos),
      senses: senses.map(mapSense),
    };
  }

  private publishValidationErrors(targetStatus: string): string[] {
    if (['NewEntry','Archived'].includes(this.normalizeStatus(targetStatus))) {
      this.validationIssues.set([]);
      return [];
    }
    const content = this.toSaveRequest(this.entry()?.rowVersion ?? 0);
    const issues = [...new Map([...entrySaveIssues(content), ...entryStructureIssues(content,this.vocabularies())]
      .map(issue => [issue.path + "\0" + issue.message, issue])).values()];
    this.validationIssues.set(issues);
    return issues.map(i => i.message);
  }

  confirmReturnToNewEntry(): void {
    const item = this.entry();
    if (!item || this.changingStatus() || !this.allowedTransitions().some(s => this.normalizeStatus(s) === 'NewEntry')) return;
    this.changingStatus.set('NewEntry');
    this.entriesService.changeStatus(item.id,'NewEntry').pipe(
      takeUntil(this.entryChanges), takeUntilDestroyed(this.destroyRef),
      finalize(() => this.changingStatus.set(null)),
    ).subscribe({
      next: updated => {
        this.returnToNewEntry.set(false);
        this.entry.set(updated);
        this.populateEntryForm(updated);
        this.referenceForm.reset({g1:'',g2:'',g3:'',g4:'',g5:''});
        this.loadReferenceMaterial();
        this.saveError.set(null);
        this.validationIssues.set([]);
        this.editing.set(true);
        this.loadHistory();
      },
      error: (error: HttpErrorResponse) => {
        this.returnToNewEntry.set(false);
        this.statusError.set(this.problemMessage(error,uiText('text_ee9603e9c9fa')));
      },
    });
  }

  private fallbackCanEdit(status: string): boolean {
    const role = this.auth.editor()?.role;
    const normalized = this.normalizeStatus(status);
    if (
      role === 'SuperAdmin' ||
      role === 'ChiefEditor' ||
      role === 'DeputyChiefEditor' ||
      role === 'Editor'
    )
      return true;
    if (role === 'AssistantEditor') return normalized === 'NewEntry';
    return role === 'KaEditor' && normalized === 'KaReview';
  }

  private fallbackTransitions(status: string): string[] {
    const role = this.auth.editor()?.role;
    const current = this.normalizeStatus(status);
    const all = ['NewEntry', 'ZhReview', 'KaReview', 'Ready', 'Published', 'Archived'];
    if (role === 'SuperAdmin' || role === 'ChiefEditor' || role === 'DeputyChiefEditor')
      return all.filter((item) => item !== current);
    if (role === 'Editor') {
      const working = ['NewEntry', 'ZhReview', 'KaReview', 'Ready'];
      return working.includes(current) || current === 'Published' ? working.filter((item) => item !== current) : [];
    }
    if (role === 'KaEditor' && current === 'KaReview') return ['ZhReview', 'Ready'];
    return [];
  }

  private normalizeStatus(status: string): string {
    const compact = status.replace(/[_-]/g, '').toLowerCase();
    return (
      {
        newentry: 'NewEntry',
        zhreview: 'ZhReview',
        kareview: 'KaReview',
        ready: 'Ready',
        published: 'Published',
        archived: 'Archived',
      }[compact] ?? status
    );
  }

  private problemMessage(error: HttpErrorResponse, fallback: string): string {
    const problem = error.error as ApiProblem | null;
    return problem?.detail ?? problem?.message ?? fallback;
  }
}
