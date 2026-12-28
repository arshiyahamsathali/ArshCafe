import { Injectable, computed, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../environments/environment';

export interface LoginResponse {
  token: string;
  refreshToken?: string;
  role: string;
  expiresAt: string;
  pending?: boolean;   // staff waiting for the admin: no token is sent
}

export interface RegisterRequest {
  username: string;
  password: string;
  phone: string;
  email: string;
  accountType: 'Customer' | 'Staff';
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);

  // who is logged in (null = nobody)
  role = signal(sessionStorage.getItem('role'));

  // true for Admin and Staff, false for Customers and visitors
  isStaff = computed(() => this.role() === 'Admin' || this.role() === 'Staff');

  isCustomer = computed(() => this.role() === 'Customer');

  login(username: string, password: string) {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/api/auth/login`, { username, password })
      .pipe(tap(res => this.store(res)));
  }

  // customers are signed in at once; staff get `pending` until the admin approves
  register(data: RegisterRequest) {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/api/auth/register`, data)
      .pipe(tap(res => this.store(res)));
  }

  // swap the refresh token for a new access token + a new refresh token
  refresh() {
    return this.http
      .post<LoginResponse>(`${environment.apiUrl}/api/auth/refresh`, {
        refreshToken: this.getRefreshToken()
      })
      .pipe(tap(res => this.store(res)));
  }

  getToken() {
    return sessionStorage.getItem('token');
  }

  getRefreshToken() {
    return sessionStorage.getItem('refreshToken');
  }

  logout() {
    // tell the server to cancel the refresh token (we do not wait for the answer)
    const refreshToken = this.getRefreshToken();
    if (refreshToken) {
      this.http
        .post(`${environment.apiUrl}/api/auth/logout`, { refreshToken })
        .subscribe({ error: () => {} });
    }

    sessionStorage.clear();
    this.role.set(null);
  }

  private store(res: LoginResponse) {
    if (res.pending) return;

    sessionStorage.setItem('token', res.token);
    sessionStorage.setItem('role', res.role);
    if (res.refreshToken) {
      sessionStorage.setItem('refreshToken', res.refreshToken);
    }
    this.role.set(res.role);
  }
}