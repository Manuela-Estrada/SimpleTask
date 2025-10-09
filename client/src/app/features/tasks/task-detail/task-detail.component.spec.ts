import { ComponentFixture, TestBed } from '@angular/core/testing';
import { TaskDetailComponent } from './task-detail.component';
import { TaskDto, TasksService } from '../../../core/services/task.service';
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

describe('TaskDetailComponent (RouterHarness)', () => {
  let mockTasksService: jest.Mocked<TasksService>;
  let mockUsersService: jest.Mocked<UsersService>;
  let mockAuthService: jest.Mocked<AuthService>;
  let generalFixture: ComponentFixture<TaskDetailComponent>;
  let component: TaskDetailComponent;

  const mockTask: TaskDto = {
		taskId: 'task123',
		title: 'Sample Task',
		description: 'Do something',
		status: 'Todo',
		dueDate: '2025-10-06',
		assignedToId: 'u1',
		tags: [{ name: 'Feature', color: 'Blue' }],
		createdById: 'user123',
		boardId: 'board456'
	};

  const mockMembers = [
    { userId: 'u1', username: 'Alice', email: 'alice@test.com' },
    { userId: 'u2', username: 'Bob', email: 'bob@test.com' },
  ];

  beforeEach(async () => {
    mockTasksService = {
      getById: jest.fn(),
      update: jest.fn(),
      delete: jest.fn(),
    } as any;

    mockUsersService = {
      getUsersByOrganization: jest.fn(),
    } as any;

    mockAuthService = {
      getUserId: jest.fn().mockReturnValue('user123'),
    } as any;

    await TestBed.configureTestingModule({
      imports: [TaskDetailComponent],
      providers: [
        { provide: TasksService, useValue: mockTasksService },
        { provide: UsersService, useValue: mockUsersService },
        { provide: AuthService, useValue: mockAuthService },
        provideRouter([
          { path: 'org/:orgId/board/:boardId/task/:taskId', component: TaskDetailComponent },
          { path: 'org/:orgId/board/:boardId', component: MockBoardPage },
        ]),
        provideHttpClient(withInterceptorsFromDi()),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    generalFixture = TestBed.createComponent(TaskDetailComponent);
    component = generalFixture.componentInstance;
  });

  afterEach(() => jest.clearAllMocks());

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should load task and members on init', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl(
      '/org/org123/board/board456/task/task123',
      TaskDetailComponent
    );

    // esperar a que se completen las suscripciones
    await Promise.resolve();
    harness.fixture.detectChanges();

    expect(fixture.orgId).toBe('org123');
    expect(fixture.boardId).toBe('board456');
    expect(fixture.taskId).toBe('task123');
    expect(mockTasksService.getById).toHaveBeenCalledWith('task123');
    expect(mockUsersService.getUsersByOrganization).toHaveBeenCalledWith('org123');
    expect(fixture.title).toBe('Sample Task');
  });

  it('should enter edit mode and populate fields', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    await Promise.resolve();
    harness.fixture.detectChanges();

    fixture.toggleEdit();

    expect(fixture.isEditing).toBe(true);
    expect(fixture.title).toBe('Sample Task');
    expect(fixture.description).toBe('Do something');
  });

  it('should show error if title is empty on save', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    fixture.toggleEdit();
    fixture.title = '';
    await fixture.saveTask();

    expect(fixture.errorMessage).toContain('Title is required');
    expect(mockTasksService.update).not.toHaveBeenCalled();
  });

  it('should update task successfully', async () => {
    mockTasksService.update.mockReturnValue(of({}));
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    fixture.toggleEdit();
    fixture.title = 'Updated Task';
    await fixture.saveTask();

    expect(mockTasksService.update).toHaveBeenCalledWith(
      'task123',
      expect.objectContaining({ title: 'Updated Task' })
    );
    expect(fixture.isEditing).toBe(false);
  });

  it('should handle backend validation errors on update', async () => {
    const backendError = { error: { errors: { Title: ['Too short'] } } };
    mockTasksService.update.mockReturnValue(throwError(() => backendError));
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    fixture.toggleEdit();
    fixture.title = 'Bad';
    await fixture.saveTask();

    expect(fixture.errorMessage).toContain('Title: Too short');
  });

  it('should delete task and navigate back', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));
    mockTasksService.delete.mockReturnValue(of({}));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    jest.spyOn(window, 'confirm').mockReturnValue(true);
    const routerSpy = jest.spyOn(fixture['router'], 'navigate');

    await fixture.deleteTask();

    expect(mockTasksService.delete).toHaveBeenCalledWith(
      'task123',
      expect.objectContaining({ requestingUserId: 'user123' })
    );
    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board456']);
  });

  it('should handle tag add/remove and color selection', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    fixture.newTagName = 'Bug';
    fixture.newTagColor = 'Red';
    fixture.addTag();

    expect(fixture.tags.length).toBe(1);
    expect(fixture.tags[0]).toEqual({ name: 'Bug', color: 'Red' });

    fixture.removeTag(0);
    expect(fixture.tags.length).toBe(0);

    fixture.toggleColorPicker();
    expect(fixture.showColorPicker).toBe(true);

    fixture.selectColor('Green');
    expect(fixture.newTagColor).toBe('Green');
    expect(fixture.showColorPicker).toBe(false);
  });

  it('should load members correctly', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    await Promise.resolve();
    harness.fixture.detectChanges();

    expect(fixture.members.length).toBe(2);
  });

  it('should cancel edit and restore original task data', async () => {
    mockTasksService.getById.mockReturnValue(of(mockTask));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    fixture.toggleEdit();
    fixture.title = 'Modified title';
    fixture.cancelEdit();

    await Promise.resolve();
    harness.fixture.detectChanges();

    expect(fixture.isEditing).toBe(false);
    expect(fixture.title).toBe('Sample Task');
    expect(fixture.errorMessage).toBe('');
  });

  it('should navigate back when goBack() is called', async () => {
    const harness = await RouterTestingHarness.create();
    const fixture = await harness.navigateByUrl('/org/org123/board/board456/task/task123', TaskDetailComponent);

    const routerSpy = jest.spyOn(fixture['router'], 'navigate');
    fixture.goBack();

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board456']);
  });
});
