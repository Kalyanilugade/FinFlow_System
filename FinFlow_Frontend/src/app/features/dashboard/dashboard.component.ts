import {
  Component,
  OnInit
} from '@angular/core';

import { CommonModule }
from '@angular/common';

import { RouterLink }
from '@angular/router';

import { NgChartsModule }
from 'ng2-charts';

import {
  Chart,
  registerables,
  ChartConfiguration
} from 'chart.js';

import { DashboardService }
from '../../core/services/dashboard.service';

Chart.register(...registerables);

@Component({
  selector: 'app-dashboard',

  standalone: true,

  imports: [
    CommonModule,
    RouterLink,
    NgChartsModule
  ],

  templateUrl:
    './dashboard.component.html',

  styleUrls: [
    './dashboard.component.css'
  ]
})
export class DashboardComponent
implements OnInit {

  dashboardData: any;

  // PIE CHART

  pieChartType: 'pie' = 'pie';

  pieChartData:
    ChartConfiguration<'pie'>['data'] = {

    labels: [
      'Income',
      'Expense'
    ],

    datasets: [
      {
        data: [0, 0],

        backgroundColor: [
          '#16a34a',
          '#dc2626'
        ]
      }
    ]
  };

  pieChartOptions:
    ChartConfiguration<'pie'>['options'] = {

    responsive: true,

    plugins: {

      legend: {

        position: 'bottom'
      }
    }
  };

  // BAR CHART

  barChartType: 'bar' = 'bar';

  barChartData:
    ChartConfiguration<'bar'>['data'] = {

    labels: [
      'Income',
      'Expense',
      'Balance'
    ],

    datasets: [
      {
        label: 'Finance Overview',

        data: [0, 0, 0],

        backgroundColor: [
          '#16a34a',
          '#dc2626',
          '#2563eb'
        ]
      }
    ]
  };

  barChartOptions:
    ChartConfiguration<'bar'>['options'] = {

    responsive: true,

    plugins: {

      legend: {

        display: false
      }
    }
  };

  constructor(
    private dashboardService:
      DashboardService
  ) { }

  ngOnInit(): void {

    this.loadDashboard();
  }

  loadDashboard(): void {

    this.dashboardService
      .getDashboard()

      .subscribe({

        next: (res: any) => {

          this.dashboardData = res;

          // PIE CHART DATA

          this.pieChartData = {

            labels: [
              'Income',
              'Expense'
            ],

            datasets: [
              {
                data: [
                  res.totalIncome || 0,
                  res.totalExpense || 0
                ],

                backgroundColor: [
                  '#16a34a',
                  '#dc2626'
                ]
              }
            ]
          };

          // BAR CHART DATA

          this.barChartData = {

            labels: [
              'Income',
              'Expense',
              'Balance'
            ],

            datasets: [
              {
                label: 'Finance Overview',

                data: [
                  res.totalIncome || 0,
                  res.totalExpense || 0,
                  res.balance || 0
                ],

                backgroundColor: [
                  '#16a34a',
                  '#dc2626',
                  '#2563eb'
                ]
              }
            ]
          };
        },

        error: (err) => {

          console.log(err);
        }
      });
  }
}