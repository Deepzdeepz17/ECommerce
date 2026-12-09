
import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    loadComponent: () =>
      import('./components/home/home')
        .then(m => m.Home)
  },
  {
    path: 'categories',
    loadComponent: () =>
      import('./components/category-management/category-management')
        .then(m => m.CategoryManagement)
  }
];
