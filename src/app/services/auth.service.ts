import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { API_URL } from './api-base';

export interface AuthUser {
  id: number;
  username: string;
  namaLengkap: string;
  role: string;
  accessToken: string;
  expiresAt: string;
}

interface LoginRequest {
  username: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly storageKey = 'pawmart.auth.user';
  readonly currentUser = signal<AuthUser | null>(this.readStoredUser());

  login(credentials: LoginRequest): Observable<AuthUser> {
    return this.http.post<AuthUser>(`${API_URL}/Auth/login`, credentials).pipe(
      tap((user) => {
        sessionStorage.setItem(this.storageKey, JSON.stringify(user));
        this.currentUser.set(user);
      }),
    );
  }

  logout(): void {
    sessionStorage.removeItem(this.storageKey);
    this.currentUser.set(null);
  }

  isAuthenticated(): boolean {
    const user = this.currentUser();
    if (!user) return false;
    if (Date.parse(user.expiresAt) <= Date.now()) {
      this.logout();
      return false;
    }
    return true;
  }

  private readStoredUser(): AuthUser | null {
    const stored = sessionStorage.getItem(this.storageKey);
    if (!stored) return null;

    try {
      const value: unknown = JSON.parse(stored);
      if (typeof value !== 'object' || value === null) return null;
      const user = value as Partial<AuthUser>;
      if (typeof user.id !== 'number'
        || typeof user.username !== 'string'
        || typeof user.namaLengkap !== 'string'
        || typeof user.role !== 'string'
        || typeof user.accessToken !== 'string'
        || typeof user.expiresAt !== 'string'
        || !Number.isFinite(Date.parse(user.expiresAt))) {
        sessionStorage.removeItem(this.storageKey);
        return null;
      }
      return user as AuthUser;
    } catch {
      sessionStorage.removeItem(this.storageKey);
      return null;
    }
  }
}
