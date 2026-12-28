import { Component, computed, inject, signal } from '@angular/core';
import { MenuService } from './menu.service';
import { AuthService } from './auth.service';
import { CartService } from './cart.service';
import { MenuItem } from './menu-item';
import { imageFor } from './dish-images';

@Component({
  selector: 'app-menu',
  templateUrl: './menu.html'
})
export class Menu {
  private menuService = inject(MenuService);
  cart = inject(CartService);
  auth = inject(AuthService);

  items = signal<MenuItem[]>([]);
  error = signal('');
  loading = signal(true);

  search = signal('');
  category = signal('All');

  categories = computed(() =>
    ['All', ...new Set(this.items().map(i => i.categoryName))]);

  filtered = computed(() => {
    const text = this.search().trim().toLowerCase();
    const category = this.category();

    return this.items().filter(i =>
      (category === 'All' || i.categoryName === category) &&
      i.name.toLowerCase().includes(text));
  });

  constructor() {
    this.menuService.getAll().subscribe({
      next: data => {
        // retired dishes (IsAvailable = false) are hidden from customers
        this.items.set(data.filter(i => i.isAvailable));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load the menu. Is the API running?');
        this.loading.set(false);
      }
    });
  }

  onSearch(event: Event) {
    this.search.set((event.target as HTMLInputElement).value);
  }

  photo(item: MenuItem) {
    return imageFor(item.name);
  }

  hideBroken(event: Event) {
    (event.target as HTMLImageElement).style.display = 'none';
  }

  scrollToMenu() {
    document.getElementById('menu')?.scrollIntoView({ behavior: 'smooth' });
  }

  iconFor(category: string): string {
    const c = category.toLowerCase();
    if (c.includes('start')) return '🍗';
    if (c.includes('main')) return '🍝';
    if (c.includes('fast')) return '🍔';
    if (c.includes('dessert') || c.includes('sweet')) return '🍰';
    if (c.includes('bever') || c.includes('drink')) return '🍹';
    return '🍽️';
  }
}