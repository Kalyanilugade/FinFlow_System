import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class IncomeService {

  apiUrl = 'https://localhost:44338/api/income';

  constructor(
    private http: HttpClient
  ) { }

  addIncome(data: any) {

    return this.http.post(
      this.apiUrl,
      data,
      {
        responseType: 'text'
      }
    );
  }

  getIncome() {

    return this.http.get(this.apiUrl);
  }

  deleteIncome(id: string) {

    return this.http.delete(
      `${this.apiUrl}/${id}`,
      {
        responseType: 'text'
      }
    );
  }
}