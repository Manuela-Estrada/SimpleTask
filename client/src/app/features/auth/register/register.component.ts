import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule, FormBuilder, Validators, FormGroup } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';

import { FormControl } from '@angular/forms';
import { Router, RouterLink, RouterModule } from '@angular/router';

interface RegisterForm {
  email: FormControl<string>;
  username: FormControl<string>;
  password: FormControl<string>;
}

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, ReactiveFormsModule, RouterModule],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent {
  form : FormGroup;
  loading = false;
  successMessage = '';
  errorMessage = '';
  router = inject(Router);

  constructor(private fb: FormBuilder, private authService: AuthService) {
    this.form = this.fb.group<RegisterForm>({
      email: this.fb.control('', { validators: [Validators.required, Validators.email], nonNullable: true }),
      username: this.fb.control('', { validators: [Validators.required, Validators.minLength(3)], nonNullable: true }),
      password: this.fb.control('', { validators: [Validators.required, Validators.minLength(6)], nonNullable: true }),
    });

      this.form.valueChanges.subscribe(() => {
      this.errorMessage = '';
    });
  }

  onSubmit() {

    this.successMessage = '';
    this.errorMessage = '';

    if (this.form.valid) {
      this.loading = true;
      const { email, username, password } = this.form.getRawValue();

      this.authService.register(email, username, password).subscribe({
        next: (res) => {
          this.successMessage = 'User registered successfully';
          this.loading = false;
          console.log('New user ID:', res.userId);
          this.router.navigate(['/login']); 
        },
        error: (err) => {
          this.loading = false;
          if (err.error?.errors) {
            this.errorMessage = Object.values(err.error.errors).flat().join(', ');
          } else if (err.error?.title) {
            this.errorMessage = err.error.title;
          } else {
            this.errorMessage = 'Error registering user';
          }

          console.error('Error from backend:', err);
        },
      });
    } else {
      this.errorMessage = 'The form is invalid';
    }
  }
}
