import { ChangeDetectionStrategy, Component } from '@angular/core';
import {
  availableSiteLanguages,
  setSiteLanguage,
  siteLanguage,
  SiteLanguage,
} from '../core/i18n/ui-text';
import languageSettings from '../../../public/i18n/languages.json';

@Component({
  selector: 'app-site-language-control',
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `@if (available().length > 1) {
    <select
      [attr.aria-label]="settings.label[selected()]"
      [value]="selected()"
      (change)="change($any($event.target).value)"
    >
      @for (language of settings.languages; track language.code) {
        @if (available().includes($any(language.code))) {
          <option [value]="language.code" [selected]="language.code === selected()">
            {{ language.label }}
          </option>
        }
      }
    </select>
  }`,
  styles: [
    'select{font:inherit;padding:6px 10px;border:1px solid #cadbd7;border-radius:6px;background:white;color:inherit}',
  ],
})
export class SiteLanguageControl {
  readonly settings = languageSettings;
  readonly available = availableSiteLanguages;
  readonly selected = siteLanguage;
  change(language: SiteLanguage): void {
    setSiteLanguage(language);
  }
}
