import { HttpErrorResponse } from '@angular/common/http';
import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { Router, RouterLink } from '@angular/router';

type ProblemDetails = {
  title?: string;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
};

@Component({
  selector: 'app-signin',
  standalone: true,
  imports: [FormsModule, RouterLink],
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
          const err: ProblemDetails =
            errorResponse instanceof HttpErrorResponse
              ? (errorResponse.error ?? {})
              : (errorResponse?.error ?? {});

          if (err.code === 'AUTH_INVALID_CREDENTIALS') {
            this.generalError.set('Identifiants invalides.');
          } else if (err.detail) {
            this.generalError.set(err.detail);
          } else if (err.title) {
            this.generalError.set(err.title);
          } else {
            this.generalError.set('Une erreur est survenue.');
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
