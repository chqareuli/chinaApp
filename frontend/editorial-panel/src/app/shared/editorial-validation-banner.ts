import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { serverUiText, uiText } from '../core/i18n/ui-text';
import { EntryValidationIssue } from '../core/models/entry-validation';

@Component({
  selector: 'app-editorial-validation-banner',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <section class="validation-banner" [class.blocked]="blocked()"
      [attr.role]="blocked() ? 'alert' : 'status'" aria-live="polite">
      <strong>{{ title() }}</strong>
      @if (message()) { <p>{{ message() }}</p> }
      @for (issue of issues(); track $index) {
        <p><span>{{ location(issue.path) }}:</span> {{ messageText(issue.message) }}</p>
      }
    </section>
  `,
  styles: `
    :host { display: block; margin: 12px 0; }
    .validation-banner { background: #FFF7E6; border: 1px solid #B45309;
      color: #1F2937; border-radius: 6px; padding: 12px 16px; }
    .validation-banner.blocked { background: #FEF2F2; border-color: #B91C1C; }
    strong { display: block; font-weight: 700; }
    p { margin: 6px 0 0; }
  `,
})
export class EditorialValidationBanner {
  readonly messageText = serverUiText;
  readonly title = input.required<string>();
  readonly blocked = input(false);
  readonly message = input<string | null>(null);
  readonly issues = input<EntryValidationIssue[]>([]);

  location(path: string): string {
    const fields: Record<string, string> = {
      entry: 'validation_location_entry', lemma: 'validation_location_headword',
      pinyins: 'validation_location_pinyin', pinyin: 'validation_location_pinyin',
      complexForms: 'validation_location_traditional', pos: 'validation_location_pos',
      definition: 'validation_location_definition', zh: 'validation_location_chinese',
      ka: 'validation_location_georgian',
    };
    return path.split('/').map(part => {
      if (fields[part]) return uiText(fields[part]);
      const match = /^(H|G|S|E|POS)(\d+)$/.exec(part);
      return match ? uiText('validation_location_' + match[1], { number: match[2] }) : part;
    }).join(' / ');
  }
}
