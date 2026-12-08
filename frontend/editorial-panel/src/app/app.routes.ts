import { uiText } from './core/i18n/ui-text';
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { entryCreatorGuard } from './core/guards/entry-creator.guard';
import { guestGuard } from './core/guards/guest.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    loadComponent: () =>
      import('./features/public-dictionary/public-dictionary-page/public-dictionary-page').then(
        (m) => m.PublicDictionaryPage,
      ),
    title: () => uiText('text_97a9d3ebf024'),
  },
  {
    path: 'word/:id',
    loadComponent: () =>
      import('./features/public-dictionary/public-dictionary-entry-page/public-dictionary-entry-page').then(
        (m) => m.PublicDictionaryEntryPage,
      ),
    title: () => uiText('text_164f264296e2'),
  },
  {
    path: 'adminpanel',
    pathMatch: 'full',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login-page/login-page').then((m) => m.LoginPage),
    title: () => uiText('text_d70df5dc34a0'),
  },
  {
    path: 'adminpanel',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/app-shell/app-shell').then((m) => m.AppShell),
    children: [
      {
        path: 'media',
        loadComponent: () => import('./features/media/media-library').then((m) => m.MediaLibrary),
        title: () => uiText('text_a039f6795438'),
      },
      {
        path: 'dashboard',
        data: { home: true },
        loadComponent: () =>
          import('./features/entries/entries-list-page/entries-list-page').then(
            (m) => m.EntriesListPage,
          ),
        title: () => uiText('text_a8143b3bbc4b'),
      },
      {
        path: 'entries',
        pathMatch: 'full',
        loadComponent: () =>
          import('./features/entries/entries-list-page/entries-list-page').then(
            (m) => m.EntriesListPage,
          ),
        title: () => uiText('text_247ba9ea3d6f'),
      },
      {
        path: 'entries/new',
        data: { newEntry: true },
        canActivate: [entryCreatorGuard],
        loadComponent: () =>
          import('./features/entries/entry-detail-page/entry-detail-page').then(
            (m) => m.EntryDetailPage,
          ),
        title: () => uiText('text_22fd9eeacc61'),
      },
      {
        path: 'entries/:id',
        loadComponent: () =>
          import('./features/entries/entry-detail-page/entry-detail-page').then(
            (m) => m.EntryDetailPage,
          ),
        title: () => uiText('text_3e61e3c41a9a'),
      },
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/notifications-page/notifications-page').then(
            (m) => m.NotificationsPage,
          ),
        title: () => uiText('text_85b8fde7fc33'),
      },
      {
        path: 'messages',
        loadComponent: () =>
          import('./features/messages/messages-page/messages-page').then((m) => m.MessagesPage),
        title: () => uiText('text_2d7ad172c59a'),
      },
      {
        path: 'accounting',
        loadComponent: () =>
          import('./features/accounting/accounting-page/accounting-page').then(
            (m) => m.AccountingPage,
          ),
        title: () => uiText('text_9b1caf5ae1e9'),
      },
      {
        path: 'profile',
        loadComponent: () =>
          import('./features/profile/profile-page/profile-page').then((m) => m.ProfilePage),
        title: () => uiText('text_aab761035ed9'),
      },
      {
        path: 'users',

        loadComponent: () =>
          import('./features/users/users-page/users-page').then((m) => m.UsersPage),
        title: () => uiText('text_b0c897d35d36'),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
