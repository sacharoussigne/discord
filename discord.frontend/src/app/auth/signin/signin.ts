import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-signin',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './signin.html',
  styleUrl: './signin.scss',
})
export class Signin {

  generalError = signal<string | null>(null);
  fieldErrors = signal<{ [key: string]: string[] }>({});

  constructor(private authService: AuthService, private router: Router) {}

  onSubmit(form: NgForm) {
    const { email, password } = form.value;

    if (form.valid) {
      this.generalError.set(null);
      this.fieldErrors.set({});

      this.authService.signin(email, password).subscribe({
        next: (response) => {
          this.router.navigate(['/']);
        },
        error: (errorResponse) => {
          console.error(errorResponse);
          const err = errorResponse?.error ?? {};
          if (err.message) {
            this.generalError.set(err.message);
          }

          const rawFieldErrors = err.errors || {};
          const normalizedFieldErrors: { [key: string]: string[] } = {};
          Object.keys(rawFieldErrors).forEach((key) => {
            const lowerKey = key.toLowerCase();
            normalizedFieldErrors[lowerKey] = rawFieldErrors[key];
          });

          this.fieldErrors.set(normalizedFieldErrors);
        },
      });
    }
  }
}
