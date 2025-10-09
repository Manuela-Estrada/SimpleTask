import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CreateTaskComponent } from './create-task.component';
import { TasksService } from '../../../core/services/task.service';
import { UsersService } from '../../../core/services/user.service';
import { AuthService } from '../../../core/services/auth.service';
import { of, throwError } from 'rxjs';
import { provideRouter } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { provideHttpClient, withInterceptorsFromDi } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Component } from '@angular/core';

@Component({ template: '' })
class MockBoardPage {}

describe('CreateTaskComponent (RouterHarness)', () => {
  let mockTasksService: jest.Mocked<TasksService>;
  let mockUsersService: jest.Mocked<UsersService>;
  let mockAuthService: jest.Mocked<AuthService>;

  beforeEach(async () => {
    mockTasksService = {
      create: jest.fn(),
    } as any;

    mockUsersService = {
      getUsersByOrganization: jest.fn().mockReturnValue(
        of([
          { userId: 'u1', username: 'Alice', email: 'alice@test.com' },
          { userId: 'u2', username: 'Bob', email: 'bob@test.com' },
        ])
      ),
    } as any;

    mockAuthService = {
      getUserId: jest.fn().mockReturnValue('user123'),
    } as any;

    await TestBed.configureTestingModule({
      imports: [CreateTaskComponent],
      providers: [
        { provide: TasksService, useValue: mockTasksService },
        { provide: UsersService, useValue: mockUsersService },
        { provide: AuthService, useValue: mockAuthService },
        provideRouter([
          { path: 'org/:orgId/board/:boardId/create-task', component: CreateTaskComponent },
          { path: 'org/:orgId/board/:boardId', component: MockBoardPage },
        ]),
        provideHttpClient(withInterceptorsFromDi()),
        provideHttpClientTesting(),
      ],
    }).compileComponents();
  });

  afterEach(() => jest.clearAllMocks());

  it('should create component and load org/board IDs', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    expect(fixture.orgId).toBe('org123');
    expect(fixture.boardId).toBe('board456');
    expect(mockUsersService.getUsersByOrganization).toHaveBeenCalledWith('org123');
    expect(fixture.members.length).toBe(2);
  });

  it('should add and remove tags correctly', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    fixture.newTagName = 'Urgent';
    fixture.newTagColor = 'Red';
    fixture.addTag();

    expect(fixture.tags.length).toBe(1);
    expect(fixture.tags[0]).toEqual({ name: 'Urgent', color: 'Red' });

    fixture.removeTag(0);
    expect(fixture.tags.length).toBe(0);
  });

  it('should select color and toggle picker', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    fixture.toggleColorPicker();
    expect(fixture.showColorPicker).toBe(true);

    fixture.selectColor('Green');
    expect(fixture.newTagColor).toBe('Green');
    expect(fixture.showColorPicker).toBe(false);
  });

  it('should show error if title is empty', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    fixture.title = ' ';
    await fixture.createTask();

    expect(fixture.errorMessage).toBe('Title is required');
    expect(mockTasksService.create).not.toHaveBeenCalled();
  });

  it('should create task successfully and navigate back', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    fixture.title = 'New Task';
    fixture.description = 'Testing';
    fixture.status = 'ToDo';
    fixture.assignedUserId = 'u1';
    fixture.dueDate = '2026-10-06';
    fixture.tags = [{ name: 'Feature', color: 'Blue' }];

    mockTasksService.create.mockReturnValue(of({ taskId: 't1' }));

    const routerSpy = jest.spyOn(fixture['router'], 'navigate');
    await fixture.createTask();

    expect(mockTasksService.create).toHaveBeenCalledWith(
      expect.objectContaining({
        title: 'New Task',
        createdBy: 'user123',
        boardId: 'board456',
      })
    );
    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board456']);
  });

  it('should handle backend validation errors', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    const backendError = {
      error: { errors: { Title: ['Too short'] } },
    };
    mockTasksService.create.mockReturnValue(throwError(() => backendError));

    fixture.title = 'Bad';
    await fixture.createTask();

    expect(fixture.errorMessage).toContain('Title: Too short');
    expect(fixture.loading).toBe(false);
  });

  it('should navigate back on cancel()', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/create-task', CreateTaskComponent);

    const routerSpy = jest.spyOn(fixture['router'], 'navigate');
    fixture.cancel();

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board456']);
  });

  it('should load organization members on init', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl(
      '/org/org123/board/board456/create-task',
      CreateTaskComponent
    );

    // Mockear los miembros de la organización
    const mockMembers = [
      { userId: 'u1', username: 'Alice', email: 'alice@test.com' },
      { userId: 'u2', username: 'Bob', email: 'bob@test.com' },
    ];
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    await harness.fixture.whenStable();

    // Detectar cambios
    harness.fixture.detectChanges();

    // Verificar la llamada y los datos
    expect(mockUsersService.getUsersByOrganization).toHaveBeenCalledWith('org123');
    expect(fixture.members.length).toBe(2);
  });
});
