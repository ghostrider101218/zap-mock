import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { AuthResponse } from './models';

const STORAGE_KEY = 'portal.session';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly router = inject(Router);
  private readonly sessionState = signal<AuthResponse | null>(this.leer());

  readonly session = this.sessionState.asReadonly();
  readonly isLoggedIn = computed(() => this.sessionState() !== null);
  readonly isAdmin = computed(() => this.sessionState()?.rol === 'Admin');

  setSession(response: AuthResponse): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(response));
    this.sessionState.set(response);
  }

  logout(): void {
    localStorage.removeItem(STORAGE_KEY);
    this.sessionState.set(null);
    void this.router.navigateByUrl('/');
  }

  token(): string | null {
    return this.sessionState()?.token ?? null;
  }

  private leer(): AuthResponse | null {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (!raw)
      return null;
    try {
      const data = JSON.parse(raw) as AuthResponse;
      if (!data?.token)
        return null;
      return data;
    } catch {
      return null;
    }
  }
}
