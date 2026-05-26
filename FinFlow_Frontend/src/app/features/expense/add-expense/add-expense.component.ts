import { Component }
from '@angular/core';

import {
  FormBuilder,
  Validators,
  ReactiveFormsModule
} from '@angular/forms';

import { CommonModule }
from '@angular/common';

import { RouterLink }
from '@angular/router';

import { ExpenseService }
from '../../../core/services/expense.service';

@Component({
  selector: 'app-add-expense',

  standalone: true,

  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],

  templateUrl:
    './add-expense.component.html',

  styleUrls: [
    './add-expense.component.css'
  ]
})
export class AddExpenseComponent {

  successMessage = '';

  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private expenseService:
      ExpenseService
  ) { }

  form = this.fb.group({

    title: [
      '',
      Validators.required
    ],

    amount: [
      '',
      Validators.required
    ],
    category:
      ['', Validators.required]
  });

  addExpense() {

    if (this.form.invalid) {

      this.errorMessage =
        'Please Fill All Fields';

      return;
    }

    this.expenseService
      .addExpense(this.form.value)

      .subscribe({

        next: () => {

          this.successMessage =
            'Expense Added Successfully';

          this.errorMessage = '';

          this.form.reset();

          setTimeout(() => {

            this.successMessage = '';

          }, 3000);
        },

        error: () => {

          this.errorMessage =
            'Failed To Add Expense';
        }
      });
  }
}