import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Customer } from '../customers/customers';

// Makes this service available throughout the Angular application.
@Injectable({
  providedIn: 'root'
})
export class CustomerService {

  // Address of the customer endpoint in my local API.
  private apiUrl = 'http://localhost:5128/api/customers';

  // Angular supplies HttpClient so this service can make HTTP requests.
  constructor(private http: HttpClient) {}

  // Requests all customers from GET /api/customers.
  getAll(): Observable<Customer[]> {
    return this.http.get<Customer[]>(this.apiUrl);
  }

  // Requests one customer using their ID, such as /api/customers/555.
  getById(id: number): Observable<Customer> {
    return this.http.get<Customer>(`${this.apiUrl}/${id}`);
  }
}