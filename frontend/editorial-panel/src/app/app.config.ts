import { registerLocaleData } from '@angular/common';
import localeKa from '@angular/common/locales/ka';
import localeZh from '@angular/common/locales/zh';
import {
  ApplicationConfig,
  LOCALE_ID,
  provideBrowserGlobalErrorListeners,
  provideAppInitializer,
} from '@angular/core';
import { loadUiCatalogues } from './core/i18n/ui-text';
import { uiErrorInterceptor } from './core/i18n/ui-error.interceptor';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter, withHashLocation } from '@angular/router';

import { API_BASE_URL } from './core/config/api.config';
import { authInterceptor } from './core/interceptors/auth.interceptor';
import { routes } from './app.routes';

registerLocaleData(localeKa);
registerLocaleData(localeZh);

export const appConfig: ApplicationConfig = {
  providers: [
    provideAppInitializer(loadUiCatalogues),
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(withInterceptors([authInterceptor, uiErrorInterceptor])),
    provideRouter(routes, withHashLocation()),
    { provide: API_BASE_URL, useValue: '/api' },
    { provide: LOCALE_ID, useValue: 'ka-GE' },
  ],
};
