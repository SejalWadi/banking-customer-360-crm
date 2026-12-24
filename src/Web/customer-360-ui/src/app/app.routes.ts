import { Routes } from '@angular/router';
import { CustomerDashboardComponent } from './customer-dashboard.component';
import { CustomersComponent } from './customers.component';
import { authGuard } from './auth.guard';
import { LoginComponent } from './login.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'customers', component: CustomersComponent, canActivate: [authGuard] },
  { path: 'customers/:id', component: CustomerDashboardComponent, canActivate: [authGuard] },
  { path: '', pathMatch: 'full', redirectTo: 'customers' },
  { path: '**', redirectTo: 'customers' }
];
