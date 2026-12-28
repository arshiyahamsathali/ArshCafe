import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { AuthService } from './auth.service';
import { environment } from '../environments/environment';

const LOGIN_URL = `${environment.apiUrl}/api/auth/login`;

describe('AuthService', () => {
  let service: AuthService;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(AuthService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    http.verify(); // fails the test if an expected request was left unanswered
  });

  it('login posts the credentials and stores the token and role', () => {
    service.login('Admin', 'Admin@123').subscribe();

    const req = http.expectOne(LOGIN_URL);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ username: 'Admin', password: 'Admin@123' });

    req.flush({ token: 'abc.def.ghi', role: 'Admin', expiresAt: '2026-12-11T10:00:00Z' });

    expect(service.getToken()).toBe('abc.def.ghi');
    expect(service.role()).toBe('Admin');
  });

  it('logout clears the token and the role', () => {
    service.login('Admin', 'Admin@123').subscribe();
    http.expectOne(LOGIN_URL)
      .flush({ token: 'abc.def.ghi', role: 'Admin', expiresAt: '2026-12-11T10:00:00Z' });

    service.logout();

    expect(service.getToken()).toBeNull();
    expect(service.role()).toBeNull();
  });

  it('does not store anything when the login fails with 401', () => {
    service.login('Admin', 'wrong').subscribe({ error: () => {} });

    http.expectOne(LOGIN_URL)
      .flush('Unauthorized', { status: 401, statusText: 'Unauthorized' });

    expect(service.getToken()).toBeNull();
    expect(service.role()).toBeNull();
  });
});
