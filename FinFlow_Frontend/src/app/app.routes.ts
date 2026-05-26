import { Routes } from '@angular/router';

import { LoginComponent }
from './features/auth/login/login.component';

import { RegisterComponent }
from './features/auth/register/register.component';

import { AddIncomeComponent }
from './features/income/add-income/add-income.component';

import { IncomeListComponent }
from './features/income/income-list/income-list.component';

import { AddExpenseComponent }
from './features/expense/add-expense/add-expense.component';

import { ExpenseListComponent }
from './features/expense/expense-list/expense-list.component';

import { DashboardComponent }
from './features/dashboard/dashboard.component';

import { authGuard }
from './core/guards/auth.guard';

export const routes: Routes = [

  // DEFAULT ROUTE

  {
    path: '',
    redirectTo: 'register',
    pathMatch: 'full'
  },

  // AUTH

  {
    path: 'register',
    component: RegisterComponent
  },

  {
    path: 'login',
    component: LoginComponent
  },

  // DASHBOARD

  {
    path: 'dashboard',
    component: DashboardComponent,
    canActivate: [authGuard]
  },

  // INCOME

  {
    path: 'add-income',
    component: AddIncomeComponent,
    canActivate: [authGuard]
  },

  {
    path: 'income-list',
    component: IncomeListComponent,
    canActivate: [authGuard]
  },

  // EXPENSE

  {
    path: 'add-expense',
    component: AddExpenseComponent,
    canActivate: [authGuard]
  },

  {
    path: 'expense-list',
    component: ExpenseListComponent,
    canActivate: [authGuard]
  },

  // INVALID ROUTE

  {
    path: '**',
    redirectTo: 'login'
  }
];