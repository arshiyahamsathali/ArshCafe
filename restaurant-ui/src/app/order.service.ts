import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Order } from './order';
import { environment } from '../environments/environment';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient);
  private api = environment.apiUrl;

  // staff / admin: every order
  getAll() {
    return this.http.get<Order[]>(`${this.api}/api/orders`);
  }

  // staff / admin: move an order to its next status
  updateStatus(id: number, status: string) {
    return this.http.patch<Order>(`${this.api}/api/orders/${id}/status`, { status });
  }

  // customer: only my own orders
  getMine() {
    return this.http.get<Order[]>(`${this.api}/api/my-orders`);
  }

  // customer: place an order. No customerId is sent: the server reads it from the token.
  placeMine(tableNumber: number, items: { menuItemId: number; quantity: number }[]) {
    return this.http.post<Order>(`${this.api}/api/my-orders`, { tableNumber, items });
  }
}