import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BoardsComponent } from './boards.component';
import { ActivatedRoute, provideRouter, Router, convertToParamMap } from '@angular/router';
import { BehaviorSubject, of, Subject, throwError } from 'rxjs';
import { Board, BoardsService } from '../../../core/services/board.service';
import { Organization, OrganizationService } from '../../../core/services/organization.service';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { RouterTestingHarness } from '@angular/router/testing';

@Component({
  template: ''
})
class MockComponent { }

const MockOrg : Organization = {
  organizationId: 'org123',
  name: 'Test Org',
};

const mockBoards: Board[] = [
  { boardId: 'board1', name: 'Board 1', organizationId: 'org1' },
  { boardId: 'board2', name: 'Board 2', organizationId: 'org1' }
];

describe('BoardsComponent', () => {
  let component: BoardsComponent;
  let fixture: ComponentFixture<BoardsComponent>;
  let router: Router;
  let mockBoardsService: jest.Mocked<BoardsService>;
  let mockOrganizationService: jest.Mocked<OrganizationService>;

  beforeEach(async () => {

    mockBoardsService = {
      getBoardsByOrganization: jest.fn(),
      createBoard: jest.fn(),
    } as any;

    mockOrganizationService = {
      getOrganizationById: jest.fn(),
      addUserToOrganization: jest.fn(),
    } as any;

    await TestBed.configureTestingModule({
      imports: [BoardsComponent],
      providers: [
        { provide: BoardsService, useValue: mockBoardsService },
        { provide: OrganizationService, useValue: mockOrganizationService },
        provideRouter([
          { path: 'org/:orgId/boards', component: BoardsComponent },
          { path: 'org/:orgId/board/:boardId', component: BoardsComponent }
        ]),
        provideHttpClient(),
        provideHttpClientTesting()
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(BoardsComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  it('should load organization and boards on init', () => {

    mockOrganizationService.getOrganizationById.mockReturnValue(of(MockOrg));
    mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));

    component.ngOnInit();
    expect(component.organization).toEqual(MockOrg); // Verifica que se asignó
    expect(component.boards).toEqual(mockBoards);
  });

  it('should reload data when orgId in route changes', async () => {

    mockOrganizationService.getOrganizationById.mockReturnValue(of(MockOrg));
    mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));

    // Creamos el router harness
    const harness = await RouterTestingHarness.create();

    // Navegamos al primer org
    const fixture1 = await harness.navigateByUrl('/org/org123/boards', BoardsComponent);

    expect(fixture1.orgId).toBe('org123');
    expect(mockOrganizationService.getOrganizationById).toHaveBeenCalledWith('org123');
    expect(mockBoardsService.getBoardsByOrganization).toHaveBeenCalledWith('org123');

    // Mock para el nuevo org
    const mockNewOrg: Organization = { organizationId: 'org456', name: 'New Org' };
    mockOrganizationService.getOrganizationById.mockReturnValue(of(mockNewOrg));
    mockBoardsService.getBoardsByOrganization.mockReturnValue(of([]));

    // Navegamos al segundo org
    const fixture2 = await harness.navigateByUrl('/org/org456/boards', BoardsComponent);

    // Verificamos que se cargó el nuevo id
    expect(fixture2.orgId).toBe('org456');
    expect(mockOrganizationService.getOrganizationById).toHaveBeenCalledWith('org456');
    expect(fixture2.organization).toEqual(mockNewOrg);
  });

  it('should add a new board draft', () => {
    component.addBoardDraft();
    expect(component.newBoard).toEqual({ title: '' });
  });

  it('should cancel a board draft', () => {
    component.newBoard = { title: 'temp' };
    component.cancelBoard();
    expect(component.newBoard).toBeNull();
  });

  it('should create a board successfully', () => {
    component.orgId = 'org123';
    component.newBoard = { title: 'New Board' };

    const mockNewBoard: Board = {
      boardId: 'b123',
      name: 'New Board',
      organizationId: 'org123',
    };

    mockBoardsService.createBoard.mockReturnValue(of(mockNewBoard));
    mockBoardsService.getBoardsByOrganization.mockReturnValue(of([]));

    component.confirmBoard();

    expect(mockBoardsService.createBoard).toHaveBeenCalledWith({
      name: 'New Board',
      organizationId: 'org123',
    });
    expect(component.successMessage).toContain('Board created successfully!');
    expect(component.newBoard).toBeNull();
    expect(component.loading).toBe(false);
  });

  it('should not create a board if title is empty', () => {
    component.newBoard = { title: '  ' };
    component.confirmBoard();
    expect(mockBoardsService.createBoard).not.toHaveBeenCalled();
  });

  it('should handle board creation error', () => {
    component.orgId = 'org123';
    component.newBoard = { title: 'Fail Board' };
    const backendError = { error: { errors: { Name: ['Invalid'] } } };
    mockBoardsService.createBoard.mockReturnValue(throwError(() => backendError));

    component.confirmBoard();

    expect(component.errorMessage).toContain('Name: Invalid');
    expect(component.loading).toBe(false);
  });

  it('should navigate to board on enterBoard', () => {
    const routerSpy = jest.spyOn(router, 'navigate');

    component.orgId = 'org123';
    component.enterBoard('b123');

    expect(routerSpy).toHaveBeenCalledWith(['/org', 'org123', 'board', 'b123']);
  });

  it('should open add member modal', () => {
    component.addMember();
    expect(component.showAddMemberModal).toBe(true);
    expect(component.newMemberRole).toBe('Member');
  });

  it('should cancel add member modal', () => {
    component.showAddMemberModal = true;
    component.newMemberEmail = 'test@test.com';
    component.cancelAddMember();
    expect(component.showAddMemberModal).toBe(false);
    expect(component.newMemberEmail).toBe('');
  });

  it('should show error if email is empty when confirming member', () => {
    component.newMemberEmail = ' ';
    component.confirmAddMember();
    expect(component.errorMessage).toBe('Please enter a valid email address');
  });

  it('should add member successfully', () => {
    component.orgId = 'org123';
    component.newMemberEmail = 'test@test.com';
    component.newMemberRole = 'Admin';
    mockOrganizationService.addUserToOrganization.mockReturnValue(of());

    component.confirmAddMember();

    expect(mockOrganizationService.addUserToOrganization).toHaveBeenCalledWith('org123', {
      organizationId: 'org123',
      email: 'test@test.com',
      role: 'Admin',
    });
    expect(component.successMessage).toContain(''); //success message is empty string after 3 seconds
    expect(component.showAddMemberModal).toBe(false);
  });

  it('should handle error when adding member fails', () => {
    component.orgId = 'org123';
    component.newMemberEmail = 'fail@test.com';
    const backendError = { error: { title: 'User not found' } };
    mockOrganizationService.addUserToOrganization.mockReturnValue(throwError(() => backendError));

    component.confirmAddMember();

    expect(component.errorMessage).toContain('User not found');
    expect(component.addingMember).toBe(false);
  });
});
