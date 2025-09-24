import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  baseUrl = 'https://localhost:7262/api'; // cambiar por env

  login(email: string, password: string): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.baseUrl}/Auth/login`, { email, password })
      .pipe(
        tap(res => {
          localStorage.setItem('token', res.token);
        })
      );
  }

  register(email: string, username: string, password: string): Observable<{ userId: string}> {
    return this.http.post<{ userId: string }>(`${this.baseUrl}/Users/register`, 
      { email, 
        username, 
        password 
      });
  }

  logout() {
    localStorage.removeItem('token');
    this.router.navigate(['/Auth/login']);
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
}
