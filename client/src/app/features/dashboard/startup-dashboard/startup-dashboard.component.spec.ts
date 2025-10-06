import { ComponentFixture, TestBed } from '@angular/core/testing';

import { StartupDashboardComponent } from './startup-dashboard.component';
import { after } from 'node:test';
import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { provideRouter, Routes } from '@angular/router';
import { By } from '@angular/platform-browser';
import { AuthService } from '../../../core/services/auth.service';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

@Component({
  template: '',
})
class MockComponent {}

describe('StartupDashboardComponent', () => {
  let component: StartupDashboardComponent;

  beforeEach(async () => {
    component = new StartupDashboardComponent();
  });

  afterEach(() => {
    jest.restoreAllMocks();
  });

  describe('Component Initialization', () => {
    it('should create', () => {
      expect(component).toBeTruthy();
    });

    it('should handle image load error and try alternative paths', () => {
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation(() => {});
      const consoleLogSpy = jest.spyOn(console, 'log').mockImplementation(() => {});

      const mockEvent = { target: { src: './assets/invalid-path.png' } } as any;

      component.onImageError(mockEvent);

      expect(consoleErrorSpy).toHaveBeenCalledWith('Image failed to load:', mockEvent);
      expect(consoleLogSpy).toHaveBeenCalledWith('Attempted path:', './assets/invalid-path.png');
      expect(mockEvent.target.src).toBe('assets/images/astronaut.png');
    });

    it ('should handle image load success', () => {
      const consoleLogSpy = jest.spyOn(console, 'log').mockImplementation(() => {});
      const mockEvent = { target: { src: 'assets/images/astronaut.png' } } as any;

      component.onImageLoad(mockEvent);

      expect(consoleLogSpy).toHaveBeenCalledWith('Image loaded successfully:', mockEvent.target.src);
    });
  });
});

describe('StartupDashboardComponent Template', () => {
  let fixture: ComponentFixture<StartupDashboardComponent>;
  let mockAuthService: jest.Mocked<AuthService>;
  let router: Router;

  const appRoutes: Routes = [
    { path: 'create-organization', component: MockComponent },
    { path: 'login', component: MockComponent }
  ];

  beforeEach(async () => {
    mockAuthService = {
      getUserId: jest.fn()
    } as any;

    await TestBed.configureTestingModule({
    imports: [
      StartupDashboardComponent,
      MockComponent
    ],
    providers: [
      provideHttpClient(),
      provideHttpClientTesting(),
      { provide: AuthService, useValue: mockAuthService },
      provideRouter([
        { path: 'create-organization', component: MockComponent },
        { path: 'login', component: MockComponent }
      ])
    ]
  }).compileComponents();

    fixture = TestBed.createComponent(StartupDashboardComponent);
    router = TestBed.inject(Router);
    fixture.detectChanges();
  });

  it('should render the component correctly', () => {
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('app-header')).toBeTruthy();
    expect(compiled.querySelector('app-sidebar')).toBeTruthy();
    expect(compiled.querySelector('.dashboard-container')).toBeTruthy();
  });

  it('should have a "Create Your First Organization" button', () => {
    const button = fixture.debugElement.query(By.css('button.primary'));
    expect(button).toBeTruthy();
    expect(button.nativeElement.textContent).toContain('Create Your First Organization');
  });

  it('should have the correct routerLink for "Create Your First Organization" button', () => {
    const button = fixture.debugElement.query(By.css('button.cta-button.primary'));
    expect(button).toBeTruthy();

    // Check that the button has the correct routerLink directive
    const routerLinkDirective = button.attributes['ng-reflect-router-link'];
    expect(routerLinkDirective).toBe('/create-organization');
  });
});