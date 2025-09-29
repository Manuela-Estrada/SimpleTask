import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent {
  email = '';
  password = '';
  loading = false;
  errorMessage = '';

  private authService = inject(AuthService);
  private router = inject(Router);

  private parseBackendError(err: any): string {
    if (err.error && err.error.errors) {
      const errors = err.error.errors;
      return Object.keys(errors)
        .map(field => `${field}: ${errors[field].join(', ')}`)
        .join(' | ');
    }
    return err.error?.title || 'Unexpected error';
  }

  onSubmit() {
    this.loading = true;
    this.authService.login(this.email, this.password).subscribe({
      next: () => {
        console.log('Login success');
        this.loading = false;
        this.router.navigate(['/startup-dashboard']); // 👈 redirige a tu dashboard
      },
      error: (err) => {
        console.error('Login failed', err);
        this.errorMessage = this.parseBackendError(err);
        this.loading = false;
      }
    });
  }
}
