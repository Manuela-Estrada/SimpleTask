import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CreateTaskComponent } from './create-task.component';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { TasksService } from '../../../core/services/task.service';
import { UsersService } from '../../../core/services/user.service';
import { AuthService } from '../../../core/services/auth.service';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

describe('CreateTaskComponent', () => {
  let component: CreateTaskComponent;
  let fixture: ComponentFixture<CreateTaskComponent>;

  let mockRoute: any;
  let router: Router;
  let mockTasksService: jest.Mocked<TasksService>;
  let mockUsersService: jest.Mocked<UsersService>;
  let mockAuthService: jest.Mocked<AuthService>;

  beforeEach(async () => {
    mockRoute = {
      snapshot: {
        paramMap: new Map([
          ['orgId', 'org123'],
          ['boardId', 'board456']
        ])
      }
    };

    mockTasksService = {
      create: jest.fn()
    } as any;

    mockUsersService = {
      getUsersByOrganization: jest.fn().mockReturnValue(of([
        { userId: 'u1', username: 'Alice', email: 'alice@test.com' },
        { userId: 'u2', username: 'Bob', email: 'bob@test.com' }
      ]))
    } as any;

    mockAuthService = {
      getUserId: jest.fn().mockReturnValue('user123')
    } as any;

    await TestBed.configureTestingModule({
      imports: [CreateTaskComponent],
      providers: [
        { provide: ActivatedRoute, useValue: mockRoute },
        { provide: TasksService, useValue: mockTasksService },
        { provide: UsersService, useValue: mockUsersService },
        { provide: AuthService, useValue: mockAuthService },
        provideRouter([
          { path: 'org/:orgId/board/:boardId', component: CreateTaskComponent }
        ]),
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CreateTaskComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load orgId and boardId from route', () => {
    expect(component.orgId).toBe('org123');
    expect(component.boardId).toBe('board456');
  });

  it('should load organization members on init', () => {
    expect(mockUsersService.getUsersByOrganization).toHaveBeenCalledWith('org123');
    expect(component.members.length).toBe(2);
  });

  it('should add a tag when valid name is provided', () => {
    component.newTagName = 'Urgent';
    component.newTagColor = 'Red';
    component.addTag();
    expect(component.tags.length).toBe(1);
    expect(component.tags[0]).toEqual({ name: 'Urgent', color: 'Red' });
  });

  it('should not add a tag when name is empty', () => {
    component.newTagName = ' ';
    component.addTag();
    expect(component.tags.length).toBe(0);
  });

  it('should remove a tag', () => {
    component.tags = [{ name: 'Bug', color: 'Blue' }];
    component.removeTag(0);
    expect(component.tags.length).toBe(0);
  });

  it('should toggle color picker', () => {
    component.showColorPicker = false;
    component.toggleColorPicker();
    expect(component.showColorPicker).toBe(true);
  });

  it('should select color and close picker', () => {
    component.showColorPicker = true;
    component.selectColor('Green');
    expect(component.newTagColor).toBe('Green');
    expect(component.showColorPicker).toBe(false);
  });

  it('should show error if title is empty', () => {
    component.title = ' ';
    component.createTask();
    expect(component.errorMessage).toBe('Title is required');
    expect(mockTasksService.create).not.toHaveBeenCalled();
  });

  it('should call tasksService.create with correct payload', () => {
    component.title = 'New Task';
    component.description = 'Testing';
    component.status = 'ToDo';
    component.dueDate = '2026-10-06';
    component.assignedUserId = 'u1';
    component.tags = [{ name: 'Test', color: 'Blue' }];

    const mockResponse = of({ taskId: 't1' });
    mockTasksService.create.mockReturnValue(mockResponse);

    component.createTask();

    expect(mockTasksService.create).toHaveBeenCalledWith(
      expect.objectContaining({
        title: 'New Task',
        status: 'ToDo',
        createdBy: 'user123',
        boardId: 'board456'
      })
    );
  });

  it('should navigate back after successful task creation', () => {
    component.title = 'Valid Task';
    mockTasksService.create.mockReturnValue(of({taskId: 't1'}));

    const routerSpy = jest.spyOn(router, 'navigate');

    component.createTask();

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board456']);
  });

  it('should handle error on task creation', () => {
    const backendError = {
      error: { errors: { Title: ['Too short'] } }
    };

    mockTasksService.create.mockReturnValue(throwError(() => backendError));

    component.title = 'Bad Task';
    component.createTask();

    expect(component.errorMessage).toContain('Title: Too short');
    expect(component.loading).toBe(false);
  });

  it('should navigate back on cancel()', () => {
    const routerSpy = jest.spyOn(router, 'navigate');
    
    component.cancel();
    expect(routerSpy).toHaveBeenCalledWith(['/org/org123/board/board456']);
  });
});
