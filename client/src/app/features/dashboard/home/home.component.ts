import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { HeaderComponent } from '../../../shared/components/header/header.component';
import { SidebarComponent } from '../../../shared/components/sidebar/sidebar.component';
import { OrganizationService, Organization } from '../../../core/services/organization.service';
import { BoardsService, Board } from '../../../core/services/board.service';
import { TasksService, TaskDto } from '../../../core/services/task.service';
import { AuthService } from '../../../core/services/auth.service';
import { firstValueFrom, forkJoin } from 'rxjs';

interface OrganizationWithStats {
  organizationId: string;
  name: string;
  boardsCount: number;
}

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, HeaderComponent, SidebarComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  private router = inject(Router);
  private organizationService = inject(OrganizationService);
  private boardsService = inject(BoardsService);
  private tasksService = inject(TasksService);
  private authService = inject(AuthService);
  
  currentTime = new Date();
  loading = true;
  errorMessage = '';
  
  // Real data from services
  recentOrganizations: OrganizationWithStats[] = [];
  
  quickStats = {
    activeBoards: 0,
    pendingTasks: 0,
    completedTasks: 0
  };
  
  async ngOnInit() {
    this.currentTime = new Date();
    await this.loadUserData();
  }

  private async loadUserData() {
    try {
      this.loading = true;
      
      // Get current user ID from auth service
      const userId = this.authService.getUserId();
      if (!userId) {
        throw new Error('User not authenticated');
      }

      // Load organizations
      await this.loadOrganizations(userId);
      
      // Load statistics
      await this.loadStatistics(userId);
      
    } catch (error) {
      console.error('Error loading user data:', error);
      this.errorMessage = 'Failed to load dashboard data. Please try again.';
    } finally {
      this.loading = false;
    }
  }

  private async loadOrganizations(userId: string) {
    try {
      const organizations = await firstValueFrom(
        this.organizationService.getOrganizationsByUserStats(userId)
      );

      // Transform organizations to include board counts and activity
      this.recentOrganizations = await Promise.all(
        organizations.slice(0, 3).map(async (org) => {
          try {
            const boards = await firstValueFrom(
              this.boardsService.getBoardsByOrganization(org.id)
            );
            
            return {
              organizationId: org.id,
              name: org.name,
              boardsCount: boards.length
            };
          } catch (error) {
            console.error(`Error loading boards for organization ${org.id}:`, error);
            return {
              organizationId: org.id,
              name: org.name,
              boardsCount: 0,
              lastActive: 'Unknown'
            };
          }
        })
      );
      
    } catch (error) {
      console.error('Error loading organizations:', error);
      this.recentOrganizations = [];
    }
  }

  private async loadStatistics(userId: string) {
    try {
      // Get all organizations for the user
      const organizations = await firstValueFrom(
        this.organizationService.getOrganizationsByUserStats(userId)
      );

      let totalBoards = 0;
      let totalPendingTasks = 0;
      let totalCompletedTasks = 0;

      // Calculate statistics across all organizations
      for (const org of organizations.filter(o => o.isActive)) {
        try {
          const boards = await firstValueFrom(
            this.boardsService.getBoardsByOrganization(org.id)
          );
          
          totalBoards += boards.length;

          // Get tasks for each board using filtered endpoint
          for (const board of boards) {
            if (!board.boardId) continue;
            
            try {
              // Get pending tasks (todo and in_progress)
              const toDoTasks = await firstValueFrom(
                this.tasksService.getFiltered(board.boardId, 'todo')
              );
              const inProgressTasks = await firstValueFrom(
                this.tasksService.getFiltered(board.boardId, 'inprogress')
              );
              const inReviewTasks = await firstValueFrom(
                this.tasksService.getFiltered(board.boardId, 'inreview')
              );
              
              totalPendingTasks += toDoTasks.length + inProgressTasks.length + inReviewTasks.length;

              // Get completed tasks for today calculation
              const doneTasks = await firstValueFrom(
                this.tasksService.getFiltered(board.boardId, 'Done')
              );

              totalCompletedTasks += doneTasks.length; 

            } catch (error) {
              console.error(`Error loading tasks for board ${board.boardId}:`, error);
            }
          }
        } catch (error) {
          console.error(`Error loading boards for organization ${org.id}:`, error);
        }
      }

      this.quickStats = {
        activeBoards: totalBoards,
        pendingTasks: totalPendingTasks,
        completedTasks: totalCompletedTasks
      };

    } catch (error) {
      console.error('Error loading statistics:', error);
      this.quickStats = {
        activeBoards: 0,
        pendingTasks: 0,
        completedTasks: 0
      };
    }
  }

  getGreeting(): string {
    const hour = this.currentTime.getHours();
    if (hour < 12) return 'Good morning';
    if (hour < 18) return 'Good afternoon';
    return 'Good evening';
  }

  navigateToOrganization(organizationId: string) {
    this.router.navigate(['/org', organizationId]);
  }

  createNewOrganization() {
    this.router.navigate(['/create-organization']);
  }
}
