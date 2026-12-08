import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { TopCustomer } from '../models/top-customer';

@Injectable({
  providedIn: 'root'
})
export class InvoiceService {
  private apiUrl = 'https://localhost:7108/api/Invoices/top-customers';

  constructor(private http: HttpClient) { }

  // Request the report for the selected salesperson, year and month.
  getTopCustomers(
    salespersonId: number,
    year: number,
    month: number
  ): Observable<TopCustomer[]> {
    return this.http.get<TopCustomer[]>(this.apiUrl, {
      params: {
        salespersonId: salespersonId.toString(),
        year: year.toString(),
        month: month.toString()
      }
    });
  }
}
