import { uiText } from '../core/i18n/ui-text';
import { ChangeDetectionStrategy, Component, Injectable, inject, signal } from '@angular/core';
@Injectable({ providedIn: 'root' })
export class PanelAppearance {

  readonly fontSize = signal(18.75);
  resize(delta: number): void {
    this.fontSize.update((size) => Math.min(22, Math.max(12, size + delta)));
  }
}
@Component({
  selector: 'app-panel-font-control',
  template: `<aside [attr.aria-label]="uiText('text_f2b347a7d4b9')">
    <span> {{ uiText('text_f2b347a7d4b9') }} </span
    ><button
      class="btn btn-ghost"
      type="button"
      [attr.aria-label]="uiText('text_734f15ed3632')"
      (click)="appearance.resize(1)"
      [disabled]="appearance.fontSize() >= 22"
    >
      +</button
    ><button
      class="btn btn-ghost"
      type="button"
      [attr.aria-label]="uiText('text_d3d9e734aad7')"
      (click)="appearance.resize(-1)"
      [disabled]="appearance.fontSize() <= 12"
    >
      −
    </button>
  </aside>`,
  styles: [
    'aside{display:flex;flex-direction:column;align-items:center;gap:5px}span{writing-mode:vertical-rl;font-size:12px;color:var(--muted-foreground)}',
  ],
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class PanelFontControl {
  readonly uiText = uiText;
  readonly appearance = inject(PanelAppearance);
}
