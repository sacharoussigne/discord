import { Injectable, signal } from '@angular/core';
import { User } from '../classes/user.model';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { tap } from 'rxjs';

interface AuthenticationResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  tokenType: string;
  user: User;
}

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  user = signal<User | null>(null);

  constructor(private http: HttpClient) { }

  signin(email: string, password: string) {
    return this.http.post<AuthenticationResponse>('http://localhost:5000/api/auth/login', { emailOrUsername: email, password })
      .pipe(
        tap({
          next: (auth) => this.handleAuthentication(auth),
        })
      );
  }

  signup(username: string, email: string, password: string) {
    return this.http.post<AuthenticationResponse>('http://localhost:5000/api/auth/register', { username, email, password })
      .pipe(
        tap({
          next: (auth) => this.handleAuthentication(auth),
        })
      );
  }

  isAuthenticated() {
    return this.http.get<{
      isSuccess: boolean;
      user: User;
    }>('http://localhost:5000/api/auth/validate', {
      headers: {
        'Authorization': `Bearer ${localStorage.getItem('forkdiscord_access_token')}`
      }
    })
  }

  private handleAuthentication(auth: AuthenticationResponse) {
    const { accessToken, refreshToken, expiresAt, tokenType, user } = auth;
    this.user.set(user);
    localStorage.setItem('forkdiscord_access_token', accessToken);
    localStorage.setItem('forkdiscord_refresh_token', refreshToken);
    localStorage.setItem('forkdiscord_expires_at', expiresAt);
    localStorage.setItem('forkdiscord_token_type', tokenType);
  }

  getAccessToken() {
    return localStorage.getItem('forkdiscord_access_token');
  }
}
