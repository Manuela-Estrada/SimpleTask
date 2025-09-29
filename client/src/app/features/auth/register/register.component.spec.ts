import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { of, throwError } from 'rxjs';
import { RouterTestingModule } from '@angular/router/testing';
import { By } from '@angular/platform-browser';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { RegisterComponent } from './register.component';
import { AuthService } from '../../../core/services/auth.service';

// Mock component for routing
@Component({
  template: ''
})
class MockComponent { }

describe('RegisterComponent', () => {
  let component: RegisterComponent;
  let fixture: ComponentFixture<RegisterComponent>;
  let mockAuthService: jest.Mocked<AuthService>;
  let router: Router;
  let formBuilder: FormBuilder;

  beforeEach(async () => {
    // Create mock services
    mockAuthService = {
      register: jest.fn()
    } as any;

    await TestBed.configureTestingModule({
      imports: [
        RegisterComponent,
        ReactiveFormsModule,
        RouterTestingModule.withRoutes([
          { path: 'startup-dashboard', component: MockComponent },
          { path: 'auth/login', component: MockComponent }
        ])
      ],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        FormBuilder,
        { provide: AuthService, useValue: mockAuthService }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RegisterComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    formBuilder = TestBed.inject(FormBuilder);
    fixture.detectChanges();
  });

  describe('Component Initialization', () => {
    it('should create', () => {
      expect(component).toBeTruthy();
    });

    it('should initialize form with empty values', () => {
      expect(component.form.get('email')?.value).toBe('');
      expect(component.form.get('username')?.value).toBe('');
      expect(component.form.get('password')?.value).toBe('');
    });

    it('should initialize loading state as false', () => {
      expect(component.loading).toBe(false);
    });

    it('should initialize messages as empty strings', () => {
      expect(component.successMessage).toBe('');
      expect(component.errorMessage).toBe('');
    });

    it('should have invalid form initially', () => {
      expect(component.form.valid).toBe(false);
    });
  });

  describe('Form Validation', () => {
    describe('Email validation', () => {
      it('should be invalid when email is empty', () => {
        const emailControl = component.form.get('email');
        emailControl?.setValue('');
        expect(emailControl?.hasError('required')).toBe(true);
      });

      it('should be invalid when email format is incorrect', () => {
        const emailControl = component.form.get('email');
        emailControl?.setValue('invalid-email');
        expect(emailControl?.hasError('email')).toBe(true);
      });

      it('should be valid when email format is correct', () => {
        const emailControl = component.form.get('email');
        emailControl?.setValue('test@example.com');
        expect(emailControl?.valid).toBe(true);
      });
    });

    describe('Username validation', () => {
      it('should be invalid when username is empty', () => {
        const usernameControl = component.form.get('username');
        usernameControl?.setValue('');
        expect(usernameControl?.hasError('required')).toBe(true);
      });

      it('should be invalid when username is less than 3 characters', () => {
        const usernameControl = component.form.get('username');
        usernameControl?.setValue('ab');
        expect(usernameControl?.hasError('minlength')).toBe(true);
      });

      it('should be valid when username is 3 or more characters', () => {
        const usernameControl = component.form.get('username');
        usernameControl?.setValue('abc');
        expect(usernameControl?.valid).toBe(true);
      });
    });

    describe('Password validation', () => {
      it('should be invalid when password is empty', () => {
        const passwordControl = component.form.get('password');
        passwordControl?.setValue('');
        expect(passwordControl?.hasError('required')).toBe(true);
      });

      it('should be invalid when password is less than 6 characters', () => {
        const passwordControl = component.form.get('password');
        passwordControl?.setValue('12345');
        expect(passwordControl?.hasError('minlength')).toBe(true);
      });

      it('should be valid when password is 6 or more characters', () => {
        const passwordControl = component.form.get('password');
        passwordControl?.setValue('123456');
        expect(passwordControl?.valid).toBe(true);
      });
    });

    it('should be valid when all fields are properly filled', () => {
      component.form.patchValue({
        email: 'test@example.com',
        username: 'testuser',
        password: 'password123'
      });
      expect(component.form.valid).toBe(true);
    });
  });

  describe('Template Rendering', () => {
    it('should render email input field', () => {
      const emailInput = fixture.debugElement.query(By.css('input[formControlName="email"]'));
      expect(emailInput).toBeTruthy();
    });

    it('should render username input field', () => {
      const usernameInput = fixture.debugElement.query(By.css('input[formControlName="username"]'));
      expect(usernameInput).toBeTruthy();
    });

    it('should render password input field', () => {
      const passwordInput = fixture.debugElement.query(By.css('input[formControlName="password"]'));
      expect(passwordInput).toBeTruthy();
    });

    it('should render submit button', () => {
      const submitButton = fixture.debugElement.query(By.css('button[type="submit"]'));
      expect(submitButton).toBeTruthy();
    });

    it('should bind form controls to input values', () => {
      const emailInput = fixture.debugElement.query(By.css('input[formControlName="email"]')).nativeElement;
      const usernameInput = fixture.debugElement.query(By.css('input[formControlName="username"]')).nativeElement;
      const passwordInput = fixture.debugElement.query(By.css('input[formControlName="password"]')).nativeElement;

      emailInput.value = 'test@example.com';
      emailInput.dispatchEvent(new Event('input'));
      
      usernameInput.value = 'testuser';
      usernameInput.dispatchEvent(new Event('input'));
      
      passwordInput.value = 'password123';
      passwordInput.dispatchEvent(new Event('input'));

      fixture.detectChanges();

      expect(component.form.get('email')?.value).toBe('test@example.com');
      expect(component.form.get('username')?.value).toBe('testuser');
      expect(component.form.get('password')?.value).toBe('password123');
    });
  });

  describe('Form Submission', () => {
    beforeEach(() => {
      // Set up valid form data
      component.form.patchValue({
        email: 'test@example.com',
        username: 'testuser',
        password: 'password123'
      });
    });

    it('should call AuthService.register with correct data on valid form submit', () => {
      mockAuthService.register.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(mockAuthService.register).toHaveBeenCalledWith('test@example.com', 'testuser', 'password123');
    });

    it('should set loading to true during registration', () => {
      // Use a Subject to control the observable timing
      const { Subject } = require('rxjs');
      const subject = new Subject();
      
      mockAuthService.register.mockReturnValue(subject.asObservable());

      component.onSubmit();

      expect(component.loading).toBe(true);
      
      // Complete the observable
      subject.next({ token: 'fake-token' });
      subject.complete();
    });

    it('should navigate to startup-dashboard on successful registration', () => {
      mockAuthService.register.mockReturnValue(of({ token: 'fake-token' }));
      const routerSpy = jest.spyOn(router, 'navigate');

      component.onSubmit();

      expect(component.successMessage).toBe('User registered successfully');
      expect(component.loading).toBe(false);
      expect(routerSpy).toHaveBeenCalledWith(['/startup-dashboard']);
    });

    it('should handle registration error with validation errors', () => {
      const errorResponse = {
        error: {
          errors: {
            Email: ['Email is already taken'],
            Username: ['Username must be unique']
          }
        }
      };
      mockAuthService.register.mockReturnValue(throwError(() => errorResponse));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(component.loading).toBe(false);
      expect(component.errorMessage).toBe('Email is already taken, Username must be unique');
      expect(consoleErrorSpy).toHaveBeenCalledWith('Error from backend:', errorResponse);
      
      consoleErrorSpy.mockRestore();
    });

    it('should handle registration error with title message', () => {
      const errorResponse = {
        error: {
          title: 'Registration failed'
        }
      };
      mockAuthService.register.mockReturnValue(throwError(() => errorResponse));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(component.loading).toBe(false);
      expect(component.errorMessage).toBe('Registration failed');
      expect(consoleErrorSpy).toHaveBeenCalledWith('Error from backend:', errorResponse);
      
      consoleErrorSpy.mockRestore();
    });

    it('should handle generic registration error', () => {
      const errorResponse = { error: {} };
      mockAuthService.register.mockReturnValue(throwError(() => errorResponse));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(component.loading).toBe(false);
      expect(component.errorMessage).toBe('Error registering user');
      expect(consoleErrorSpy).toHaveBeenCalledWith('Error from backend:', errorResponse);
      
      consoleErrorSpy.mockRestore();
    });

    it('should not submit when form is invalid', () => {
      // Make form invalid
      component.form.patchValue({
        email: 'invalid-email',
        username: 'ab',
        password: '12345'
      });

      component.onSubmit();

      expect(mockAuthService.register).not.toHaveBeenCalled();
      expect(component.errorMessage).toBe('The form is invalid');
    });

    it('should clear messages when form is submitted', () => {
      component.successMessage = 'Previous success';
      component.errorMessage = 'Previous error';
      mockAuthService.register.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(component.successMessage).toBe('User registered successfully');
      expect(component.errorMessage).toBe('');
    });
  });

  describe('Form Changes', () => {
    it('should clear error message when form values change', () => {
      component.errorMessage = 'Some error';
      
      component.form.get('email')?.setValue('test@example.com');
      
      expect(component.errorMessage).toBe('');
    });
  });

  describe('Loading State', () => {
    it('should show loading state during registration', () => {
      // Use a Subject to control when the observable completes
      const { Subject } = require('rxjs');
      const subject = new Subject();
      
      mockAuthService.register.mockReturnValue(subject.asObservable());
      
      component.form.patchValue({
        email: 'test@example.com',
        username: 'testuser',
        password: 'password123'
      });

      component.onSubmit();
      
      expect(component.loading).toBe(true);
      
      // Complete the observable to clean up
      subject.next({ token: 'fake-token' });
      subject.complete();
    });
  });

  describe('Error Message Display', () => {
    it('should handle complex error structure', () => {
      const errorResponse = {
        error: {
          errors: {
            Email: ['Email is required', 'Email format is invalid'],
            Password: ['Password too weak']
          }
        }
      };
      
      component.form.patchValue({
        email: 'test@example.com',
        username: 'testuser',
        password: 'password123'
      });

      mockAuthService.register.mockReturnValue(throwError(() => errorResponse));

      component.onSubmit();

      expect(component.errorMessage).toBe('Email is required, Email format is invalid, Password too weak');
    });
  });
});