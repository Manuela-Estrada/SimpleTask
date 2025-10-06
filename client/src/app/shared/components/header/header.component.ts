import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, ActivatedRoute, NavigationEnd } from '@angular/router';
import { filter, firstValueFrom } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationService } from '../../../core/services/organization.service';
import { BoardsService } from '../../../core/services/board.service';
import { UsersService } from '../../../core/services/user.service';

interface BreadcrumbItem {
  label: string;
  route?: string;
  clickable: boolean;
}

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent implements OnInit {
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private authService = inject(AuthService);
  private organizationService = inject(OrganizationService);
  private boardService = inject(BoardsService);
  private userService = inject(UsersService);

  breadcrumbs: BreadcrumbItem[] = [];
  currentUser: any = null;
  showUserMenu = false;

  ngOnInit() {
    // Listen to route changes
    this.router.events
      .pipe(filter(event => event instanceof NavigationEnd))
      .subscribe(() => {
        this.updateBreadcrumbs();
      });

    // Initial breadcrumb setup
    setTimeout(() => {
      this.updateBreadcrumbs();
    }, 100);
    
    this.loadCurrentUser();
  }

  private async updateBreadcrumbs() {
    const url = this.router.url;
    this.breadcrumbs = [];

    try {
      if (url.includes('/org/') && url.includes('/board/')) {
        // Board page: Home > Organization > Board
        const urlParts = url.split('/');
        const orgIdIndex = urlParts.indexOf('org') + 1;
        const boardIdIndex = urlParts.indexOf('board') + 1;
        
        if (orgIdIndex > 0 && boardIdIndex > 0) {
          const orgId = urlParts[orgIdIndex];
          const boardId = urlParts[boardIdIndex];
          
          // Get organization name directly by ID
          const org = await firstValueFrom(this.organizationService.getOrganizationById(orgId));
          
          // Get board name directly by ID
          const board = await firstValueFrom(this.boardService.getBoardById(boardId));
          
          this.breadcrumbs = [
            { label: 'Home', route: '/home', clickable: true },
            { 
              label: org?.name || 'Organization', 
              route: `/org/${orgId}`, 
              clickable: true 
            },
            { label: board?.name || 'Board', clickable: false }
          ];

        }
      } else if (url.includes('/org/') && url.includes('/boards')) {
        // Organization boards page: Home > Organization
        const urlParts = url.split('/');
        const orgIdIndex = urlParts.indexOf('org') + 1;
        
        if (orgIdIndex > 0) {
          const orgId = urlParts[orgIdIndex];
          const org = await firstValueFrom(this.organizationService.getOrganizationById(orgId));
          
          this.breadcrumbs = [
            { label: 'Home', route: '/home', clickable: true },
            { label: org?.name || 'Organization', clickable: false }
          ];

        }
      } else if (url.includes('/dashboard')) {
        // Dashboard page: Just Home
        this.breadcrumbs = [
          { label: 'Home', clickable: false }
        ];
      } else {
        // Default breadcrumb
        this.breadcrumbs = [
          { label: 'SimpleTask', clickable: false }
        ];
      }
    } catch (error) {
      console.error('Error updating breadcrumbs:', error);
      this.breadcrumbs = [
        { label: 'SimpleTask', clickable: false }
      ];
    }
  }

  private async loadCurrentUser() {
    try {
      // You might want to get user info from AuthService
      const userId = this.authService.getUserId();
      if (userId) {
        const user = await firstValueFrom(this.userService.getUserById(userId));
        this.currentUser = { 
          id: userId,
          email: user.email,
          username: user.username
        };
      }
    } catch (error) {
      console.error('Error loading user:', error);
    }
  }

  onBreadcrumbClick(breadcrumb: BreadcrumbItem, event?: Event) {
    if (event) {
      event.preventDefault(); // Prevent default behavior
      event.stopPropagation(); // Prevent event bubbling
    }
    
    console.log('Breadcrumb clicked:', breadcrumb); // Temporary debugging
    
    if (breadcrumb.clickable && breadcrumb.route) {
      console.log('Navigating to route:', breadcrumb.route); // Temporary debugging
      this.navigateTo(breadcrumb.route);
    }
  }

  navigateTo(route: string) {
    if (route) {
      console.log('Attempting navigation to:', route); // Temporary debugging
      this.router.navigate([route]).then(
        (success) => console.log('Navigation success:', success),
        (error) => console.error('Navigation error:', error)
      );
    }
  }

  toggleUserMenu() {
    this.showUserMenu = !this.showUserMenu;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  goToProfile() {
    // Implement profile navigation if you have a profile page
    console.log('Navigate to profile');
    this.showUserMenu = false;
  }

  goToSettings() {
    // Implement settings navigation if you have a settings page
    console.log('Navigate to settings');
    this.showUserMenu = false;
  }
}
