import { uiText } from '../../../core/i18n/ui-text';
import { validationText } from '../../../core/i18n/entry-validation-messages';
import { Component, ChangeDetectionStrategy, inject, signal, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { PanelFontControl } from '../../../shared/panel-font-control';
import { editorRoleCodes } from '../../../core/models/auth.models';
import { EditorListItem, EditorAccountingDetail } from '../../../core/models/admin.models';
import { AuthService } from '../../../core/services/auth.service';
import { EditorsService } from '../../../core/services/editors.service';
import { AccountingService } from '../../../core/services/accounting.service';
@Component({
  selector: 'app-profile-page',
  imports: [ReactiveFormsModule, RouterLink, PanelFontControl],
  templateUrl: './profile-page.html',
  styleUrl: './profile-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProfilePage implements OnInit {
  readonly validationText = validationText;
  readonly uiText = uiText;

  private readonly auth = inject(AuthService);
  private readonly editors = inject(EditorsService);
  private readonly accounting = inject(AccountingService);
  private readonly fb = inject(FormBuilder);
  readonly editor = signal<EditorListItem | null>(null);
  readonly roleCodes = editorRoleCodes;
  readonly detail = signal<EditorAccountingDetail | null>(null);
  readonly loading = signal(true);
  readonly error = signal<string | null>(null);
  readonly profileSaving = signal(false);
  readonly passwordSaving = signal(false);
  readonly profileMessage = signal<string | null>(null);
  readonly profileError = signal<string | null>(null);
  readonly passwordMessage = signal<string | null>(null);
  readonly passwordError = signal<string | null>(null);
  readonly stages = [
    { key: 'NewEntry', get label() { return uiText('text_7133a5b745e8'); }, color: 'cge-gray' },
    { key: 'ZhReview', get label() { return uiText('text_9a5cdf1c4f93'); }, color: 'cge-red' },
    { key: 'KaReview', get label() { return uiText('text_977f1a9de1ca'); }, color: 'cge-blue' },
    { key: 'Ready', get label() { return uiText('text_65a74f18e134'); }, color: 'cge-green' },
    { key: 'Published', get label() { return uiText('text_ad90361e2179'); }, color: 'cge-neutral' },
    { key: 'Archived', get label() { return uiText('text_5a86d5e5dac6'); }, color: 'cge-archived' },
  ];
  readonly profileForm = this.fb.nonNullable.group({
    firstName: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    lastName: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]],
    chineseName: ['', Validators.maxLength(200)],
    email: ['', [Validators.required, Validators.email]],
    weChatAccount: ['', Validators.maxLength(200)],
  });
  readonly passwordForm = this.fb.nonNullable.group({
    currentPassword: ['', Validators.required],
    newPassword: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(1024)]],
    confirmPassword: ['', Validators.required],
  });
  ngOnInit(): void {
    this.editors.getMe().subscribe({
      next: (e) => {
        this.editor.set(e);
        this.profileForm.reset({
          firstName: e.firstName ?? e.displayName.split(' ')[0],
          lastName: e.lastName ?? e.displayName.split(' ').slice(1).join(' '),
          chineseName: e.chineseName ?? '',
          email: e.email,
          weChatAccount: e.weChatAccount ?? '',
        });
      },
      error: () => this.profileError.set(uiText('text_cc3cc33e8d5d')),
    });
    const id = this.auth.editor()?.id;
    if (!id) {
      this.loading.set(false);
      return;
    }
    this.accounting
      .getEditorDetail(id)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (d) => this.detail.set(d),
        error: () => this.error.set(uiText('text_207a38dca451')),
      });
  }
  count(kind: string, status: string): number {
    const d = this.detail();
    const values =
      kind === 'entries'
        ? d?.entriesByStatus
        : kind === 'main'
          ? d?.scoresByStatus.main
          : d?.scoresByStatus.additional;
    return values?.[status] ?? 0;
  }
  total(kind: string): number {
    if (kind !== 'entries') {
      const scores =
        kind === 'main'
          ? this.detail()?.scoresByStatus.main
          : this.detail()?.scoresByStatus.additional;
      return Object.entries(scores ?? {}).filter(([status]) => status !== 'Archived').reduce((sum, [,value]) => sum + value, 0);
    }
    return this.stages.reduce((sum, s) => sum + this.count(kind, s.key), 0);
  }
  workParams(kind: string, status?: string) {
    return { workEditorId: this.editor()?.id, scoreKind: kind, status: status ?? null };
  }
  saveProfile(): void {
    for (const key of ['firstName', 'lastName', 'chineseName', 'email', 'weChatAccount'] as const)
      this.profileForm.controls[key].setValue(this.profileForm.controls[key].value.trim());
    this.profileForm.markAllAsTouched();
    this.profileError.set(null);
    this.profileMessage.set(null);
    if (this.profileForm.invalid) {
      this.profileError.set(
        uiText('text_8ebbdeeacf40'),
      );
      return;
    }
    if (this.profileSaving()) return;
    const v = this.profileForm.getRawValue();
    this.profileSaving.set(true);
    this.editors
      .updateMe(`${v.firstName} ${v.lastName}`, v)
      .pipe(finalize(() => this.profileSaving.set(false)))
      .subscribe({
        next: (e) => {
          this.editor.set(e);
          this.auth.updateEditor({
            id: e.id,
            email: e.email,
            displayName: e.displayName,
            role: e.role,
          });
          this.profileForm.markAsPristine();
          this.profileMessage.set(uiText('text_e15b2f7d3609'));
        },
        error: (e) =>
          this.profileError.set(
            e.status === 409
              ? uiText('text_96d96ee72efe')
              : uiText('text_4137914b47ba'),
          ),
      });
  }
  changePassword(): void {
    this.passwordForm.markAllAsTouched();
    this.passwordError.set(null);
    this.passwordMessage.set(null);
    const v = this.passwordForm.getRawValue();
    if (this.passwordForm.invalid) {
      this.passwordError.set(
        uiText('text_f589ec6188a6'),
      );
      return;
    }
    if (v.newPassword !== v.confirmPassword) {
      this.passwordError.set(uiText('text_db1c327234a2'));
      return;
    }
    if (this.passwordSaving()) return;
    this.passwordSaving.set(true);
    this.editors
      .changeOwnPassword(v.currentPassword, v.newPassword)
      .pipe(finalize(() => this.passwordSaving.set(false)))
      .subscribe({
        next: () => {
          this.passwordForm.reset();
          this.passwordMessage.set(uiText('text_e15b2f7d3609'));
        },
        error: () =>
          this.passwordError.set(
            uiText('text_82e08cf3d992'),
          ),
      });
  }
}
