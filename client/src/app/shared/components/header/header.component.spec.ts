import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HeaderComponent } from './header.component';
import { Router, ActivatedRoute, NavigationEnd } from '@angular/router';
import { of, Subject } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationService } from '../../../core/services/organization.service';
import { BoardsService } from '../../../core/services/board.service';
import { UsersService } from '../../../core/services/user.service';
import { CommonModule } from '@angular/common';

describe('HeaderComponent', () => {
  let component: HeaderComponent;
  let fixture: ComponentFixture<HeaderComponent>;

  // Mocks
  const routerEvents$ = new Subject();
  const mockRouter = {
    url: '/home',
    events: routerEvents$.asObservable(),
    navigate: jest.fn().mockResolvedValue(true),
  };

  const mockAuthService = {
    getUserId: jest.fn().mockReturnValue('user-123'),
    logout: jest.fn(),
  };

  const mockOrgService = {
    getOrganizationById: jest.fn().mockReturnValue(of({ id: 'org-1', name: 'MyOrg' })),
  };

  const mockBoardService = {
    getBoardById: jest.fn().mockReturnValue(of({ id: 'board-1', name: 'MyBoard' })),
  };

  const mockUserService = {
    getUserById: jest.fn().mockReturnValue(of({ email: 'test@example.com' })),
  };

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HeaderComponent, CommonModule],
      providers: [
        { provide: Router, useValue: mockRouter },
        { provide: ActivatedRoute, useValue: {} },
        { provide: AuthService, useValue: mockAuthService },
        { provide: OrganizationService, useValue: mockOrgService },
        { provide: BoardsService, useValue: mockBoardService },
        { provide: UsersService, useValue: mockUserService },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(HeaderComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    jest.clearAllMocks();
  });

  // Test 1: creación
  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  // Test 2: carga inicial del usuario
  it('should load current user on init', async () => {
    await new Promise((resolve) => setTimeout(resolve, 50)); // esperar promesa de loadCurrentUser
    expect(mockUserService.getUserById).toHaveBeenCalledWith('user-123');
    expect(component.currentUser?.email).toBe('test@example.com');
  });

  // Test 3: toggle del menú del usuario
  it('should toggle user menu', () => {
    expect(component.showUserMenu).toBe(false);
    component.toggleUserMenu();
    expect(component.showUserMenu).toBe(true);
    component.toggleUserMenu();
    expect(component.showUserMenu).toBe(false);
  });

  // Test 4: logout
  it('should logout and navigate to login', () => {
    component.logout();
    expect(mockAuthService.logout).toHaveBeenCalled();
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/login']);
  });

  // Test 5: navegación al hacer clic en breadcrumb
  it('should navigate when clicking a clickable breadcrumb', () => {
    const breadcrumb = { label: 'Home', route: '/home', clickable: true };
    const mockEvent = { preventDefault: jest.fn(), stopPropagation: jest.fn() } as any;

    const navigateSpy = jest.spyOn(component, 'navigateTo');
    component.onBreadcrumbClick(breadcrumb, mockEvent);

    expect(mockEvent.preventDefault).toHaveBeenCalled();
    expect(mockEvent.stopPropagation).toHaveBeenCalled();
    expect(navigateSpy).toHaveBeenCalledWith('/home');
  });

  // Test 6: no navega si breadcrumb no es clickable
  it('should not navigate if breadcrumb is not clickable', () => {
    const breadcrumb = { label: 'SimpleTask', clickable: false };
    const navigateSpy = jest.spyOn(component, 'navigateTo');
    component.onBreadcrumbClick(breadcrumb);
    expect(navigateSpy).not.toHaveBeenCalled();
  });

  // Test 7: updateBreadcrumbs() en ruta de board
  it('should generate breadcrumbs for board route', async () => {
    mockRouter.url = '/org/org-1/board/board-1';
    await component['updateBreadcrumbs']();
    fixture.detectChanges();

    expect(component.breadcrumbs.length).toBe(3);
    expect(component.breadcrumbs[1].label).toBe('MyOrg');
    expect(component.breadcrumbs[2].label).toBe('MyBoard');
  });

  // Test 8: updateBreadcrumbs() en ruta de organization boards
  it('should generate breadcrumbs for organization boards route', async () => {
    mockRouter.url = '/org/org-1/boards';
    await component['updateBreadcrumbs']();
    fixture.detectChanges();

    expect(component.breadcrumbs.length).toBe(2);
    expect(component.breadcrumbs[1].label).toBe('MyOrg');
  });

  // Test 9: updateBreadcrumbs() en ruta dashboard
  it('should generate breadcrumbs for dashboard route', async () => {
    mockRouter.url = '/dashboard';
    await component['updateBreadcrumbs']();
    expect(component.breadcrumbs[0].label).toBe('Home');
  });

  // Test 10: ruta desconocida
  it('should show default breadcrumb for unknown route', async () => {
    mockRouter.url = '/unknown';
    await component['updateBreadcrumbs']();
    expect(component.breadcrumbs[0].label).toBe('SimpleTask');
  });
});
