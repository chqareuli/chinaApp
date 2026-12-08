import { uiText } from '../../core/i18n/ui-text';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

interface StatusMeta {
  label: string;
  cssClass: string;
}

const fallback: StatusMeta = { get label() { return uiText('text_be790d2ba128'); }, cssClass: 'status-unknown' };
const statuses: Record<string, StatusMeta> = {
  newentry: { get label() { return uiText('text_7133a5b745e8'); }, cssClass: 'status-new' },
  zhreview: { get label() { return uiText('text_9a5cdf1c4f93'); }, cssClass: 'status-zh' },
  kareview: { get label() { return uiText('text_5aa99b331675'); }, cssClass: 'status-ka' },
  ready: { get label() { return uiText('text_65a74f18e134'); }, cssClass: 'status-ready' },
  published: { get label() { return uiText('text_ad90361e2179'); }, cssClass: 'status-published' },
  archived: { get label() { return uiText('text_5a86d5e5dac6'); }, cssClass: 'status-archived' },
};

export function getStatusMeta(status: string): StatusMeta {
  const key = status.replaceAll('_', '').toLowerCase();
  return statuses[key] ?? { ...fallback, label: status || fallback.label };
}

@Component({
  selector: 'app-status-badge',
  template: `
    <span class="status-badge" [class]="'status-badge ' + meta().cssClass">
      <span class="status-dot" aria-hidden="true"></span>
      {{ meta().label }}
    </span>
  `,
  styleUrl: './status-badge.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class StatusBadge {
  readonly status = input.required<string>();
  readonly meta = computed(() => getStatusMeta(this.status()));
}
