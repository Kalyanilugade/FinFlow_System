import { Component, OnInit } from '@angular/core';

import { CommonModule } from '@angular/common';

import { IncomeService }
from '../../../core/services/income.service';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-income-list',
  standalone: true,
  imports: [CommonModule,RouterLink],
  templateUrl: './income-list.component.html',
  styleUrl: './income-list.component.scss'
})
export class IncomeListComponent implements OnInit {

  incomes: any[] = [];

  constructor(
    private incomeService: IncomeService
  ) { }

  ngOnInit(): void {

    this.loadIncome();
  }

  loadIncome() {

    this.incomeService.getIncome()
      .subscribe({

        next: (res: any) => {

          this.incomes = res;
        },

        error: (err) => {
          console.log(err);
        }
      });
  }

  deleteIncome(id: string) {

    this.incomeService.deleteIncome(id)
      .subscribe({

        next: () => {

          this.loadIncome();
        },

        error: (err) => {
          console.log(err);
        }
      });
  }
}