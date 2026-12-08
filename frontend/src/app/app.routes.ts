import { Routes } from '@angular/router';
import { Home } from './home/home';
import { TopCustomers } from './top-customers/top-customers';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'top-customers', component: TopCustomers },
  { path: 'customers', redirectTo: 'top-customers', pathMatch: 'full' }
];
