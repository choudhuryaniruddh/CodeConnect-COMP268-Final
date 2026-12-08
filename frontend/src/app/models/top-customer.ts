// Matches one customer returned by the top customers API.
export interface TopCustomer {
  customerId: number;
  customerName: string;
  totalSales: number;
}
