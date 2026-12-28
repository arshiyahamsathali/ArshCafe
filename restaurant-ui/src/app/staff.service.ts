import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environments/environment';

export interface StaffMember {
  id: number;
  username: string;
  fullName?: string;
  phone?: string;
  email?: string;
  isPending: boolean;
}

export interface TableGroup {
  firstTable: number;
  lastTable: number;
  staffId: number | null;
}

@Injectable({ providedIn: 'root' })
export class StaffService {
  private http = inject(HttpClient);
  private api = `${environment.apiUrl}/api/staff`;

  getTables() {
    return this.http.get<TableGroup[]>(`${environment.apiUrl}/api/tables`);
  }

  assignTables(firstTable: number, staffId: number | null) {
    return this.http.put<void>(`${environment.apiUrl}/api/tables/${firstTable}`, { staffId });
  }

  getAll() {
    return this.http.get<StaffMember[]>(this.api);
  }

  approve(id: number) {
    return this.http.post<void>(`${this.api}/${id}/approve`, {});
  }

  reject(id: number) {
    return this.http.delete<void>(`${this.api}/${id}`);
  }
}
