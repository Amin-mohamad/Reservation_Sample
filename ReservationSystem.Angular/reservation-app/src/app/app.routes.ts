import { Routes } from '@angular/router';
import { AuthGuard } from './gaurds/auth.guard';
import { ResourceManagementComponent } from './pages/resource-management/resource-management.component';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./pages/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'resources',
    loadComponent: () =>
      import('./pages/resource-management/resource-management.component').then(
        (m) => m.ResourceManagementComponent,
      ),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./pages/register/register.component').then(
        (m) => m.RegisterComponent,
      ),
  },

  {
    path: 'dashboard',
    canActivate: [AuthGuard],
    loadComponent: () =>
      import('./pages/dashboard/dashboard.component').then(
        (m) => m.DashboardComponent,
      ),
  },

  {
    path: 'create-reservation',
    canActivate: [AuthGuard],
    loadComponent: () =>
      import('./pages/reservation-create/reservation-create.component').then(
        (m) => m.ReservationCreateComponent,
      ),
  },

  {
    path: 'my-reservations',
    canActivate: [AuthGuard],
    loadComponent: () =>
      import('./pages/my-reservations/my-reservations.component').then(
        (m) => m.MyReservationsComponent,
      ),
  },

  {
    path: '**',
    redirectTo: 'login',
  },
];
