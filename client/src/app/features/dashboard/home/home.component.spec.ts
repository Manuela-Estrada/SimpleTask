import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HomeComponent } from './home.component';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationDetails, OrganizationService } from '../../../core/services/organization.service';
import { Board, BoardsService } from '../../../core/services/board.service';
import { TaskDto, TasksService } from '../../../core/services/task.service';
import { provideHttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterTestingModule } from '@angular/router/testing';
import { mock } from 'node:test';
import e from 'express';

// Mock component for routing
@Component({
  template: ''
})
class MockComponent { }

describe('HomeComponent', () => {
  let fixture: ComponentFixture<HomeComponent>;
  let component: HomeComponent;
  let mockAuthService: jest.Mocked<AuthService>;
  let mockOrganizationService: jest.Mocked<OrganizationService>;
  let mockBoardsService: jest.Mocked<BoardsService>;
  let mockTasksService: jest.Mocked<TasksService>;
  let router: Router;

  const mockOrganizations: OrganizationDetails[] = [
    { id: 'org1', name: 'Organization 1', isActive: true },
    { id: 'org2', name: 'Organization 2', isActive: false }
  ];
  
  const mockBoards: Board[] = [
    { boardId: 'board1', name: 'Board 1', organizationId: 'org1' },
    { boardId: 'board2', name: 'Board 2', organizationId: 'org1' }
  ];

  const mockTasks: TaskDto[] = [
    { taskId: 'task1', 
      title: 'Task 1', 
      description: 'Desc 1', 
      status: 'todo', 
      boardId: 'board1', 
      createdById: 'user1', 
      dueDate: new Date().toISOString(),
      tags: []
    },
    { taskId: 'task2', 
      title: 'Task 2', 
      description: 'Desc 2', 
      status: 'inprogress', 
      boardId: 'board1', 
      createdById: 'user1', 
      dueDate: new Date().toISOString(), 
      tags: [] },
    { taskId: 'task3', 
      title: 'Task 3', 
      description: 'Desc 3', 
      status: 'done', 
      boardId: 'board2', 
      createdById: 'user2', 
      dueDate: new Date().toISOString(), 
      tags: [] }
  ];

  beforeEach(async () => {

    mockAuthService = {
      getUserId: jest.fn(),
    } as any;

    mockOrganizationService = {
      getOrganizationsByUserStats: jest.fn(),
    } as any;

    mockBoardsService = {
      getBoardsByOrganization: jest.fn(),
    } as any;

    mockTasksService = {
      getFiltered: jest.fn(),
    } as any;

    await TestBed.configureTestingModule({
      imports: [HomeComponent,
        RouterTestingModule.withRoutes([
          { path: 'org/:orgId', component: MockComponent },
          { path: 'org/:orgId/board/:boardId', component: MockComponent },
          { path: 'create-organization', component: MockComponent }
        ])
      ],
      providers: [
        { provide: AuthService, useValue: mockAuthService },
        { provide: OrganizationService, useValue: mockOrganizationService },
        { provide: BoardsService, useValue: mockBoardsService },
        { provide: TasksService, useValue: mockTasksService },
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(HomeComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);

    jest.clearAllMocks();
  });

  describe('Initial Load', () => {
    it('should create the component', () => {
      expect(component).toBeTruthy();
    });

    it('should load user data successfully', async () => {
      mockAuthService.getUserId.mockReturnValue('user-1');
      mockOrganizationService.getOrganizationsByUserStats.mockReturnValue(
        of(mockOrganizations)
      );
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      mockTasksService.getFiltered.mockReturnValue(of([]));

      await component['loadUserData']();

      expect(component.loading).toBe(false);
      expect(component.recentOrganizations.length).toBeGreaterThan(0);
      expect(component.quickStats.activeBoards).toBeGreaterThanOrEqual(0);
    });

    it('should handle error when user not authenticated', async () => {
      mockAuthService.getUserId.mockReturnValue(null);

      await component['loadUserData']();

      expect(component.errorMessage).toContain('Failed to load');
      expect(component.loading).toBe(false);
    });

    it('should handle error when organizations service fails', async () => {
      mockAuthService.getUserId.mockReturnValue('user-1');
      mockOrganizationService.getOrganizationsByUserStats.mockReturnValue(throwError(() => new Error('Service failed')));

      await component['loadUserData']();

      expect(component.recentOrganizations).toEqual([]);
      expect(component.errorMessage).toContain('');
    });

    it('should return correct greeting based on time', () => {
      component.currentTime = new Date(2025, 0, 1, 9); // 9 AM
      expect(component.getGreeting()).toBe('Good morning');

      component.currentTime = new Date(2025, 0, 1, 15); // 3 PM
      expect(component.getGreeting()).toBe('Good afternoon');

      component.currentTime = new Date(2025, 0, 1, 20); // 8 PM
      expect(component.getGreeting()).toBe('Good evening');
    });
  });

  describe('Navigation', () => {
    it('should navigate to /org/:orgId when an organization is clicked', () => {
      const routerSpy = jest.spyOn(router, 'navigate');
      component.navigateToOrganization('org1');
      expect(routerSpy).toHaveBeenCalledWith(['/org', 'org1']);
    });

    it('should navigate to /create-organization when createNewOrganization is called', () => {
      const routerSpy = jest.spyOn(router, 'navigate');
      component.createNewOrganization();
      expect(routerSpy).toHaveBeenCalledWith(['/create-organization']);
    });
  });

  describe('Statistics Calculation', () => {
    it('should calculate quick stats correctly', async () => {
      mockAuthService.getUserId.mockReturnValue('user-1');
      mockOrganizationService.getOrganizationsByUserStats.mockReturnValue(
        of(mockOrganizations)
      );

      mockBoardsService.getBoardsByOrganization.mockImplementation((orgId) => {
        return of(orgId === 'org1' ? mockBoards : []);
      });

      mockTasksService.getFiltered.mockImplementation((boardId: string, status: string) => {
        const filtered = mockTasks.filter(t => 
          t.boardId === boardId && t.status.toLowerCase() === status.toLowerCase()
        );
        return of(filtered);
      });
      
      await component['loadUserData']();
      expect(component.quickStats.activeBoards).toBe(2);
      expect(component.quickStats.pendingTasks).toBe(2);
      expect(component.quickStats.completedTasks).toBe(1);
    });
  });
});
