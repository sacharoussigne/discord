import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { describe, expect, it, vi } from 'vitest';
import { of, firstValueFrom } from 'rxjs';

import { AuthService } from './auth.service';
import { authGuard } from './auth-guard';

describe('authGuard', () => {
  it('returns true when user is already set', () => {
    const mockAuthService = {
      user: signal({ id: 1, username: 'u', email: 'e', createdAt: 'now' }),
      isAuthenticated: vi.fn(),
    } as unknown as AuthService;

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        {
          provide: Router,
          useValue: { createUrlTree: vi.fn(() => ({}) as any) },
        },
      ],
    });

    const result = TestBed.runInInjectionContext(() => authGuard({} as any, {} as any));

    expect(result).toBe(true);
  });

  it('redirects to /auth/signin when API says unauthenticated', async () => {
    const urlTree = { __urlTree: true };
    const mockRouter = { createUrlTree: vi.fn(() => urlTree as any) } as any;
    const mockAuthService = {
      user: signal(null),
      isAuthenticated: vi.fn(() => of({ isSuccess: false, user: null })),
    } as unknown as AuthService;

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        { provide: Router, useValue: mockRouter },
      ],
    });

    const result$ = TestBed.runInInjectionContext(() => authGuard({} as any, {} as any)) as any;

    const resolved = await firstValueFrom(result$);
    expect(resolved).toBe(urlTree);
    expect(mockRouter.createUrlTree).toHaveBeenCalledWith(['/auth/signin']);
  });
});

