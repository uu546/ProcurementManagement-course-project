import { Routes } from '@angular/router';
import { guestGuard, authGuard, roleGuard } from './core/auth/guards/auth.guard';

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
  {
    path: 'products',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/catalog/pages/product-list-page/product-list-page.component').then(
        (m) => m.ProductListPageComponent,
      ),
  },
  {
    path: 'departments',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/catalog/pages/department-list-page/department-list-page.component').then(
        (m) => m.DepartmentListPageComponent,
      ),
  },
  {
    path: 'purchase-request',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/purchase-request/pages/purchase-request-list-page/purchase-request-list-page.component').then(
        (m) => m.PurchaseRequestListPageComponent,
      ),
  },
  {
    path: 'purchase-request/new',
    canActivate: [authGuard, roleGuard('Employee')],
    loadComponent: () =>
      import('./features/purchase-request/pages/purchase-request-create-page/purchase-request-create-page.component').then(
        (m) => m.PurchaseRequestCreatePageComponent,
      ),
  },
  {
    path: 'purchase-request/:purchaseRequestId',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/purchase-request/pages/purchase-request-detail-page/purchase-request-detail-page.component').then(
        (m) => m.PurchaseRequestDetailPageComponent,
      ),
  },
  {
    path: 'approval',
    canActivate: [authGuard, roleGuard('DepartmentManager')],
    loadComponent: () =>
      import('./features/approval/pages/approval-page/approval-page.component').then((m) => m.ApprovalPageComponent),
  },
  {
    path: 'forecast',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/forecast/pages/forecast-page/forecast-page.component').then((m) => m.ForecastPageComponent),
  },
  { path: '', pathMatch: 'full', redirectTo: 'overview' },
  { path: '**', redirectTo: 'overview' },
];
