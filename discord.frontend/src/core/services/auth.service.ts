import { Injectable, signal } from '@angular/core';
import { User } from '../classes/user.model';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';

import { environment } from '../../environments/environment';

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

  private readonly baseUrl = environment.apiBaseUrl;

  constructor(private http: HttpClient) {}

  signin(email: string, password: string) {
    return this.http
      .post<AuthenticationResponse>(`${this.baseUrl}/api/auth/login`, {
        emailOrUsername: email,
        password,
      })
      .pipe(
        tap({
          next: (auth) => this.handleAuthentication(auth),
        })
      );
  }

  signup(username: string, email: string, password: string) {
    return this.http
      .post<AuthenticationResponse>(`${this.baseUrl}/api/auth/register`, {
        username,
        email,
        password,
      })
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
    }>(`${this.baseUrl}/api/auth/validate`);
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

  logout() {
    this.user.set(null);
    localStorage.removeItem('forkdiscord_access_token');
    localStorage.removeItem('forkdiscord_refresh_token');
    localStorage.removeItem('forkdiscord_expires_at');
    localStorage.removeItem('forkdiscord_token_type');
  }
}
