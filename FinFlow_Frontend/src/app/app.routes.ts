import { Routes } from '@angular/router';

import { LoginComponent }
from './features/auth/login/login.component';

import { RegisterComponent }
from './features/auth/register/register.component';

import { AddIncomeComponent }
from './features/income/add-income/add-income.component';

import { IncomeListComponent }
from './features/income/income-list/income-list.component';

import { authGuard }
from './core/guards/auth.guard';

export const routes: Routes = [

  // FIRST PAGE
  {
    path: '',
    redirectTo: 'register',
    pathMatch: 'full'
  },

  // REGISTER
  {
    path: 'register',
    component: RegisterComponent
  },

  // LOGIN
  {
    path: 'login',
    component: LoginComponent
  },

  // ADD INCOME
  {
    path: 'add-income',
    component: AddIncomeComponent,
    canActivate: [authGuard]
  },

  // INCOME LIST
  {
    path: 'income-list',
    component: IncomeListComponent,
    canActivate: [authGuard]
  }
];