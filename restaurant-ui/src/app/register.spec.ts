import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Register } from './register';

describe('Register', () => {
  function create() {
    TestBed.configureTestingModule({
      imports: [Register],
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()]
    });
    return TestBed.createComponent(Register);
  }

  const customer = {
    phone: '9000000001', email: 'meena@test.com',
    username: 'meena', password: 'Passw0rd!', confirm: 'Passw0rd!'
  };

  it('requires an email from both customers and staff', () => {
    const register = create().componentInstance;

    for (const type of ['Customer', 'Staff'] as const) {
      register.choose(type);
      register.form.setValue({ ...customer, email: '' });
      expect(register.form.valid).toBe(false);

      register.form.setValue(customer);
      expect(register.form.valid).toBe(true);
    }
  });

  it('lets the username be empty, but not look like a phone number', () => {
    const register = create().componentInstance;
    register.form.setValue({ ...customer, username: '' });
    expect(register.form.valid).toBe(true);

    register.form.controls.username.setValue('9000000001');
    expect(register.form.valid).toBe(false);
  });

  it('shows the errors when empty boxes are submitted', async () => {
    const fixture = create();
    fixture.componentInstance.submit();
    await fixture.whenStable();

    const text = (fixture.nativeElement as HTMLElement).textContent;
    expect(text).toContain('Enter a 10-digit phone number.');
    expect(text).toContain('Please confirm your password.');
  });
});
