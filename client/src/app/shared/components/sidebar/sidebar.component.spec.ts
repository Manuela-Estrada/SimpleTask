import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { RouterTestingModule } from '@angular/router/testing';
import { By } from '@angular/platform-browser';
import { Component } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

import { SidebarComponent } from './sidebar.component';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationService, Organization } from '../../../core/services/organization.service';
import { BoardsService, Board } from '../../../core/services/board.service';

// Mock component for routing
@Component({
  template: ''
})
class MockComponent { }

describe('SidebarComponent', () => {
  let component: SidebarComponent;
  let fixture: ComponentFixture<SidebarComponent>;
  let mockAuthService: jest.Mocked<AuthService>;
  let mockOrganizationService: jest.Mocked<OrganizationService>;
  let mockBoardsService: jest.Mocked<BoardsService>;
  let router: Router;

  const mockOrganizations: Organization[] = [
    { organizationId: 'org1', name: 'Organization 1' },
    { organizationId: 'org2', name: 'Organization 2' }
  ];

  const mockBoards: Board[] = [
    { boardId: 'board1', name: 'Board 1', organizationId: 'org1' },
    { boardId: 'board2', name: 'Board 2', organizationId: 'org1' }
  ];

  beforeEach(async () => {
    // Mock window methods for mobile detection
    Object.defineProperty(window, 'innerWidth', {
      writable: true,
      configurable: true,
      value: 1024
    });

    // Create mock services
    mockAuthService = {
      getUserId: jest.fn()
    } as any;

    mockOrganizationService = {
      getOrganizationsByUser: jest.fn()
    } as any;

    mockBoardsService = {
      getBoardsByOrganization: jest.fn().mockReturnValue(of(mockBoards))
    } as any;

    await TestBed.configureTestingModule({
      imports: [
        SidebarComponent,
        RouterTestingModule.withRoutes([
          { path: 'org/:orgId', component: MockComponent },
          { path: 'org/:orgId/board/:boardId', component: MockComponent },
          { path: 'create-organization', component: MockComponent }
        ])
      ],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: AuthService, useValue: mockAuthService },
        { provide: OrganizationService, useValue: mockOrganizationService },
        { provide: BoardsService, useValue: mockBoardsService }
      ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SidebarComponent);
    component = fixture.componentInstance;
    router = TestBed.inject(Router);
  });

  describe('Component Initialization', () => {
    it('should create', () => {
      expect(component).toBeTruthy();
    });

    it('should initialize with default values', () => {
      expect(component.collapsed).toBe(true);
      expect(component.organizations).toEqual([]);
      expect(component.boardsByOrg).toEqual({});
      expect(component.expandedOrg).toBe(null);
    });

    it('should load organizations on init when user is logged in', () => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));

      component.ngOnInit();

      expect(mockAuthService.getUserId).toHaveBeenCalled();
      expect(mockOrganizationService.getOrganizationsByUser).toHaveBeenCalledWith('user123');
      expect(component.organizations).toEqual([
        { organizationId: 'org1', name: 'Organization 1', expanded: false },
        { organizationId: 'org2', name: 'Organization 2', expanded: false }
      ]);
    });

    it('should handle organizations with id field instead of organizationId', () => {
      const orgsWithId = [
        { id: 'org1', name: 'Organization 1' },
        { id: 'org2', name: 'Organization 2' }
      ];
      
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(orgsWithId as any));

      component.ngOnInit();

      expect(component.organizations).toEqual([
        { organizationId: 'org1', name: 'Organization 1', expanded: false },
        { organizationId: 'org2', name: 'Organization 2', expanded: false }
      ]);
    });

    it('should not load organizations when user is not logged in', () => {
      mockAuthService.getUserId.mockReturnValue(null);

      component.ngOnInit();

      expect(mockOrganizationService.getOrganizationsByUser).not.toHaveBeenCalled();
      expect(component.organizations).toEqual([]);
    });

    it('should handle error when loading organizations', () => {
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      const error = new Error('Failed to load organizations');
      
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(throwError(() => error));

      component.ngOnInit();

      expect(consoleErrorSpy).toHaveBeenCalledWith(error);
      consoleErrorSpy.mockRestore();
    });
  });

  describe('Mobile Detection and Event Listeners', () => {
    it('should detect mobile viewport correctly', () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 768
      });
      
      // Access private method for testing
      const isMobile = (component as any).isMobile();
      expect(isMobile).toBe(true);
    });

    it('should detect desktop viewport correctly', () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 1024
      });
      
      const isMobile = (component as any).isMobile();
      expect(isMobile).toBe(false);
    });

    it('should close sidebar on ESC key when on mobile and sidebar is open', () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 768
      });
      
      component.collapsed = false;
      
      const escEvent = new KeyboardEvent('keydown', { key: 'Escape' });
      document.dispatchEvent(escEvent);
      
      expect(component.collapsed).toBe(true);
    });

    it('should not close sidebar on ESC key when on desktop', () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 1024
      });
      
      component.collapsed = false;
      
      const escEvent = new KeyboardEvent('keydown', { key: 'Escape' });
      document.dispatchEvent(escEvent);
      
      expect(component.collapsed).toBe(false);
    });

    it('should not close sidebar on ESC key when already collapsed', () => {
      Object.defineProperty(window, 'innerWidth', {
        writable: true,
        configurable: true,
        value: 768
      });
      
      component.collapsed = true;
      
      const escEvent = new KeyboardEvent('keydown', { key: 'Escape' });
      document.dispatchEvent(escEvent);
      
      expect(component.collapsed).toBe(true);
    });
  });

  describe('Template Rendering', () => {
    beforeEach(() => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));
      fixture.detectChanges();
    });

    it('should render collapse button', () => {
      const collapseBtn = fixture.debugElement.query(By.css('.collapse-btn'));
      expect(collapseBtn).toBeTruthy();
    });

    it('should render organizations list when not collapsed', () => {
      component.collapsed = false;
      fixture.detectChanges();

      const orgHeaders = fixture.debugElement.queryAll(By.css('.org-header'));
      expect(orgHeaders.length).toBe(2);
    });

    it('should hide content when collapsed', () => {
      component.collapsed = true;
      fixture.detectChanges();

      const orgHeaders = fixture.debugElement.queryAll(By.css('.org-header'));
      expect(orgHeaders.length).toBe(0);
    });

    it('should render organization names correctly', () => {
      component.collapsed = false;
      fixture.detectChanges();

      const orgNames = fixture.debugElement.queryAll(By.css('.org-name'));
      expect(orgNames[0].nativeElement.textContent.trim()).toBe('Organization 1');
      expect(orgNames[1].nativeElement.textContent.trim()).toBe('Organization 2');
    });

    it('should render add organization button', () => {
      component.collapsed = false;
      fixture.detectChanges();

      const addBtn = fixture.debugElement.query(By.css('.add-btn'));
      expect(addBtn).toBeTruthy();
    });
  });

  describe('Collapse Functionality', () => {
    it('should toggle collapsed state', () => {
      expect(component.collapsed).toBe(true);

      component.toggleCollapse();
      expect(component.collapsed).toBe(false);

      component.toggleCollapse();
      expect(component.collapsed).toBe(true);
    });

    it('should update collapse icon based on state', () => {
      fixture.detectChanges();
      const collapseBtn = fixture.debugElement.query(By.css('.collapse-btn'));
      const collapseIcon = collapseBtn.query(By.css('i'));

      expect(collapseIcon.nativeElement).toHaveClass('bi-chevron-right');

      component.collapsed = false;
      fixture.detectChanges();
      expect(collapseIcon.nativeElement).toHaveClass('bi-chevron-left');
    });

    it('should toggle collapse when collapse button is clicked', () => {
      fixture.detectChanges();
      const collapseBtn = fixture.debugElement.query(By.css('.collapse-btn'));

      collapseBtn.nativeElement.click();
      expect(component.collapsed).toBe(false);

      collapseBtn.nativeElement.click();
      expect(component.collapsed).toBe(true);
    });
  });

  describe('Organization Toggle Functionality', () => {
    beforeEach(() => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));
      component.ngOnInit();
      fixture.detectChanges();
    });

    it('should expand organization when toggled', () => {
      const org = component.organizations[0];
      expect(org.expanded).toBe(false);

      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));

      component.toggleOrg(org);
      expect(org.expanded).toBe(true);
    });

    it('should collapse organization when toggled again', () => {
      const org = component.organizations[0];
      org.expanded = true;

      component.toggleOrg(org);
      expect(org.expanded).toBe(false);
    });

    it('should load boards when organization is expanded for the first time', () => {
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      const org = component.organizations[0];

      component.toggleOrg(org);

      expect(mockBoardsService.getBoardsByOrganization).toHaveBeenCalledWith('org1');
      expect(component.boardsByOrg['org1']).toEqual(mockBoards);
    });

    it('should not reload boards when organization is expanded again', () => {
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      const org = component.organizations[0];
      
      // First expansion
      component.toggleOrg(org);
      expect(mockBoardsService.getBoardsByOrganization).toHaveBeenCalledTimes(1);

      // Collapse and expand again
      component.toggleOrg(org);
      component.toggleOrg(org);
      expect(mockBoardsService.getBoardsByOrganization).toHaveBeenCalledTimes(1);
    });

    it('should handle error when loading boards', () => {
      const consoleErrorSpy = jest.spyOn(console, 'error').mockImplementation();
      const error = new Error('Failed to load boards');
      
      mockBoardsService.getBoardsByOrganization.mockReturnValue(throwError(() => error));
      const org = component.organizations[0];

      component.toggleOrg(org);

      expect(consoleErrorSpy).toHaveBeenCalledWith(error);
      consoleErrorSpy.mockRestore();
    });

    it('should update toggle button icon based on expanded state', () => {
      component.collapsed = false;
      fixture.detectChanges();

      const toggleBtns = fixture.debugElement.queryAll(By.css('.toggle-btn'));
      const toggleIcon = toggleBtns[0].query(By.css('i'));
      
      expect(toggleIcon.nativeElement).toHaveClass('bi-chevron-right');

      component.organizations[0].expanded = true;
      fixture.detectChanges();
      expect(toggleIcon.nativeElement).toHaveClass('bi-chevron-down');
    });
  });

  describe('Navigation Functionality', () => {
    beforeEach(() => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      component.ngOnInit();
      fixture.detectChanges();
    });

    it('should navigate to organization when organization name is clicked', () => {
      const routerSpy = jest.spyOn(router, 'navigate');

      component.goToOrganization('org1');

      expect(routerSpy).toHaveBeenCalledWith(['/org', 'org1']);
    });

    it('should navigate to board when board is clicked', () => {
      const routerSpy = jest.spyOn(router, 'navigate');

      component.goToBoard('org1', 'board1');

      expect(routerSpy).toHaveBeenCalledWith(['/org', 'org1', 'board', 'board1']);
    });

    it('should navigate to create organization when add button is clicked', () => {
      const routerSpy = jest.spyOn(router, 'navigate');

      component.goToAddOrganization();

      expect(routerSpy).toHaveBeenCalledWith(['/create-organization']);
    });

    it('should call navigation methods when template elements are clicked', () => {
      const routerSpy = jest.spyOn(router, 'navigate');
      component.collapsed = false;
      fixture.detectChanges();

      // Click add button
      const addBtn = fixture.debugElement.query(By.css('.add-btn'));
      addBtn.nativeElement.click();
      expect(routerSpy).toHaveBeenCalledWith(['/create-organization']);

      // Click organization name
      const orgName = fixture.debugElement.query(By.css('.org-name'));
      orgName.nativeElement.click();
      expect(routerSpy).toHaveBeenCalledWith(['/org', 'org1']);
    });

    it('should show boards and allow navigation when organization is expanded', () => {
      const routerSpy = jest.spyOn(router, 'navigate');
      component.collapsed = false;
      fixture.detectChanges();
      
      const org = component.organizations[0];
      
      // Expand organization to load boards
      component.toggleOrg(org);
      fixture.detectChanges();

      // Check if boards are displayed
      const boardItems = fixture.debugElement.queryAll(By.css('ul ul li'));
      expect(boardItems.length).toBe(2);

      // Click on a board
      boardItems[0].nativeElement.click();
      expect(routerSpy).toHaveBeenCalledWith(['/org', 'org1', 'board', 'board1']);
    });
  });

  describe('Event Handling', () => {
    beforeEach(() => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));
      component.ngOnInit();
      fixture.detectChanges();
    });

    it('should toggle organization when toggle button is clicked', () => {
      const org = component.organizations[0];
      expect(org.expanded).toBe(false);

      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));

      component.collapsed = false;
      fixture.detectChanges();

      const toggleBtn = fixture.debugElement.query(By.css('.toggle-btn'));
      expect(toggleBtn).toBeTruthy();
      toggleBtn.nativeElement.click();

      expect(org.expanded).toBe(true);
    });

    it('should prevent event propagation when toggle button is clicked', () => {
      // This test ensures that clicking the toggle button doesn't trigger organization navigation
      const routerSpy = jest.spyOn(router, 'navigate');
      
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      
      component.collapsed = false;
      fixture.detectChanges();
      
      const toggleBtn = fixture.debugElement.query(By.css('.toggle-btn'));
      const event = new Event('click');
      jest.spyOn(event, 'stopPropagation');

      toggleBtn.nativeElement.dispatchEvent(event);

      // Should not navigate to organization page
      expect(routerSpy).not.toHaveBeenCalledWith(['/org', 'org1']);
    });
  });

  describe('Edge Cases', () => {
    it('should handle empty organizations list', () => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of([]));

      component.ngOnInit();
      fixture.detectChanges();

      expect(component.organizations).toEqual([]);
      const orgHeaders = fixture.debugElement.queryAll(By.css('.org-header'));
      expect(orgHeaders.length).toBe(0);
    });

    it('should handle organization without organizationId or id', () => {
      const invalidOrg = { name: 'Invalid Org' } as any;
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of([invalidOrg]));

      component.ngOnInit();

      expect(component.organizations[0].organizationId).toBeUndefined();
    });

    it('should handle undefined userId', () => {
      mockAuthService.getUserId.mockReturnValue(undefined as any);

      component.ngOnInit();

      expect(mockOrganizationService.getOrganizationsByUser).not.toHaveBeenCalled();
    });

    it('should handle empty string userId', () => {
      mockAuthService.getUserId.mockReturnValue('');

      component.ngOnInit();

      expect(mockOrganizationService.getOrganizationsByUser).not.toHaveBeenCalled();
    });
  });

  describe('Component State Management', () => {
    beforeEach(() => {
      mockAuthService.getUserId.mockReturnValue('user123');
      mockOrganizationService.getOrganizationsByUser.mockReturnValue(of(mockOrganizations));
      component.ngOnInit();
    });

    it('should maintain separate expanded states for different organizations', () => {
      const org1 = component.organizations[0];
      const org2 = component.organizations[1];

      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));

      component.toggleOrg(org1);
      expect(org1.expanded).toBe(true);
      expect(org2.expanded).toBe(false);

      component.toggleOrg(org2);
      expect(org1.expanded).toBe(true);
      expect(org2.expanded).toBe(true);
    });

    it('should maintain boards cache for different organizations', () => {
      mockBoardsService.getBoardsByOrganization.mockReturnValue(of(mockBoards));
      
      const org1 = component.organizations[0];
      component.toggleOrg(org1);

      expect(component.boardsByOrg['org1']).toEqual(mockBoards);
      expect(component.boardsByOrg['org2']).toBeUndefined();
    });
  });
});
