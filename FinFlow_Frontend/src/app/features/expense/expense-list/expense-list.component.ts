import {
  Component,
  OnInit
} from '@angular/core';

import { CommonModule }
from '@angular/common';

import { RouterLink }
from '@angular/router';

import { ExpenseService }
from '../../../core/services/expense.service';

@Component({
  selector: 'app-expense-list',

  standalone: true,

  imports: [
    CommonModule,
    RouterLink
  ],

  templateUrl:
    './expense-list.component.html',

  styleUrls: [
    './expense-list.component.css'
  ]
})
export class ExpenseListComponent
implements OnInit {

  expenses: any[] = [];

  constructor(
    private expenseService:
      ExpenseService
  ) { }

  ngOnInit(): void {

    this.loadExpense();
  }

  loadExpense() {

    this.expenseService
      .getExpense()

      .subscribe({

        next: (res: any) => {

          this.expenses = res;
        },

        error: (err) => {

          console.log(err);
        }
      });
  }

  deleteExpense(id: string) {

    this.expenseService
      .deleteExpense(id)

      .subscribe({

        next: () => {

          this.loadExpense();
        },

        error: (err) => {

          console.log(err);
        }
      });
  }
}