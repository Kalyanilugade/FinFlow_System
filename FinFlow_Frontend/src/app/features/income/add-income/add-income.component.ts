import { Component } from '@angular/core';

import {
  FormBuilder,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { CommonModule } from '@angular/common';

import { RouterLink } from '@angular/router';

import { IncomeService }
from '../../../core/services/income.service';

@Component({
  selector: 'app-add-income',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink
  ],
  templateUrl: './add-income.component.html',
  styleUrl: './add-income.component.css'
})
export class AddIncomeComponent {

  successMessage = '';

  errorMessage = '';

  constructor(
    private fb: FormBuilder,
    private incomeService: IncomeService
  ) { }

  form = this.fb.group({

    amount: [
      '',
      Validators.required
    ],

    source: [
      '',
      Validators.required
    ]
  });

  addIncome() {

    if (this.form.invalid) {

      this.errorMessage =
        'Please fill all fields';

      return;
    }

    this.incomeService
      .addIncome(this.form.value)

      .subscribe({

        next: () => {

          this.successMessage =
            'Income Added Successfully';

          this.errorMessage = '';

          this.form.reset();

          setTimeout(() => {

            this.successMessage = '';

          }, 3000);
        },

        error: () => {

          this.errorMessage =
            'Failed To Add Income';
        }
      });
  }
}