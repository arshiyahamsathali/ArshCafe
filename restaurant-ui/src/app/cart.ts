import { Component, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { CartService } from './cart.service';
import { AuthService } from './auth.service';
import { OrderService } from './order.service';
import { MenuItem } from './menu-item';
import { imageFor } from './dish-images';

@Component({
  selector: 'app-cart',
  imports: [RouterLink],
  templateUrl: './cart.html'
})
export class Cart {
  cart = inject(CartService);
  private auth = inject(AuthService);
  private orders = inject(OrderService);
  private router = inject(Router);

  busy = signal(false);
  error = signal('');
  table = signal(0);   // 0 = not chosen yet
  readonly tables = Array.from({ length: 12 }, (_, i) => i + 1);

  photo(item: MenuItem) {
    return imageFor(item.name);
  }

  checkout() {
    this.error.set('');

    // not logged in → go sign in first (the cart is kept in memory)
    if (!this.auth.getToken()) {
      this.router.navigate(['/login']);
      return;
    }
    if (!this.auth.isCustomer()) {
      this.error.set('Only customer accounts can place orders. Please sign up as a customer.');
      return;
    }

    if (!this.table()) {
      this.error.set('Please choose your table number.');
      return;
    }

    const items = this.cart.lines().map(l => ({ menuItemId: l.item.id, quantity: l.quantity }));
    this.busy.set(true);

    this.orders.placeMine(this.table(), items).subscribe({
      next: () => {
        this.cart.clear();
        this.router.navigate(['/my-orders']);
      },
      error: (err: HttpErrorResponse) => {
        this.busy.set(false);
        const msg = typeof err.error === 'string' && err.error ? err.error : '';
        this.error.set(msg || 'Could not place the order. Please try again.');
      }
    });
  }
}
