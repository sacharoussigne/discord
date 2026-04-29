import { Component, signal } from '@angular/core';
import { FormsModule, NgForm } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../core/services/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-signup',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './signup.html',
  styleUrl: './signup.scss',
})
export class Signup {

  generalError = signal<string | null>(null);
  fieldErrors = signal<{ [key: string]: string[] }>({});

  constructor(private authService: AuthService, private router: Router) { }

  onSubmit(form: NgForm) {
    const { username, email, password } = form.value;

    if (form.valid) {
      // reset erreurs précédentes
      this.generalError.set(null);
      this.fieldErrors.set({});

      this.authService.signup(username, email, password).subscribe({
        next: (response) => {
          this.router.navigate(['/']);
        },
        error: (errorResponse) => {
          console.log(errorResponse);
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

