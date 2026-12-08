import { computed, signal } from '@angular/core';
import defaultAdmin from '../../../../public/i18n/admin.json';
import defaultSite from '../../../../public/i18n/site.ka.json';
import dictionaryLabels from '../../../../public/i18n/dictionary-labels.json';
import serverSources from '../../../../public/i18n/server-source.json';

export type SiteLanguage = 'ka' | 'en' | 'zh';
type Catalogue = Record<string, string>;
const catalogues: Record<string, Catalogue> = {
  admin: defaultAdmin,
  ka: defaultSite,
  en: {},
  zh: {},
};
const revision = signal(0);
export const siteLanguage = signal<SiteLanguage>('ka');
export const siteLanguages: readonly SiteLanguage[] = ['ka', 'en', 'zh'];
export const availableSiteLanguages = computed(() => {
  revision();
  return siteLanguages.filter(
    (language) =>
      language === 'ka' || Object.values(catalogues[language]).some((value) => value.trim()),
  );
});

function isAdmin(): boolean {
  return typeof location === 'undefined' || location.hash.startsWith('#/adminpanel');
}

/** Plain text only: translations never become HTML or dictionary article content. */
export function uiText(key: string, params: Record<string, unknown> = {}): string {
  revision();
  if (Object.hasOwn(dictionaryLabels, key))
    return dictionaryLabels[key as keyof typeof dictionaryLabels];
  const language = isAdmin() ? 'admin' : siteLanguage();
  const value =
    catalogues[language]?.[key] ||
    (isAdmin()
      ? defaultAdmin[key as keyof typeof defaultAdmin]
      : defaultSite[key as keyof typeof defaultSite]) ||
    defaultAdmin[key as keyof typeof defaultAdmin] ||
    defaultSite[key as keyof typeof defaultSite] ||
    key;
  return value.replace(/\{([^{}]+)\}/g, (match, name: string) =>
    Object.hasOwn(params, name) ? String(params[name] ?? '') : match,
  );
}

const escaped = (text: string) => text.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
const serverPatterns = Object.entries(serverSources).map(([key, source]) => {
  const names: string[] = [];
  let position = 0,
    pattern = '^';
  for (const match of source.matchAll(/\{([^{}]+)\}/g)) {
    pattern += escaped(source.slice(position, match.index)) + '(.+?)';
    names.push(match[1]);
    position = match.index! + match[0].length;
  }
  return {
    key,
    source,
    names,
    pattern: new RegExp(pattern + escaped(source.slice(position)) + '$', 's'),
  };
});

/** Only known server UI messages, never arbitrary article/comment strings. */
export function serverUiText(value: string): string {
  for (const item of serverPatterns) {
    if (!item.names.length && value === item.source) return uiText(item.key);
    if (item.names.length) {
      const match = item.pattern.exec(value);
      if (match)
        return uiText(
          item.key,
          Object.fromEntries(item.names.map((name, i) => [name, match[i + 1]])),
        );
    }
  }
  return value;
}

export function setSiteLanguage(language: SiteLanguage): void {
  if (!siteLanguages.includes(language)) return;
  siteLanguage.set(language);
  try {
    localStorage.setItem('chinese.site-language', language);
  } catch {
    /* Storage is optional. */
  }
  if (!isAdmin() && typeof document !== 'undefined') document.documentElement.lang = language;
  if (!isAdmin() && typeof document !== 'undefined') {
    document.title = uiText(
      location.hash.startsWith('#/word/') ? 'text_164f264296e2' : 'text_97a9d3ebf024',
    );
  }
}

function validCatalogue(value: unknown): value is Catalogue {
  return (
    !!value &&
    typeof value === 'object' &&
    !Array.isArray(value) &&
    Object.values(value).every((item) => typeof item === 'string')
  );
}

function checkedCatalogue(content: Catalogue, language: string): Catalogue {
  const source: Catalogue = language === 'admin' ? defaultAdmin : defaultSite;
  const tokens = (value: string) =>
    [...new Set([...value.matchAll(/\{([^{}]+)\}/g)].map((m) => m[1]))].sort().join('|');
  return Object.fromEntries(
    Object.entries(content).filter(
      ([key, value]) =>
        Object.hasOwn(source, key) && (!value || tokens(value) === tokens(source[key])),
    ),
  );
}

/** Read deployment-editable JSON before route components are created; retain bundled fallbacks offline. */
export async function loadUiCatalogues(): Promise<void> {
  try {
    const saved = localStorage.getItem('chinese.site-language');
    if (siteLanguages.includes(saved as SiteLanguage)) siteLanguage.set(saved as SiteLanguage);
  } catch {
    /* Storage may be unavailable. */
  }
  await Promise.all(
    Object.entries({
      admin: 'admin.json',
      ka: 'site.ka.json',
      en: 'site.en.json',
      zh: 'site.zh.json',
    }).map(async ([language, file]) => {
      try {
        const response = await fetch(new URL('i18n/' + file, document.baseURI), {
          cache: 'no-cache',
          signal: AbortSignal.timeout(5000),
        });
        if (!response.ok) return;
        const content: unknown = await response.json();
        if (validCatalogue(content)) catalogues[language] = checkedCatalogue(content, language);
      } catch {
        /* An unavailable or invalid translation must not stop the site. */
      }
    }),
  );
  revision.update((value) => value + 1);
  if (!availableSiteLanguages().includes(siteLanguage())) siteLanguage.set('ka');
  if (typeof document !== 'undefined')
    document.documentElement.lang = isAdmin() ? 'en' : siteLanguage();
}
