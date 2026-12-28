import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../environments/environment';

export interface Profile {
  username: string;
  fullName: string;
  phone: string;
  email: string | null;
}

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private http = inject(HttpClient);
  private api = `${environment.apiUrl}/api/profile`;

  get() {
    return this.http.get<Profile>(this.api);
  }

  update(data: { fullName: string; phone: string; email: string }) {
    return this.http.put<void>(this.api, data);
  }
}
