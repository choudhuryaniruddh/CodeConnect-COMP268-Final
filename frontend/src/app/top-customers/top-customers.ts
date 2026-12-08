import { Component, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { InvoiceService } from '../services/invoice-service';
import { TopCustomer } from '../models/top-customer';

@Component({
  selector: 'app-top-customers',
  standalone: true,
  imports: [FormsModule, DecimalPipe],
  templateUrl: './top-customers.html',
  styleUrl: './top-customers.css'
})
export class TopCustomers {
  salespersonId = 7;
  year = 2016;
  month = 1;

  customers = signal<TopCustomer[]>([]);
  loading = signal(false);
  errorMessage = signal('');
  searched = signal(false);

  constructor(private invoiceService: InvoiceService) { }

  loadCustomers() {
    // Clear the previous report before making another request.
    this.customers.set([]);
    this.errorMessage.set('');
    this.searched.set(false);

    if (!Number.isInteger(this.salespersonId) || this.salespersonId <= 0) {
      this.errorMessage.set('Enter a valid salesperson ID greater than zero.');
      return;
    }

    if (!Number.isInteger(this.year) || this.year < 1 || this.year > 9998) {
      this.errorMessage.set('Enter a year between 1 and 9998.');
      return;
    }

    if (!Number.isInteger(this.month) || this.month < 1 || this.month > 12) {
      this.errorMessage.set('Enter a month between 1 and 12.');
      return;
    }

    this.loading.set(true);

    this.invoiceService
      .getTopCustomers(this.salespersonId, this.year, this.month)
      .subscribe({
        next: (data) => {
          this.customers.set(data);
          this.searched.set(true);
          this.loading.set(false);
        },
        error: () => {
          this.errorMessage.set('Could not load the report. Please try again.');
          this.loading.set(false);
        }
      });
  }
}
