import { HttpClient } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { tap } from "rxjs";


@Injectable({
    providedIn: 'root'
})
export class AuthService {
    readonly baseUrl: string = 'http://localhost:4000'; // URL of the mock server

    readonly http = inject(HttpClient);

    login(email: string, password: string) {
    return this.http.post<{ token: string }>(`${this.baseUrl}/Auth/login`, { email, password })
        .pipe(
            tap(response => {
            localStorage.setItem('token', response.token);
            })
        );
    }

    logout() {
        localStorage.removeItem('token');
    }

    getToken(): string | null {
        return localStorage.getItem('token');
    }

    isLoggedIn(): boolean {
        return !!this.getToken();
    }
}