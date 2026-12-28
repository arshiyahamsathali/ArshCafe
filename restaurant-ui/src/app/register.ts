import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl, FormBuilder, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from './auth.service';

type AccountType = 'Customer' | 'Staff';

// A validator on the whole form: the two password boxes must match.
function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  const password = group.get('password')?.value;
  const confirm = group.get('confirm')?.value;
  return password === confirm ? null : { mismatch: true };
}

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './register.html'
})
export class Register {
  private fb = inject(FormBuilder);
  private auth = inject(AuthService);
  private router = inject(Router);

  error = signal('');
  busy = signal(false);
  pending = signal(false);
  accountType = signal<AccountType>('Customer');
  showPassword = signal(false);

  // the same rules as the API's RegisterDto, so mistakes are caught before sending
  form = this.fb.nonNullable.group(
    {
      phone: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]],
      // optional: left empty, the phone number is used to log in
      username: ['', [
        Validators.minLength(3),
        Validators.maxLength(30),
        Validators.pattern(/^(?=.*[A-Za-z_])[A-Za-z0-9_]+$/)
      ]],
      password: ['', [Validators.required, Validators.minLength(8)]],
      confirm: ['', Validators.required]
    },
    { validators: passwordsMatch }
  );

  choose(type: AccountType) {
    this.accountType.set(type);
  }

  // true when a box should be shown in red
  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    const mismatch = name === 'confirm' && this.form.hasError('mismatch');
    return control.touched && (control.invalid || mismatch);
  }

  submit() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const v = this.form.getRawValue();
    this.busy.set(true);
    this.error.set('');

    this.auth.register({
      username: v.username,
      password: v.password,
      phone: v.phone,
      email: v.email.trim(),
      accountType: this.accountType()
    }).subscribe({
      next: res => res.pending ? this.pending.set(true) : this.router.navigate(['/']),
      error: (err: HttpErrorResponse) => {
        this.busy.set(false);
        // 409 = username or phone already used: the API explains which one in `detail`
        this.error.set(err.status === 409
          ? (err.error?.detail ?? 'That account already exists.')
          : 'Please check your details and try again.');
      }
    });
  }
}
