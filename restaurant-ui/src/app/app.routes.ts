import { Routes } from '@angular/router';
import { Menu } from './menu';
import { Login } from './login';
import { Register } from './register';
import { Orders } from './orders';
import { Cart } from './cart';
import { Profile } from './profile';
import { Staff } from './staff';
import { adminGuard, authGuard, cartGuard, customerGuard, staffGuard } from './auth.guard';

export const routes: Routes = [
  { path: '', component: Menu },
  { path: 'login', component: Login },
  { path: 'register', component: Register },
  { path: 'cart', component: Cart, canActivate: [cartGuard] },
  { path: 'orders', component: Orders, canActivate: [staffGuard] },
  { path: 'staff', component: Staff, canActivate: [adminGuard] },
  { path: 'profile', component: Profile, canActivate: [customerGuard] },
  { path: 'my-orders', component: Orders, data: { mine: true }, canActivate: [authGuard] },
  { path: '**', redirectTo: '' }
];
