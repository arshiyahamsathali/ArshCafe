import { Component, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { OrderService } from './order.service';
import { Order } from './order';

// One component, two routes: /orders (staff: all orders) and /my-orders (customer: own orders).
@Component({
  selector: 'app-orders',
  imports: [DatePipe],
  templateUrl: './orders.html'
})
export class Orders {
  private orderService = inject(OrderService);

  mine = inject(ActivatedRoute).snapshot.data['mine'] === true;

  orders = signal<Order[]>([]);
  error = signal('');

  // the same moves the API allows
  nextSteps(status: string) {
    if (status === 'Pending') return ['Preparing', 'Cancelled'];
    if (status === 'Preparing') return ['Completed', 'Cancelled'];
    return [];
  }

  setStatus(order: Order, status: string) {
    if (status === 'Cancelled' && !confirm(`Cancel ${order.orderNumber}?`)) return;

    this.error.set('');
    this.orderService.updateStatus(order.id, status).subscribe({
      next: updated => this.orders.update(list => list.map(o => o.id === updated.id ? updated : o)),
      error: () => this.error.set('Could not update the order. Refresh the page and try again.')
    });
  }

  constructor() {
    const request = this.mine ? this.orderService.getMine() : this.orderService.getAll();
    request.subscribe({
      next: data => this.orders.set(data),
      error: () => this.error.set('Could not load orders.')
    });
  }
}
