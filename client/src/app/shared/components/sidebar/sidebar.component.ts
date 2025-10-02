import { Component, EventEmitter, Input, OnInit, Output, inject } from '@angular/core';
import { CommonModule, NgFor, NgIf } from '@angular/common';
import { Router } from '@angular/router';
import { BoardsService, Board } from '../../../core/services/board.service';
import { AuthService } from '../../../core/services/auth.service';
import { Organization, OrganizationService } from '../../../core/services/organization.service';

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, NgFor, NgIf],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent implements OnInit {
  collapsed = true;
  organizations: (Organization & { expanded?: boolean })[] = [];
  boardsByOrg: { [orgId: string]: Board[] } = {};
  expandedOrg: string | null = null;

  private orgService = inject(OrganizationService);
  private boardsService = inject(BoardsService);
  private authService = inject(AuthService);
  private router = inject(Router);

  constructor() {
    // Listen for ESC key to close sidebar on mobile
    document.addEventListener('keydown', (event) => {
      if (event.key === 'Escape' && !this.collapsed && this.isMobile()) {
        this.collapsed = true;
      }
    });

    // Handle window resize to auto-collapse on mobile
    window.addEventListener('resize', () => {
      if (!this.isMobile() && this.collapsed) {
        // Auto-expand on desktop if it was collapsed for mobile
        this.collapsed = false;
      }
    });
  }

  private isMobile(): boolean {
    return window.innerWidth <= 768;
  }

  ngOnInit() {
    const userId = this.authService.getUserId();
    if (userId) {
      this.orgService.getOrganizationsByUser(userId).subscribe({
        next: (orgs) => this.organizations = orgs.map(org => ({ 
          organizationId :  (org as any).id ?? org.organizationId, 
          name: org.name,
          expanded: false })),
        error: (err) => console.error(err)
      });
    }
  }

  toggleCollapse() {
    this.collapsed = !this.collapsed;
  }

  toggleOrg(org: Organization & { expanded?: boolean }) {
    org.expanded = !org.expanded;

    if (org.expanded && !this.boardsByOrg[org.organizationId]) {
      this.boardsService.getBoardsByOrganization(org.organizationId).subscribe({
        next: (boards) => this.boardsByOrg[org.organizationId] = boards,
        error: (err) => console.error(err)
      });
    }
  }

  goToBoard(orgId: string, boardId: string) {
    this.router.navigate(['/org', orgId, 'board', boardId]);
  }

  goToAddOrganization() {
    this.router.navigate(['/create-organization']);
  }

  goToOrganization(organizationId: string) {
    this.router.navigate(['/org', organizationId]);
  }
}
