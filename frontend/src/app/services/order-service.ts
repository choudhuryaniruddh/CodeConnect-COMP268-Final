import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order } from '../models/order';

// Makes this service available throughout the Angular application.
@Injectable({
  providedIn: 'root'
})
export class OrderService {

  // Address that Angular will use to request orders from my API.
  private apiUrl = 'http://localhost:5128/api/orders';

  // Angular supplies HttpClient to make HTTP HTTP requests.
  constructor(private http: HttpClient) {}

  // Requests the orders belonging to the selected customer.
  getByCustomer(customerId: number): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl, {
      // Adds the customer ID to the URL as a query parameter.
      params: {
        customerId: customerId.toString()
      }
    });
  }
}