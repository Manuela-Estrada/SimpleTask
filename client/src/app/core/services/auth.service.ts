import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';

export interface JwtPayload {
  sub: string; // el userId está en "sub" en tu backend
  email: string;
  username: string;
  org?: string[];
  exp: number;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  baseUrl = 'https://localhost:7262/api'; // cambiar por env

  private isBrowser(): boolean {
    return typeof window !== 'undefined' && typeof localStorage !== 'undefined';
  }

  login(email: string, password: string): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.baseUrl}/Auth/login`, { email, password })
      .pipe(
        tap(res => {
          if (this.isBrowser()) {
            localStorage.setItem('token', res.token);
          }
        })
      );
  }

  register(email: string, username: string, password: string): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.baseUrl}/Users/register`,
      { email,
        username,
        password
      }).pipe(
        tap(res => {
          if (this.isBrowser()) {
            localStorage.setItem('token', res.token);
          }
        })
      );
  }

  logout() {
    if (!this.isBrowser()) {
      localStorage.removeItem('token');
    }
    this.router.navigate(['/Auth/login']);
  }

  getToken(): string | null {
    if (!this.isBrowser()) return null;
    return localStorage.getItem('token');
  }

  private decodeToken(): JwtPayload | null {
    const token = this.getToken();
    if (!token) return null;

    try {
      const payloadBase64 = token.split('.')[1];
      const payloadJson = atob(payloadBase64.replace(/-/g, '+').replace(/_/g, '/'));
      return JSON.parse(payloadJson);
    } catch (e) {
      console.error('Error decoding token', e);
      return null;
    }
  }

  private isTokenExpired(): boolean {
    const payload = this.decodeToken();
    if (!payload?.exp) return true; // si no hay exp, lo tratamos como inválido
    const now = Math.floor(Date.now() / 1000);
    return payload.exp < now;
  }

  isLoggedIn(): boolean {
    if (!this.getToken()) return false;
    if (this.isTokenExpired()) {
      this.logout();
      return false;
    }
    return true;
  }

  getUserId(): string | null {
    return this.decodeToken()?.sub ?? null;
  }

  getEmail(): string | null {
    return this.decodeToken()?.email ?? null;
  }

  getOrganizations(): string[] {
    const payload = this.decodeToken();
    if (!payload) return [];
    const org = payload['org'];
    if (!org) return [];
    return Array.isArray(org) ? org : [org];
  }
}
