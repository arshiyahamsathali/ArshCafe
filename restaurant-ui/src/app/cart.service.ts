import { Injectable, computed, signal } from '@angular/core';
import { MenuItem } from './menu-item';

export interface CartLine {
  item: MenuItem;
  quantity: number;
}

const MAX_QUANTITY = 50; // the API accepts 1 to 50 per line

@Injectable({ providedIn: 'root' })
export class CartService {
  lines = signal<CartLine[]>([]);

  // derived values: they update by themselves when `lines` changes
  count = computed(() => this.lines().reduce((n, l) => n + l.quantity, 0));
  total = computed(() => this.lines().reduce((sum, l) => sum + l.item.price * l.quantity, 0));

  add(item: MenuItem) {
    this.lines.update(lines => {
      const found = lines.find(l => l.item.id === item.id);
      if (!found) {
        return [...lines, { item, quantity: 1 }];
      }
      return lines.map(l =>
        l.item.id === item.id && l.quantity < MAX_QUANTITY
          ? { ...l, quantity: l.quantity + 1 }
          : l);
    });
  }

  decrease(itemId: number) {
    this.lines.update(lines =>
      lines
        .map(l => l.item.id === itemId ? { ...l, quantity: l.quantity - 1 } : l)
        .filter(l => l.quantity > 0));
  }

  clear() {
    this.lines.set([]);
  }
}