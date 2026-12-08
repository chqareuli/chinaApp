import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { SiteLanguageControl } from '../../shared/site-language-control';
import { throwError } from 'rxjs';
import admin from '../../../../public/i18n/admin.json';
import site from '../../../../public/i18n/site.ka.json';
import protectedLabels from '../../../../public/i18n/dictionary-labels.json';
import server from '../../../../public/i18n/server-source.json';
import { editorRoleLabels } from '../models/auth.models';
import {
  availableSiteLanguages,
  loadUiCatalogues,
  serverUiText,
  setSiteLanguage,
  siteLanguage,
  uiText,
} from './ui-text';
import { uiErrorInterceptor } from './ui-error.interceptor';

type Catalogue = Record<string, string>;
const keyFor = (source: Catalogue, value: string) =>
  Object.keys(source).find((key) => source[key] === value)!;
let files: Record<string, unknown>;
const originalHash = location.hash;

beforeEach(async () => {
  location.hash = '#/adminpanel';
  localStorage.clear();
  siteLanguage.set('ka');
  files = {
    'admin.json': { ...admin },
    'site.ka.json': { ...site },
    'site.en.json': {},
    'site.zh.json': {},
  };
  vi.stubGlobal(
    'fetch',
    vi.fn(async (url: URL) => ({
      ok: true,
      json: async () => files[url.pathname.split('/').pop()!],
    })),
  );
  await loadUiCatalogues();
});
afterEach(() => {
  TestBed.resetTestingModule();
  vi.unstubAllGlobals();
  location.hash = originalHash;
  localStorage.clear();
});

it('reads changed JSON at startup, including eagerly imported role labels', async () => {
  const roleKey = keyFor(admin, 'მთავარი რედაქტორი');
  (files['admin.json'] as Catalogue)[roleKey] = 'Chief Editor · 主编';
  await loadUiCatalogues();
  expect(uiText(roleKey)).toBe('Chief Editor · 主编');
  expect(editorRoleLabels.ChiefEditor).toBe('Chief Editor · 主编');
});

it('preserves the original UI when a translation is empty or a JSON file is invalid', async () => {
  const key = Object.keys(admin)[0] as keyof typeof admin;
  files['admin.json'] = { [key]: '' };
  await loadUiCatalogues();
  expect(uiText(key)).toBe(admin[key]);
  files['admin.json'] = { [key]: 42 };
  await loadUiCatalogues();
  expect(uiText(key)).toBe(admin[key]);
});

it('rejects translations that remove or rename interpolation parameters', async () => {
  const key = Object.keys(admin).find((k) => admin[k as keyof typeof admin].includes('{p0}'))!;
  (files['admin.json'] as Catalogue)[key] = 'Missing the parameter';
  await loadUiCatalogues();
  expect(uiText(key, { p0: '学习 $& <b>test</b>' })).toContain('学习 $& <b>test</b>');
});

it('changes the public language independently of the bilingual admin catalogue', async () => {
  const key = Object.keys(site)[0] as keyof typeof site;
  files['site.en.json'] = { [key]: 'English interface' };
  files['site.zh.json'] = { [key]: '中文界面' };
  await loadUiCatalogues();
  location.hash = '#/';
  setSiteLanguage('en');
  expect(uiText(key)).toBe('English interface');
  expect(localStorage.getItem('chinese.site-language')).toBe('en');
  setSiteLanguage('zh');
  expect(uiText(key)).toBe('中文界面');
  expect(availableSiteLanguages()).toEqual(['ka', 'en', 'zh']);
  location.hash = '#/adminpanel';
  expect(uiText(key)).not.toBe('中文界面');
});

it('falls back to Georgian for untranslated public strings', () => {
  location.hash = '#/';
  setSiteLanguage('en');
  const key = Object.keys(site)[0] as keyof typeof site;
  expect(uiText(key)).toBe(site[key]);
});

it('keeps the language selector selected correctly after navigating to a new page', async () => {
  const key = Object.keys(site)[0];
  files['site.zh.json'] = { [key]: '中文界面' };
  await loadUiCatalogues();
  location.hash = '#/word/17';
  setSiteLanguage('zh');
  const fixture = TestBed.createComponent(SiteLanguageControl);
  fixture.detectChanges();
  expect(fixture.nativeElement.querySelector('select').value).toBe('zh');
});

it('keeps dictionary reference labels separate from UI translation overrides', async () => {
  const key = Object.keys(protectedLabels)[0] as keyof typeof protectedLabels;
  (files['admin.json'] as Catalogue)[key] = 'Do not translate dictionary content';
  await loadUiCatalogues();
  expect(uiText(key)).toBe(protectedLabels[key]);
});

it('translates known server messages and retains their parameters and unknown content', async () => {
  const key = keyFor(server, 'At most {maximum} values are allowed.');
  (files['admin.json'] as Catalogue)[key] = 'Maximum {maximum} · 最多 {maximum}';
  await loadUiCatalogues();
  expect(serverUiText('At most 6 values are allowed.')).toBe('Maximum 6 · 最多 6');
  expect(serverUiText('ქართული სტატიის უცვლელი შიგთავსი 学习')).toBe(
    'ქართული სტატიის უცვლელი შიგთავსი 学习',
  );
});

it('keeps the interface available if JSON downloads fail', async () => {
  vi.stubGlobal(
    'fetch',
    vi.fn(async () => {
      throw new Error('offline');
    }),
  );
  await expect(loadUiCatalogues()).resolves.toBeUndefined();
  const key = Object.keys(admin)[0] as keyof typeof admin;
  expect(uiText(key)).toBe(admin[key]);
});

it('localizes only error text and preserves HTTP status and validation field identifiers', async () => {
  const key = keyFor(server, 'Name must contain 1–200 characters.');
  (files['admin.json'] as Catalogue)[key] = 'Name · 名称';
  await loadUiCatalogues();
  const response = new HttpErrorResponse({
    status: 400,
    url: '/api/editors',
    error: {
      message: 'Name must contain 1–200 characters.',
      errors: { firstName: ['Name must contain 1–200 characters.'] },
      entryId: 42,
    },
  });
  let actual: HttpErrorResponse | undefined;
  uiErrorInterceptor({} as any, () => throwError(() => response)).subscribe({
    error: (error) => {
      actual = error;
    },
  });
  expect(actual?.status).toBe(400);
  expect(actual?.error).toEqual({
    message: 'Name · 名称',
    errors: { firstName: ['Name · 名称'] },
    entryId: 42,
  });
});
