import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ProfileService } from './profile.service';

@Component({
  selector: 'app-profile',
  imports: [ReactiveFormsModule],
  templateUrl: './profile.html'
})
export class Profile {
  private fb = inject(FormBuilder);
  private profiles = inject(ProfileService);

  username = signal('');
  message = signal('');
  error = signal('');
  busy = signal(true);   // true until the profile has loaded

  form = this.fb.nonNullable.group({
    fullName: ['', [Validators.required, Validators.maxLength(100)]],
    phone: ['', [Validators.required, Validators.pattern(/^\d{10}$/)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(150)]]
  });

  constructor() {
    this.profiles.get().subscribe({
      next: p => {
        this.username.set(p.username);
        this.form.setValue({ fullName: p.fullName, phone: p.phone, email: p.email ?? '' });
        this.busy.set(false);
      },
      error: () => this.error.set('Could not load your profile.')
    });
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.busy.set(true);
    this.message.set('');
    this.error.set('');

    this.profiles.update(this.form.getRawValue()).subscribe({
      next: () => {
        this.busy.set(false);
        this.message.set('Profile saved.');
      },
      error: (err: HttpErrorResponse) => {
        this.busy.set(false);
        this.error.set(err.status === 409 ? err.error?.detail : 'Could not save your profile.');
      }
    });
  }
}
