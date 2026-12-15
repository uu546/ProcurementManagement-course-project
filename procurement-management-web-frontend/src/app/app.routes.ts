import { Routes } from '@angular/router';
import { guestGuard, authGuard } from './core/auth/guards/auth.guard';

/** Маршруты приложения: публичная аутентификация и защищённая рабочая область. */
export const routes: Routes = [
  {
    path: 'sign-in',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/pages/sign-in-page/sign-in-page.component').then((m) => m.SignInPageComponent),
  },
  {
    path: 'sign-up',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./features/auth/pages/sign-up-page/sign-up-page.component').then((m) => m.SignUpPageComponent),
  },
  {
    path: 'overview',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/overview/pages/overview-page/overview-page.component').then((m) => m.OverviewPageComponent),
  },
  { path: '', pathMatch: 'full', redirectTo: 'overview' },
  { path: '**', redirectTo: 'overview' },
];
