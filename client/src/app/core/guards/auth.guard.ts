import { Injectable, inject } from '@angular/core';
import { CanActivate, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  private auth = inject(AuthService);
  private router = inject(Router);

  canActivate(): boolean {
    const isLoggedIn = this.auth.isLoggedIn();
    console.log('AuthGuard: isLoggedIn =', isLoggedIn); // Temporary debugging
    
    if (isLoggedIn) {
      return true;
    }
    
    console.log('AuthGuard: Redirecting to login'); // Temporary debugging
    this.router.navigate(['/login']);
    return false;
  }
}
