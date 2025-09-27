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
          { path: 'startup-dashboard', component: MockComponent },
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

    it('should navigate to startup-dashboard on successful login', () => {
      mockAuthService.login.mockReturnValue(of({ token: 'fake-token' }));
      const consoleSpy = jest.spyOn(console, 'log').mockImplementation();
      const routerSpy = jest.spyOn(router, 'navigate');

      component.onSubmit();

      expect(consoleSpy).toHaveBeenCalledWith('Login success');
      expect(routerSpy).toHaveBeenCalledWith(['/startup-dashboard']);
      
      consoleSpy.mockRestore();
    });

    it('should handle login error and show alert', () => {
      const error = { message: 'Invalid credentials' };
      mockAuthService.login.mockReturnValue(throwError(() => error));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      const alertSpy = jest.spyOn(window, 'alert').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', error);
      expect(alertSpy).toHaveBeenCalledWith('Invalid credentials');
      // Router should not have been called on error
      
      consoleErrorSpy.mockRestore();
      alertSpy.mockRestore();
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
    it('should handle network errors', () => {
      const networkError = new Error('Network error');
      mockAuthService.login.mockReturnValue(throwError(() => networkError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      const alertSpy = jest.spyOn(window, 'alert').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', networkError);
      expect(alertSpy).toHaveBeenCalledWith('Invalid credentials');
      
      consoleErrorSpy.mockRestore();
      alertSpy.mockRestore();
    });

    it('should handle HTTP error responses', () => {
      const httpError = {
        status: 401,
        error: { message: 'Unauthorized' }
      };
      mockAuthService.login.mockReturnValue(throwError(() => httpError));
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      const alertSpy = jest.spyOn(window, 'alert').mockImplementation();

      component.onSubmit();

      expect(consoleErrorSpy).toHaveBeenCalledWith('Login failed', httpError);
      expect(alertSpy).toHaveBeenCalledWith('Invalid credentials');
      
      consoleErrorSpy.mockRestore();
      alertSpy.mockRestore();
    });
  });
});
