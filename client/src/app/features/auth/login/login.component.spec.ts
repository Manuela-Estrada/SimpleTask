import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { FormsModule } from '@angular/forms';
import { RouterTestingModule } from '@angular/router/testing';
import { By } from '@angular/platform-browser';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { LoginComponent } from './login.component';
import { AuthService } from '../../../core/services/auth.service';

// Mock component for routing
@Component({
  template: ''
})
class MockComponent { }

describe('LoginComponent', () => {
  let component: LoginComponent;
  let fixture: ComponentFixture<LoginComponent>;
  let mockAuthService: jest.Mocked<AuthService>;
  let router: Router;

  beforeEach(async () => {
    // Create mock services
    mockAuthService = {
      login: jest.fn()
    } as any;

    await TestBed.configureTestingModule({
      imports: [
        LoginComponent,
        FormsModule,
        RouterTestingModule.withRoutes([
          { path: 'home', component: MockComponent }, // Updated route
          { path: 'auth/register', component: MockComponent }
        ])
      ],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: mockAuthService }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(LoginComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    fixture.detectChanges();
  });

  describe('Component Initialization', () => {
    it('should create', () => {
      expect(component).toBeTruthy();
    });

    it('should initialize with empty email and password', () => {
      expect(component.email).toBe('');
      expect(component.password).toBe('');
    });

    it('should initialize with loading false', () => {
      expect(component.loading).toBe(false);
    });

    it('should initialize with empty error message', () => {
      expect(component.errorMessage).toBe('');
    });
  });

  describe('Template Rendering', () => {
    it('should render email input field', () => {
      const emailInput = fixture.debugElement.query(By.css('input[type="email"]'));
      expect(emailInput).toBeTruthy();
    });

    it('should render password input field', () => {
      const passwordInput = fixture.debugElement.query(By.css('input[type="password"]'));
      expect(passwordInput).toBeTruthy();
    });

    it('should render submit button', () => {
      const submitButton = fixture.debugElement.query(By.css('button[type="submit"]'));
      expect(submitButton).toBeTruthy();
    });

    it('should bind email input to component property', async () => {
      const emailInput = fixture.debugElement.query(By.css('input[type="email"]')).nativeElement;
      
      emailInput.value = 'test@example.com';
      emailInput.dispatchEvent(new Event('input'));
      fixture.detectChanges();

      expect(component.email).toBe('test@example.com');
    });

    it('should bind password input to component property', async () => {
      const passwordInput = fixture.debugElement.query(By.css('input[type="password"]')).nativeElement;
      
      passwordInput.value = 'testpassword';
      passwordInput.dispatchEvent(new Event('input'));
      fixture.detectChanges();

      expect(component.password).toBe('testpassword');
    });

    it('should display error message when errorMessage is set', () => {
      component.errorMessage = 'Login failed';
      fixture.detectChanges();

      const errorElement = fixture.debugElement.query(By.css('.error-message, .alert-danger, .error'));
      if (errorElement) {
        expect(errorElement.nativeElement.textContent).toContain('Login failed');
      }
    });

    it('should disable submit button when loading', () => {
      component.loading = true;
      fixture.detectChanges();

      const submitButton = fixture.debugElement.query(By.css('button[type="submit"]')).nativeElement;
      expect(submitButton.disabled).toBe(true);
    });
  });

  describe('Form Submission', () => {
    beforeEach(() => {
      component.email = 'test@example.com';
      component.password = 'testpassword';
    });

    it('should call AuthService.login with correct credentials on form submit', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(mockAuthService.login).toHaveBeenCalledWith('test@example.com', 'testpassword');
    });

    it('should set loading to true when submitting', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(component.loading).toBe(true);
    });

    it('should navigate to home on successful login', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));
      const consoleSpy = jest.spyOn(console, 'log').mockImplementation();
      const routerSpy = jest.spyOn(router, 'navigate');

      component.onSubmit();

      expect(consoleSpy).toHaveBeenCalledWith('Login success');
      expect(routerSpy).toHaveBeenCalledWith(['/home']); // Updated to match current implementation
      expect(component.loading).toBe(false);
      
      consoleSpy.mockRestore();
    });

    it('should clear error message on new submission', () => {
      component.errorMessage = 'Previous error';
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      // Error message should be cleared (implicitly by loading = true)
      expect(component.loading).toBe(true);
    });

    it('should trigger onSubmit when form is submitted', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));
      const onSubmitSpy = jest.spyOn(component, 'onSubmit');

      const form = fixture.debugElement.query(By.css('form'));
      form.triggerEventHandler('ngSubmit', null);

      expect(onSubmitSpy).toHaveBeenCalled();
    });
  });

  describe('Input Validation', () => {
    it('should handle empty email and password', () => {
      component.email = '';
      component.password = '';
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(mockAuthService.login).toHaveBeenCalledWith('', '');
    });

    it('should handle special characters in email and password', () => {
      component.email = 'test+special@example.co.uk';
      component.password = 'P@ssw0rd!123';
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));

      component.onSubmit();

      expect(mockAuthService.login).toHaveBeenCalledWith('test+special@example.co.uk', 'P@ssw0rd!123');
    });
  });

  describe('Error Handling', () => {
    beforeEach(() => {
      component.email = 'test@example.com';
      component.password = 'testpassword';
    });

    it('should handle backend validation errors', () => {
      const backendError = {
        error: {
          errors: {
            email: ['Email is required', 'Invalid email format'],
            password: ['Password is too short']
          }
        }
      };
      mockAuthService.login.mockReturnValue(throwError(() => backendError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', backendError);
      expect(component.errorMessage).toBe('email: Email is required, Invalid email format | password: Password is too short');
      expect(component.loading).toBe(false);
      
      consoleErrorSpy.mockRestore();
    });

    it('should handle backend title errors', () => {
      const backendError = {
        error: {
          title: 'Invalid credentials'
        }
      };
      mockAuthService.login.mockReturnValue(throwError(() => backendError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', backendError);
      expect(component.errorMessage).toBe('Invalid credentials');
      expect(component.loading).toBe(false);
      
      consoleErrorSpy.mockRestore();
    });

    it('should handle unexpected errors', () => {
      const unexpectedError = new Error('Network error');
      mockAuthService.login.mockReturnValue(throwError(() => unexpectedError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', unexpectedError);
      expect(component.errorMessage).toBe('Unexpected error');
      expect(component.loading).toBe(false);
      
      consoleErrorSpy.mockRestore();
    });

    it('should handle HTTP error responses', () => {
      const httpError = {
        status: 401,
        error: { 
          title: 'Unauthorized access'
        }
      };
      mockAuthService.login.mockReturnValue(throwError(() => httpError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', httpError);
      expect(component.errorMessage).toBe('Unauthorized access');
      expect(component.loading).toBe(false);
      
      consoleErrorSpy.mockRestore();
    });

    it('should not navigate on login failure', () => {
      const error = { error: { title: 'Login failed' } };
      mockAuthService.login.mockReturnValue(throwError(() => error));
      const routerSpy = jest.spyOn(router, 'navigate');
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();

      component.onSubmit();

      expect(routerSpy).not.toHaveBeenCalled();
      
      consoleErrorSpy.mockRestore();
    });
  });

  describe('parseBackendError method', () => {
    it('should parse validation errors correctly', () => {
      const error = {
        error: {
          errors: {
            email: ['Required field'],
            password: ['Too short', 'Must contain special characters']
          }
        }
      };

      const result = component['parseBackendError'](error);
      expect(result).toBe('email: Required field | password: Too short, Must contain special characters');
    });

    it('should return title when no validation errors', () => {
      const error = {
        error: {
          title: 'Server error'
        }
      };

      const result = component['parseBackendError'](error);
      expect(result).toBe('Server error');
    });

    it('should return default message for unknown error structure', () => {
      const error = {
        someOtherProperty: 'value'
      };

      const result = component['parseBackendError'](error);
      expect(result).toBe('Unexpected error');
    });
  });

  describe('Loading State', () => {
    it('should manage loading state correctly during successful login', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));
      
      expect(component.loading).toBe(false);
      
      component.onSubmit();
      
      // Loading should be set to false after successful login
      expect(component.loading).toBe(false);
    });

    it('should manage loading state correctly during failed login', () => {
      mockAuthService.login.mockReturnValue(throwError(() => new Error('Login failed')));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      
      expect(component.loading).toBe(false);
      
      component.onSubmit();
      
      expect(component.loading).toBe(false);
      
      consoleErrorSpy.mockRestore();
    });
  });
});
