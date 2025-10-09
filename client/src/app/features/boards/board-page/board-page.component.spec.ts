import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BoardPageComponent } from './board-page.component';
import { provideRouter, Router } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { of, throwError } from 'rxjs';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TaskDto, TasksService, TAG_COLORS } from '../../../core/services/task.service';
import { UsersService, UserDto } from '../../../core/services/user.service';
import { CdkDragDrop } from '@angular/cdk/drag-drop';
import { convertToParamMap } from '@angular/router';

@Component({
  template: '',
})
class MockComponent {}

describe('BoardPageComponent', () => {
  let component: BoardPageComponent;
  let fixture: ComponentFixture<BoardPageComponent>;
  let mockTasksService: jest.Mocked<TasksService>;
  let mockUsersService: jest.Mocked<UsersService>;
  let router: Router;

  const mockTasks: TaskDto[] = [
    { taskId: '1', title: 'Task 1', status: 'ToDo', tags: [], createdByName: 'User1' } as any,
    { taskId: '2', title: 'Task 2', status: 'Done', tags: [], createdByName: 'User2' } as any,
  ];

  const mockMembers: UserDto[] = [
    { userId: 'u1', username: 'Alice', email: 'alice@test.com' },
    { userId: 'u2', username: 'Bob', email: 'bob@test.com' },
  ];

  beforeEach(async () => {
    mockTasksService = {
      getFiltered: jest.fn(),
      updateStatus: jest.fn(),
    } as any;

    mockUsersService = {
      getUsersByOrganization: jest.fn(),
    } as any;

    await TestBed.configureTestingModule({
      imports: [BoardPageComponent],
      providers: [
        { provide: TasksService, useValue: mockTasksService },
        { provide: UsersService, useValue: mockUsersService },
        {
          provide: ActivatedRoute,
          useValue: {
            snapshot: {
              paramMap: {
                get: (key: string) => {
                  if (key === 'orgId') return 'org123';
                  if (key === 'boardId') return 'board123';
                  return null;
                },
              },
            },
          },
        },
        provideRouter([
          { path: 'org/:orgId/board/:boardId/create-task', component: MockComponent },
          { path: 'org/:orgId/board/:boardId/task/:taskId', component: MockComponent },
        ]),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(BoardPageComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);

    jest.clearAllMocks();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should initialize orgId and boardId on init', async () => {
    mockTasksService.getFiltered.mockReturnValue(of([]));
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    await component.ngOnInit();

    expect(component.orgId).toBe('org123');
    expect(component.boardId).toBe('board123');
    expect(mockTasksService.getFiltered).toHaveBeenCalled();
    expect(mockUsersService.getUsersByOrganization).toHaveBeenCalledWith('org123');
  });

  it('should handle loadTasks success', async () => {
    mockTasksService.getFiltered.mockReturnValue(of(mockTasks));

    await component.loadTasks();

    expect(component.tasks.length).toBeGreaterThan(0);
    expect(component.loading).toBe(false);
    expect(component.errorMessage).toBe('');
  });

  it('should handle loadTasks error', async () => {
    mockTasksService.getFiltered.mockReturnValue(throwError(() => new Error('fail')));

    await component.loadTasks();

    expect(component.errorMessage).toBe('Error loading tasks');
    expect(component.loading).toBe(false);
  });

  it('should load members successfully', async () => {
    mockUsersService.getUsersByOrganization.mockReturnValue(of(mockMembers));

    await component.loadMembers();

    expect(component.members.length).toBe(2);
  });

  it('should navigate to create-task', () => {
    const routerSpy = jest.spyOn(router, 'navigate');
    component.orgId = 'org123';
    component.boardId = 'board123';

    component.createTask();

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board123', 'create-task']);
  });

  it('should navigate to task view', () => {
    const routerSpy = jest.spyOn(router, 'navigate');
    component.orgId = 'org123';
    component.boardId = 'board123';

    component.viewTask('task1');

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'board123', 'task', 'task1']);
  });

  it('should toggle user filter visibility', () => {
    component.toggleUserFilter();
    expect(component.showUserFilter).toBe(true);
  });

  it('should apply and clear user filter', async () => {
    mockTasksService.getFiltered.mockReturnValue(of([]));
    component.selectedUserId = 'u1';
    await component.applyUserFilter();
    expect(component.showUserFilter).toBe(false);

    await component.clearUserFilter();
    expect(component.selectedUserId).toBeNull();
  });

  it('should return correct member name', () => {
    component.members = mockMembers;
    expect(component.getMemberName('u1')).toBe('Alice');
    expect(component.getMemberName(null)).toBe('All Members');
    expect(component.getMemberName('unknown')).toBe('Unknown User');
  });

  it('should get correct tag color', () => {
    const color = TAG_COLORS[0];
    expect(component.getTagColor(color.value)).toBe(color.hex);
    expect(component.getTagColor('nonexistent')).toBe('#6b7280');
  });

  it('should apply and clear tag filter', async () => {
    mockTasksService.getFiltered.mockReturnValue(of([]));

    component.tagFilter = 'bug';
    await component.applyTagFilter();
    expect(component.showTagFilter).toBe(false);

    await component.clearTagFilter();
    expect(component.tagFilter).toBe('');
  });

  it('should handle Enter key for tag filter', async () => {
    const spy = jest.spyOn(component, 'applyTagFilter');
    const event = new KeyboardEvent('keyup', { key: 'Enter' });

    await component.onTagFilterKeyup(event);

    expect(spy).toHaveBeenCalled();
  });

  it('should update task status on drag drop success', async () => {
    const mockTask = { taskId: '1', title: 'Task 1', status: 'ToDo' } as TaskDto;
    mockTasksService.updateStatus.mockReturnValue(of({}));

    const event = {
      item: { data: mockTask },
      previousContainer: { data: [mockTask], id: 'dropList-ToDo' },
      container: { data: [], id: 'dropList-Done' },
      previousIndex: 0,
      currentIndex: 0,
    } as unknown as CdkDragDrop<TaskDto[]>;

    await component.onTaskDrop(event, 'Done');

    expect(mockTasksService.updateStatus).toHaveBeenCalledWith('1', {
      taskId: '1',
      status: 'Done',
    });
  });

  it('should revert task on update error', async () => {
    const mockTask = { taskId: '1', title: 'Task 1', status: 'ToDo' } as TaskDto;
    mockTasksService.updateStatus.mockReturnValue(throwError(() => new Error('fail')));

    const event = {
      item: { data: mockTask },
      previousContainer: { data: [mockTask], id: 'dropList-ToDo' },
      container: { data: [], id: 'dropList-Done' },
      previousIndex: 0,
      currentIndex: 0,
    } as unknown as CdkDragDrop<TaskDto[]>;

    await component.onTaskDrop(event, 'Done');

    expect(mockTask.status).toBe('ToDo'); // reverted
  });
});
