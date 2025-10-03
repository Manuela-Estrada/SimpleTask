import { Component, inject, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { BoardsService, Board } from '../../../core/services/board.service';
import { OrganizationService, Organization } from '../../../core/services/organization.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HeaderComponent } from '../../../shared/components/header/header.component';
import { SidebarComponent } from '../../../shared/components/sidebar/sidebar.component';
import { Subscription } from 'rxjs';

@Component({
  selector: 'app-boards',
  imports: [CommonModule, FormsModule, HeaderComponent, SidebarComponent],
  templateUrl: './boards.component.html',
  styleUrls: ['./boards.component.scss']
})
export class BoardsComponent implements OnInit {
  orgId!: string;
  organization: Organization | null = null;
  boards: Board[] = [];
  newBoard: { title: string } | null = null;
  loading: boolean = false;
  successMessage = '';
  errorMessage = '';
  router = inject(Router);
  
  // Member invitation properties
  showAddMemberModal = false;
  newMemberEmail = '';
  newMemberRole: 'Owner' | 'Admin' | 'Member' = 'Member';
  addingMember = false;

  private routeSubscription: Subscription = new Subscription();

  constructor(
    private route: ActivatedRoute,
    private boardsService: BoardsService,
    private organizationService: OrganizationService
  ) {}

  private parseBackendError(err: any): string {
    if (err.error && err.error.errors) {
      const errors = err.error.errors;
      return Object.keys(errors)
        .map(field => `${field}: ${errors[field].join(', ')}`)
        .join(' | ');
    }
    return err.error?.title || 'Unexpected error';
  }

  ngOnInit() {
    // subscribe to route params to handle changes
    this.routeSubscription = this.route.paramMap.subscribe(params => {
      const newOrgId = params.get('orgId');
      if (newOrgId && newOrgId !== this.orgId) {
        this.orgId = newOrgId;
        this.organization = null; // Clear previous organization
        this.boards = []; // Clear previous boards
        this.loadOrganization();
        this.loadBoards();
      }
    });

    // Initial load
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.loadOrganization();
    this.loadBoards();
  }

  ngOnDestroy() {
    // Unsubscribe to prevent memory leaks
    this.routeSubscription.unsubscribe();
  }

  loadOrganization() {
    this.organizationService.getOrganizationById(this.orgId).subscribe({
      next: (org) => this.organization = org,
      error: (err) => console.error('Error loading organization:', err)
    });
  }

  loadBoards() {
    this.boardsService.getBoardsByOrganization(this.orgId).subscribe({
      next: (res) => this.boards = res,
      error: (err) => console.error(err)
    });
  }

  addBoardDraft() {
    this.newBoard = { title: '' };
  }

  confirmBoard() {
    if (!this.newBoard?.title.trim()) return;

    const payload: Board = {
      name: this.newBoard.title,
      organizationId: this.orgId
    };

    this.loading = true;

    this.boardsService.createBoard(payload).subscribe({
      next: (board) => {
        // Refresh the entire boards list to ensure proper display
        this.loadBoards();
        this.newBoard = null;
        this.successMessage = `Board created successfully!`;
        this.loading = false;
        
        // Clear success message after 3 seconds
        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },
      error: (err) => {
        console.error('Error completo:', err);
        this.errorMessage = this.parseBackendError(err);
        this.loading = false;
      }
    });
  }

  cancelBoard() {
    this.newBoard = null;
  }

  enterBoard(boardId: string){
    this.router.navigate(['/org', this.orgId, 'board', boardId]);
  }

  addMember() {
    this.showAddMemberModal = true;
    this.newMemberEmail = '';
    this.newMemberRole = 'Member';
  }

  confirmAddMember() {
    if (!this.newMemberEmail.trim()) {
      this.errorMessage = 'Please enter a valid email address';
      return;
    }

    this.addingMember = true;
    this.errorMessage = '';

    // For now, we'll simulate adding a member since we need a userId
    // In a real app, you'd typically search for the user by email first
    const addMemberRequest = {
      organizationId: this.orgId,
      email: this.newMemberEmail, // This should be actual userId in production
      role: this.newMemberRole
    };

    this.organizationService.addUserToOrganization(this.orgId, addMemberRequest).subscribe({
      next: () => {
        this.successMessage = `Member ${this.newMemberEmail} added successfully with role ${this.newMemberRole}!`;
        this.showAddMemberModal = false;
        this.addingMember = false;
        
        // Clear success message after 3 seconds
        setTimeout(() => {
          this.successMessage = '';
        }, 3000);
      },
      error: (err) => {
        console.error('Error adding member:', err);
        this.errorMessage = this.parseBackendError(err);
        this.addingMember = false;
      }
    });
  }

  cancelAddMember() {
    this.showAddMemberModal = false;
    this.newMemberEmail = '';
    this.newMemberRole = 'Member';
    this.errorMessage = '';
  }
}
