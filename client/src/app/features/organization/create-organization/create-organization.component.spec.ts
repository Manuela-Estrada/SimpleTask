import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CreateOrganizationComponent } from './create-organization.component';
import { ReactiveFormsModule } from '@angular/forms';
import { of, throwError } from 'rxjs';
import { provideRouter, Router } from '@angular/router';
import { OrganizationService } from '../../../core/services/organization.service';
import { AuthService } from '../../../core/services/auth.service';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

@Component({
  template: '',
})
class MockComponent {}

describe('CreateOrganizationComponent', () => {
  let component: CreateOrganizationComponent;
  let fixture: ComponentFixture<CreateOrganizationComponent>;
  let mockOrgService: jest.Mocked<OrganizationService>;
  let mockAuthService: jest.Mocked<AuthService>;
  let router: Router;

  beforeEach(async () => {
    mockOrgService = {
      createCollabOrganization: jest.fn(),
    } as any;

    mockAuthService = {
      getUserId: jest.fn(),
    } as any;

    await TestBed.configureTestingModule({
      imports: [ReactiveFormsModule, CreateOrganizationComponent],
      providers: [
        { provide: OrganizationService, useValue: mockOrgService },
        { provide: AuthService, useValue: mockAuthService },
        provideRouter([
          { path: 'home', component: MockComponent },
          { path: 'org/:orgId', component: MockComponent }
        ]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(CreateOrganizationComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
    fixture.detectChanges();
    jest.clearAllMocks();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should add a collaborator', () => {
    component.addCollaborator();
    expect(component.invites.length).toBe(1);
  });

  it('should remove a collaborator', () => {
    component.addCollaborator();
    component.removeCollaborator(0);
    expect(component.invites.length).toBe(0);
  });

  it('should not submit if form is invalid', () => {
    component.form.get('name')?.setValue('');
    component.onSubmit();
    expect(mockOrgService.createCollabOrganization).not.toHaveBeenCalled();
  });

  it('should set error message if user not authenticated', () => {
    component.form.get('name')?.setValue('Test Org');
    mockAuthService.getUserId.mockReturnValue(null);

    component.onSubmit();

    expect(component.errorMessage).toBe('User not authenticated');
    expect(mockOrgService.createCollabOrganization).not.toHaveBeenCalled();
  });

  it('should call orgService.createCollabOrganization and navigate on success', () => {
    component.form.get('name')?.setValue('My Org');
    mockAuthService.getUserId.mockReturnValue('user123');
    mockOrgService.createCollabOrganization.mockReturnValue(of({ organizationId: 'org123' }));

    const routerSpy = jest.spyOn(router, 'navigate');

    component.onSubmit();

    expect(mockOrgService.createCollabOrganization).toHaveBeenCalledWith({
      ownerId: 'user123',
      name: 'My Org',
      invites: [],
    });

    expect(component.successMessage).toContain('Organization created! ID: org123');
    expect(routerSpy).toHaveBeenCalledWith(['/org/org123']);
    expect(component.loading).toBe(false);
  });

  it('should handle backend error correctly', () => {
    component.form.get('name')?.setValue('Fail Org');
    mockAuthService.getUserId.mockReturnValue('user123');

    const backendError = {
      error: {
        errors: {
          Name: ['Name already exists'],
        },
      },
    };

    mockOrgService.createCollabOrganization.mockReturnValue(throwError(() => backendError));

    component.onSubmit();

    expect(component.errorMessage).toContain('Name: Name already exists');
    expect(component.loading).toBe(false);
  });

  it('should navigate to /home when cancel is called', () => {
    const routerSpy = jest.spyOn(router, 'navigate');
    component.cancel();
    expect(routerSpy).toHaveBeenCalledWith(['/home']);
  });
});
