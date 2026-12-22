import { uiText } from '../../../core/i18n/ui-text';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { getStatusMeta } from '../../../shared/status-badge/status-badge';
import { EditorIdentity, EditorDirectory } from '../../../shared/editor-identity';
import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  computed,
  DestroyRef,
  inject,
  OnInit,
  signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { EditorListItem } from '../../../core/models/admin.models';
import { EditorRole, editorRoleCodes } from '../../../core/models/auth.models';
import { EditorsService } from '../../../core/services/editors.service';
import { PanelFontControl } from '../../../shared/panel-font-control';
import { AuthService } from '../../../core/services/auth.service';
import { AccountingService } from '../../../core/services/accounting.service';
import { EditorAccountingDetail } from '../../../core/models/admin.models';
import { StatusBadge } from '../../../shared/status-badge/status-badge';

@Component({
  selector: 'app-users-page',
  imports: [
    RouterLink,
    StatusBadge,
    EditorIdentity,
    DatePipe,
    ReactiveFormsModule,
    PanelFontControl,
  ],
  templateUrl: './users-page.html',
  styleUrl: './users-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class UsersPage implements OnInit {
  readonly uiText = uiText;
  get archiveScoreNote(): string { return uiText('text_d82c64b50fbb'); }

  readonly statusMeta = getStatusMeta;
  totalCount(counts: Record<string, number> | undefined, excludeArchived = false): number {
    return Object.entries(counts ?? {})
      .filter(([stage]) => !excludeArchived || stage !== 'Archived')
      .reduce((sum, [, count]) => sum + count, 0);
  }
  workStageColor(stage: string): string {
    return ({ NewEntry: '#85888e', ZhReview: '#a62c2b', KaReview: '#286fac', Ready: '#23743f', Published: '#1a1c1f', Archived: '#c0b094' } as Record<string, string>)[stage] ?? '#1a1c1f';
  }
  private readonly fb = inject(FormBuilder);
  readonly canManage = computed(() => this.auth.editor()?.role === 'SuperAdmin');
  private readonly auth = inject(AuthService);
  private readonly accounting = inject(AccountingService);
  private readonly directory = inject(EditorDirectory);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroyRef = inject(DestroyRef);
  private requestedWorkEditor: number | null = null;
  readonly profile = signal<EditorListItem | null>(null);
  readonly work = signal<EditorAccountingDetail | null>(null);
  readonly workError = signal('');
  readonly workStatuses = ['NewEntry', 'ZhReview', 'KaReview', 'Ready', 'Published', 'Archived'];
  readonly profileForm = this.fb.nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    chineseName: [''],
    email: ['', [Validators.required, Validators.email]],
    weChatAccount: [''],
  });
  openProfile(editor: EditorListItem): void {
    this.profile.set(editor);
    this.work.set(null);
    this.workError.set('');
    this.profileForm.reset({
      firstName: editor.firstName || editor.displayName,
      lastName: editor.lastName || '',
      chineseName: editor.chineseName || '',
      email: editor.email,
      weChatAccount: editor.weChatAccount || '',
    });
    if (this.canManage()) this.profileForm.enable();
    else this.profileForm.disable();
    this.accounting.getEditorDetail(editor.id).subscribe({
      next: (detail) => {
        if (this.profile()?.id === editor.id) this.work.set(detail);
      },
      error: () => this.workError.set(uiText('text_54ee514e681f')),
    });
  }
  saveProfile(): void {
    const editor = this.profile();
    if (!editor || !this.canManage() || this.profileForm.invalid || this.editingSaving()) return;
    this.editingSaving.set(true);
    const values = this.profileForm.getRawValue();
    this.service
      .update(editor.id, {
        ...values,
        displayName: `${values.firstName} ${values.lastName}`,
        role: this.roleFor(editor),
        isActive: editor.isActive,
        isCancelled: editor.isCancelled,
        isSupervisor: this.isSupervisor(editor),
        newPassword: null,
      })
      .pipe(finalize(() => this.editingSaving.set(false)))
      .subscribe({
        next: (updated) => {
          this.directory.update(updated);
          this.editors.update((items) =>
            items.map((item) => (item.id === updated.id ? updated : item)),
          );
          this.profile.set(updated);
        },
        error: (error) => this.error.set(this.message(error)),
      });
  }
  private readonly service = inject(EditorsService);

  readonly roleCodes = editorRoleCodes;
  readonly selectedRoleCode = computed(() => {
    const role = this.roles.find(role => role === this.roleFilter());
    return role ? this.roleCodes[role] : null;
  });
  readonly roles: EditorRole[] = [
    'ChiefEditor',
    'DeputyChiefEditor',
    'Editor',
    'KaEditor',
    'AssistantEditor',
  ];
  readonly roleNames: Record<EditorRole, { en: string; zh: string }> = {
    ChiefEditor: { en: 'Editor-in-Chief', get zh() { return uiText('text_46ea93c079a0'); } },
    DeputyChiefEditor: { get en() { return uiText('text_6d1bfef56829'); }, get zh() { return uiText('text_6fe421ad0d00'); } },
    Editor: { get en() { return uiText('text_927bf49553f3'); }, get zh() { return uiText('text_31fc1748acaa'); } },
    KaEditor: { get en() { return uiText('text_09e58653abaf'); }, get zh() { return uiText('text_8c640b62388c'); } },
    AssistantEditor: { get en() { return uiText('text_dabd55ca5eae'); }, get zh() { return uiText('text_aefab9826076'); } },
    SuperAdmin: { en: 'Supervisor', get zh() { return uiText('text_0e9a450f5823'); } },
  };
  readonly editors = signal<EditorListItem[]>([]);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly saving = signal(false);
  readonly editingSaving = signal(false);
  readonly resettingPassword = signal(false);
  readonly passwordResetFeedback = signal<{ success: boolean; text: string } | null>(null);
  readonly newPassword = this.fb.nonNullable.control('', [
    Validators.required, Validators.minLength(8), Validators.maxLength(1024), Validators.pattern(/\S/),
  ]);
  readonly createOpen = signal(false);
  readonly editingId = signal<number | null>(null);
  readonly editingEditor = computed(
    () => this.editors().find((e) => e.id === this.editingId()) ?? null,
  );
  readonly roleFilter = signal('');
  readonly statusFilter = signal('');
  readonly supervisorCount = computed(
    () => this.editors().filter((e) => this.isSupervisor(e) && e.isActive).length,
  );
  readonly filteredEditors = computed(() =>
    this.editors().filter(
      (e) =>
        (!this.roleFilter() || this.roleFor(e) === this.roleFilter()) &&
        (!this.statusFilter() || this.stateFor(e) === this.statusFilter()),
    ),
  );
  readonly createForm = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    lastName: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    chineseName: ['', Validators.maxLength(200)],
    email: ['', [Validators.required, Validators.email]],
    role: ['' as EditorRole | '', Validators.required],
    initialPassword: ['', [Validators.required, Validators.minLength(8)]],
    weChatAccount: ['', Validators.maxLength(200)],
    isSupervisor: [false],
  });
  readonly editForm = this.fb.nonNullable.group({
    role: ['' as EditorRole | '', Validators.required],
    accountStatus: ['active'],
    isSupervisor: [false],
  });
  ngOnInit(): void {
    this.route.queryParamMap.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(params => {
      const previous = this.requestedWorkEditor;
      const id = Number(params.get('workEditorId'));
      this.requestedWorkEditor = Number.isSafeInteger(id) && id > 0 ? id : null;
      if (previous && !this.requestedWorkEditor) this.profile.set(null);
      this.openRequestedWork();
    });
    this.service
      .list()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => { this.editors.set(items); this.openRequestedWork(); },
        error: () => this.error.set(uiText('text_864b880a8351')),
      });
  }
  private openRequestedWork(): void {
    const editor = this.editors().find(item => item.id === this.requestedWorkEditor);
    if (editor && this.profile()?.id !== editor.id) this.openProfile(editor);
  }
  closeProfile(): void {
    this.profile.set(null);
    if (this.requestedWorkEditor) void this.router.navigate([], {
      relativeTo: this.route, queryParams: {workEditorId:null}, queryParamsHandling:'merge',
    });
  }
  roleFor(e: EditorListItem): EditorRole {
    return e.editorialRole || e.role;
  }
  isSupervisor(e: EditorListItem): boolean {
    return e.isSupervisor ?? e.role === 'SuperAdmin';
  }
  stateFor(e: EditorListItem): string {
    return e.isCancelled ? 'cancelled' : e.isActive ? 'active' : 'blocked';
  }
  toggleCreate(): void {
    if (this.resettingPassword()) return;
    this.clearPasswordReset();
    this.error.set(null);
    this.editingId.set(null);
    this.createOpen.update((v) => !v);
    this.createForm.reset();
    if (this.supervisorCount() >= 2) this.createForm.controls.isSupervisor.disable();
    else this.createForm.controls.isSupervisor.enable();
  }
  create(): void {
    for (const key of ['firstName', 'lastName', 'chineseName', 'email', 'weChatAccount'] as const)
      this.createForm.controls[key].setValue(this.createForm.controls[key].value.trim());
    this.createForm.markAllAsTouched();
    if (this.createForm.invalid) {
      this.error.set(
        uiText('text_a39c32f64f56'),
      );
      return;
    }
    if (this.saving()) return;
    const v = this.createForm.getRawValue();
    this.saving.set(true);
    this.error.set(null);
    this.service
      .create({ ...v, role: v.role as EditorRole, displayName: `${v.firstName} ${v.lastName}` })
      .pipe(finalize(() => this.saving.set(false)))
      .subscribe({
        next: (e) => {
          this.editors.update((items) =>
            [...items, e].sort((a, b) => a.displayName.localeCompare(b.displayName)),
          );
          this.createOpen.set(false);
          this.createForm.reset();
        },
        error: (e) => this.error.set(this.message(e)),
      });
  }
  beginEdit(e: EditorListItem): void {
    if (!this.canManage() || this.resettingPassword()) return;
    this.clearPasswordReset();
    this.error.set(null);
    this.createOpen.set(false);
    this.editingId.set(e.id);
    this.editForm.reset({
      role: this.roleFor(e),
      accountStatus: this.stateFor(e),
      isSupervisor: this.isSupervisor(e),
    });
    if (this.supervisorCount() >= 2 && !this.isSupervisor(e))
      this.editForm.controls.isSupervisor.disable();
    else this.editForm.controls.isSupervisor.enable();
  }
  cancelEdit(): void {
    if (this.resettingPassword()) return;
    this.clearPasswordReset();
    this.editingId.set(null);
    this.editForm.reset();
    this.error.set(null);
  }
  saveEdit(e: EditorListItem): void {
    this.editForm.markAllAsTouched();
    if (this.editForm.invalid || this.editingSaving() || this.resettingPassword()) return;
    const v = this.editForm.getRawValue();
    this.editingSaving.set(true);
    this.error.set(null);
    this.service
      .update(e.id, {
        email: e.email,
        displayName: e.displayName,
        role: v.role as EditorRole,
        isActive: v.accountStatus === 'active',
        isCancelled: v.accountStatus === 'cancelled',
        isSupervisor: v.isSupervisor,
        newPassword: null,
      })
      .pipe(finalize(() => this.editingSaving.set(false)))
      .subscribe({
        next: (updated) => {
          this.directory.update(updated);
          this.editors.update((items) =>
            items.map((item) => (item.id === updated.id ? updated : item)),
          );
          this.cancelEdit();
        },
        error: (error) => this.error.set(this.message(error)),
      });
  }
  resetPassword(editor: EditorListItem): void {
    if (!this.canManage() || this.editingId() !== editor.id || this.newPassword.invalid ||
        this.resettingPassword() || this.editingSaving()) return;
    this.resettingPassword.set(true);
    this.passwordResetFeedback.set(null);
    this.service.resetPassword(editor.id, this.newPassword.value)
      .pipe(finalize(() => this.resettingPassword.set(false)))
      .subscribe({
        next: () => {
          this.newPassword.reset();
          this.passwordResetFeedback.set({ success: true, get text() { return uiText('text_eb38fd5e8fc7'); } });
        },
        error: () => this.passwordResetFeedback.set({
          success: false, get text() { return uiText('text_08d363923005'); },
        }),
      });
  }
  private clearPasswordReset(): void {
    this.newPassword.reset();
    this.passwordResetFeedback.set(null);
  }
  private message(error: HttpErrorResponse): string {
    if (error.status === 409)
      return uiText('text_7fb15a2a1217');
    if (error.status === 400) return uiText('text_7cff49e6ef83');
    return uiText('text_4548d3523e8f');
  }
}
