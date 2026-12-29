import { uiText } from '../core/i18n/ui-text';
import { EntrySearchHighlight, highlightRuns } from './entry-search-highlight';
import { abbreviationRuns } from './editorial-abbreviations';
import { Component, ChangeDetectionStrategy, computed, input, signal, inject } from '@angular/core';
import { RouterLink } from '@angular/router';

type Reference = {
  placement: string;
  textField?: string | null;
  textOffset?: number | null;
  displayText: string | null;
  targetEntryId: number | null;
  targets?: { displayText: string; textOffset: number; targetEntryId: number | null; targetSegmentId?: number | null }[];
};
type Marker = {
  category?: string;
  textField?: string | null;
  textOffset?: number | null;
  displayText?: string | null;
};
type Annotation = Marker & {
  placement: string;
  targetEntryId: number | null;
  targetSegmentId?: number | null;
  italic: boolean;
};
/** Round brackets still open at the end of the text; a stray closing bracket does not count. */
const openBrackets = (text: string): number =>
  [...text].reduce((open, c) => ('(（'.includes(c) ? open + 1 : ')）'.includes(c) ? Math.max(0, open - 1) : open), 0);

export type InlineEntryImage = {
  offset: number;
  url: string;
  alt: string;
  label?: string;
  id?: number;
  text?: string;
};
@Component({
  selector: 'app-inline-entry-text',
  imports: [RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `@for (part of parts(); track $index) {
      @if (part.image) {
        <span class="inline-image" contenteditable="false"
          [class.image-space-before]="imageNeedsSpace(part.image, false)"
          [class.image-space-after]="imageNeedsSpace(part.image, true)"
          ><button
            [attr.data-image-url]="part.image.url"
            [attr.data-image-alt]="part.image.alt"
            class="image-thumbnail"
            [class.image-reference]="!part.image.text"
            type="button"
            aria-haspopup="dialog"
            [title]="part.image.alt"
            [attr.aria-label]="uiText('text_130edddcbde3') + part.image.alt"
            (click)="expandedImage.set(part.image); viewer.showModal()"
          >
            @if (part.text) {
              <span class="image-source-text">{{ part.text }}</span>
            } @else if (part.image.label) {
              <span>{{ part.image.label }}</span>
            }
            <svg
              width="19"
              height="19"
              viewBox="0 0 24 24"
              fill="none"
              stroke="currentColor"
              stroke-width="1.8"
              aria-hidden="true"
            >
              <rect x="3" y="3" width="18" height="18" rx="3" />
              <circle cx="8" cy="8" r="1.5" />
              <path d="m3 17 5-5 4 4 4-5 5 6" />
            </svg>
          </button>
          @if (removable() && part.image.id) {
            <button
              type="button"
              class="image-remove"
              [attr.data-media-remove]="part.image.id"
              [attr.aria-label]="uiText('text_e840095613f6') + part.image.alt"
            >
              ×
            </button>
          }
        </span>
      } @else if (part.target) {
        <a [class.diamond-symbol]="part.diamond" [class.reference-start]="part.referenceStart" [class.reference-end]="part.referenceEnd" [class.reference-space-before]="part.referenceSpaceBefore" [class.reference-space-after]="part.referenceSpaceAfter" [routerLink]="[route(), part.target]" [fragment]="route() === '/adminpanel/entries' && part.segment ? 'segment-' + part.segment : undefined">
          @if (part.highlighted) {
            <mark>{{ part.text }}</mark>
          } @else {
            <ng-container>{{ part.text }}</ng-container>
          }
        </a>
      } @else if (part.italic) {
        <em [class.diamond-symbol]="part.diamond" [class.reference-start]="part.referenceStart" [class.reference-end]="part.referenceEnd" [class.reference-space-before]="part.referenceSpaceBefore" [class.reference-space-after]="part.referenceSpaceAfter" [class.inline-domain]="part.category === 'Domain'" [class.inline-style]="part.category === 'Style'">
          @if (part.highlighted) {
            <mark>{{ part.text }}</mark>
          } @else {
            <ng-container>{{ part.text }}</ng-container>
          }
        </em>
      } @else {
        <span [class.diamond-symbol]="part.diamond" [class.reference-start]="part.referenceStart" [class.reference-end]="part.referenceEnd" [class.reference-space-before]="part.referenceSpaceBefore" [class.reference-space-after]="part.referenceSpaceAfter" [class.inline-reference-label]="part.referenceText" [class.definition-number]="part.numbered" [class.definition-number-break]="part.breakBefore">
          @if (part.highlighted) {
            <mark>{{ part.text }}</mark>
          } @else {
            <ng-container>{{ part.text }}</ng-container>
          }
        </span>
      }
    }
    <dialog
      #viewer
      class="image-viewer"
      [attr.aria-label]="uiText('text_b65b79fadccd')"
      (click)="$event.target === viewer && viewer.close()"
      (close)="expandedImage.set(null)"
    >
      @if (expandedImage(); as image) {
        <button
          class="image-close"
          type="button"
          autofocus
          [attr.aria-label]="uiText('text_1491f1d7cbc5')"
          (click)="viewer.close()"
        >
          ×
        </button>
        <img [src]="image.url" [alt]="image.alt" />
      }
    </dialog>`,
  styles: [
    '.image-reference{font-style:italic;font-weight:400}.image-reference::before{content:"(იხ. სურ."}.image-reference::after{content:")"}',
    '.reference-start::before{content:"("}.reference-end::after{content:")"}.reference-space-before{margin-left:.25em}.reference-space-after{margin-right:.25em}',
    ':host{white-space:pre-wrap}a{color:#286fac;text-decoration:none;font-weight:700}a:hover,a:focus-visible,.image-thumbnail:hover,.image-thumbnail:focus-visible{text-decoration:underline}em{font-style:italic;font-weight:400;color:#5a6373}.inline-reference-label{color:#286fac;font-weight:700}.definition-number-break::before{content:"\\a";white-space:pre}em.inline-domain{font-style:normal;color:#6495ed}em.inline-style{font-style:normal;color:#8a2be2}.definition-number{color:#5b59eb;font-style:normal;font-weight:500}.image-thumbnail{display:inline-flex;vertical-align:middle;align-items:center;justify-content:center;padding:2px;margin:0;border:0;border-radius:4px;background:transparent;color:#3685b5;cursor:zoom-in;line-height:inherit;gap:4px;font:inherit;text-decoration:none}.inline-image{display:inline-flex;align-items:center}.image-space-before{margin-left:.25em}.image-space-after{margin-right:.25em}.image-remove{border:0;background:transparent;color:#a24b4b;cursor:pointer;padding:0 3px;font-size:16px}.image-thumbnail:hover{border-color:#86bde9;box-shadow:0 2px 8px #00000015}.image-thumbnail img{display:block;width:auto;height:auto;max-width:min(160px,100%);max-height:120px;object-fit:contain}.image-viewer{padding:40px 16px 16px;border:0;border-radius:14px;max-width:94vw;max-height:94vh;background:#fff;box-shadow:0 12px 50px #0004}.image-viewer::backdrop{background:#14202bc4}.image-viewer img{display:block;max-width:88vw;max-height:80vh;object-fit:contain}.image-close{position:absolute;top:5px;right:8px;border:0;background:transparent;font-size:28px;cursor:pointer;line-height:1}',
    'span.diamond-symbol,em.diamond-symbol,a.diamond-symbol,.diamond-symbol mark{color:#7A8494}',
  ],
})
export class InlineEntryText {
  readonly uiText = uiText;

  imageNeedsSpace(image: InlineEntryImage, after: boolean): boolean {
    const offset = image.offset + (after ? image.text?.length ?? 0 : -1);
    const character = this.body()[offset];
    return !!character && !/\s/u.test(character);
  }
  readonly searchHighlight = inject(EntrySearchHighlight);
  readonly expandedImage = signal<{ url: string; alt: string; label?: string; id?: number } | null>(
    null,
  );
  readonly removable = input(false);
  readonly body = input('');
  readonly references = input<Reference[]>([]);
  readonly markers = input<Marker[]>([]);
  readonly images = input<InlineEntryImage[]>([]);
  readonly field = input('definition');
  readonly route = input('/word');
  readonly parts = computed(() => {
    const body = this.body();
    const annotations = [
      ...this.references().flatMap<Annotation>((item) =>
        item.targets?.length
          ? item.targets.map((target) => ({
              ...item,
              displayText: target.displayText,
              textOffset: (item.textOffset ?? 0) + target.textOffset,
              targetEntryId: target.targetEntryId,
              targetSegmentId: target.targetSegmentId,
              italic: false,
            }))
          : [{ ...item, targetSegmentId: null, italic: false }],
      ),
      ...this.markers().map((item) => ({
        ...item,
        placement: 'Inline',
        targetEntryId: null,
        targetSegmentId: null,
        italic: true,
        category: item.category,
      })),
    ];
    const imageLinks = this.images().filter(
      (image) => image.text && body.slice(image.offset, image.offset + image.text.length) === image.text,
    );
    const matches = annotations
      .flatMap((reference) => {
        if (
          reference.placement !== 'Inline' ||
          reference.textField !== this.field() ||
          !reference.displayText ||
          (!reference.targetEntryId && !reference.italic)
        )
          return [];
        let offset = reference.textOffset ?? -1;
        if (body.slice(offset, offset + reference.displayText.length) !== reference.displayText) {
          offset = body.indexOf(reference.displayText);
          if (offset < 0 || body.indexOf(reference.displayText, offset + 1) >= 0) return [];
        }
        return [
          {
            offset,
            text: reference.displayText,
            target: reference.targetEntryId,
            segment: reference.targetSegmentId,
            italic: reference.italic,
            category: reference.category,
          },
        ];
      })
      .filter((match) =>
        !imageLinks.some((image) =>
          match.offset < image.offset + image.text!.length &&
          image.offset < match.offset + match.text.length,
        ),
      )
      .concat(imageLinks.map((image) => ({
        offset: image.offset, text: image.text!, target: null, segment: null, italic: false, category: undefined, image,
      })))
      .sort((a, b) => a.offset - b.offset);
    const parts: {
      text: string;
      target: number | null;
      segment?: number | null;
      italic?: boolean;
      category?: string;
      numbered?: boolean;
      diamond?: boolean;
      breakBefore?: boolean;
      referenceText?: boolean;
      referenceStart?: boolean;
      referenceEnd?: boolean;
      referenceSpaceBefore?: boolean;
      referenceSpaceAfter?: boolean;
      image?: InlineEntryImage;
    }[] = [];
    let cursor = 0;
    for (const match of matches) {
      if (match.offset < cursor) continue;
      parts.push({ text: body.slice(cursor, match.offset), target: null }, match);
      cursor = match.offset + match.text.length;
    }
    parts.push({ text: body.slice(cursor), target: null });
    // Split text runs at image positions without changing the saved text or losing formatting.
    const images = this.images()
      .filter((i) => !imageLinks.includes(i) && Number.isInteger(i.offset) && i.offset >= 0 && i.offset <= body.length)
      .sort((a, b) => a.offset - b.offset);
    const result: typeof parts = [];
    let position = 0;
    let imageIndex = 0;
    for (const part of parts) {
      let local = 0;
      while (
        imageIndex < images.length &&
        images[imageIndex].offset <= position + part.text.length
      ) {
        const image = images[imageIndex++];
        const split = Math.max(local, image.offset - position);
        if (split > local) result.push({ ...part, text: part.text.slice(local, split) });
        result.push({ text: '', target: null, image });
        local = split;
      }
      if (local < part.text.length) result.push({ ...part, text: part.text.slice(local) });
      position += part.text.length;
    }
    // Color labels with their links, while only targets are clickable (underlined on hover and focus).
    const referenceRanges = this.references().flatMap(reference => {
      if (reference.placement !== 'Inline' || reference.textField !== this.field() || !reference.displayText) return [];
      let start = reference.textOffset ?? -1;
      if (body.slice(start, start + reference.displayText.length) !== reference.displayText) {
        start = body.indexOf(reference.displayText);
        if (start < 0 || body.indexOf(reference.displayText, start + 1) >= 0) return [];
      }
      const end = start + reference.displayText.length;
      const token = reference.displayText.trim();
      // A link inside a wider bracket, (ფოტო. იხ. სურ. X), needs no brackets of its own.
      const opening = /^[（(]/u.test(token) || openBrackets(body.slice(0, start)) > 0;
      const closing = /[）)]$/u.test(token) || /^\s*[）)]/u.test(body.slice(end)) ||
        (openBrackets(body.slice(0, end)) > 0 && /[）)]/u.test(body.slice(end)));
      return [{start, end, opening, closing}];
    });
    const formatted: typeof parts = [];
    let sourceOffset = 0;
    for (const part of result) {
      if (part.image) { formatted.push(part); sourceOffset += part.text.length; continue; }
      const end = sourceOffset + part.text.length;
      const cuts = [...new Set([sourceOffset, end, ...referenceRanges.flatMap(r => [r.start, r.end]).filter(p => p > sourceOffset && p < end)])].sort((a,b) => a-b);
      for (let i = 0; i < cuts.length - 1; i++) formatted.push({...part,
        text: part.text.slice(cuts[i]-sourceOffset, cuts[i+1]-sourceOffset),
        referenceText: referenceRanges.some(r => cuts[i] >= r.start && cuts[i+1] <= r.end),
        referenceStart: referenceRanges.some(r => !r.opening && cuts[i] === r.start),
        referenceEnd: referenceRanges.some(r => !r.closing && cuts[i+1] === r.end),
        referenceSpaceBefore: referenceRanges.some(r => !r.opening && cuts[i] === r.start && !/\s/u.test(body[r.start-1] || '')),
        referenceSpaceAfter: referenceRanges.some(r => !r.closing && cuts[i+1] === r.end && !/\s/u.test(body[r.end] || ''))});
      sourceOffset = end;
    }
    if (this.field() === 'zh') return highlightRuns(formatted, this.searchHighlight.query());

    const numbered = abbreviationRuns(formatted).flatMap((part) => part.image || part.target || part.italic ? [part] : part.text
      .split(/([①-⑳])/u).filter(Boolean).map(text => ({...part, text, numbered: /^[①-⑳]$/u.test(text)})));
    let offset = 0;
    const decorated = numbered.map(part => {
      const breakBefore = !!part.numbered && offset > 0 && body[offset - 1] !== '\n';
      offset += part.text.length;
      return {...part, breakBefore};
    }).flatMap(part => {
      if (part.image || !part.text.includes('◊')) return [part];
      const chunks = part.text.split(/(◊)/u).filter(Boolean);
      return chunks.map((text, index) => ({...part, text, diamond: text === '◊',
        referenceStart: index === 0 && part.referenceStart,
        referenceEnd: index === chunks.length - 1 && part.referenceEnd,
        referenceSpaceBefore: index === 0 && part.referenceSpaceBefore,
        referenceSpaceAfter: index === chunks.length - 1 && part.referenceSpaceAfter}));
    });
    return highlightRuns(decorated, this.searchHighlight.query());
  });
}
