import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Customers } from './customers/customers';
import { TopCustomers } from './top-customers/top-customers';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'customers', component: Customers },
  { path: 'top-customers', component: TopCustomers }
];
