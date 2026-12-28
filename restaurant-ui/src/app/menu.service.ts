import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { MenuItem } from './menu-item';
import { environment } from '../environments/environment';

@Injectable({ providedIn: 'root' })
export class MenuService {
  private http = inject(HttpClient);

  getAll() {
    return this.http.get<MenuItem[]>(`${environment.apiUrl}/api/menuitems`);
  }
}