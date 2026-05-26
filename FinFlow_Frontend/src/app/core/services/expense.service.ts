import { Injectable }
from '@angular/core';

import { HttpClient }
from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class ExpenseService {

  private apiUrl =
    'https://localhost:44338/api/expense';

  constructor(
    private http: HttpClient
  ) { }

  addExpense(data: any) {

    return this.http.post(
      this.apiUrl,
      data
    );
  }

  getExpense() {

    return this.http.get(
      this.apiUrl
    );
  }

  deleteExpense(id: string) {

    return this.http.delete(
      `${this.apiUrl}/${id}`
    );
  }
}