import { Routes } from '@angular/router';
import { authGuard } from './services/auth.guard';
import { Checkout } from './components/checkout/checkout';
import { OrderHistory } from './components/order-history/order-history';
import { OrderDetails } from './components/order-details/order-details';

export const routes: Routes = [
  { path: '', redirectTo: 'home', pathMatch: 'full' },
  { path: 'home', loadComponent: () => import('./components/home/home').then(m => m.Home) },
  { path: 'register', loadComponent: () => import('./components/register/register').then(m => m.Register) },
  { path: 'login', loadComponent: () => import('./components/login/login').then(m => m.Login) },
  { path: 'categories', canActivate: [authGuard], loadComponent: () => import('./components/category-management/category-management').then(m => m.CategoryManagement) },
  { path: 'cart', canActivate: [authGuard], loadComponent: () => import('./components/shopping-cart/shopping-cart').then(m => m.ShoppingCart) },
  { path: '**', redirectTo: 'home' },
  { path: 'checkout', component: Checkout, canActivate: [authGuard] },
{ path: 'orders', component: OrderHistory, canActivate: [authGuard] },
{ path: 'orders/:id', component: OrderDetails, canActivate: [authGuard] }
];
