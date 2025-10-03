import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskDto, TasksService, TAG_COLORS } from '../../../core/services/task.service';
import { UserDto, UsersService } from '../../../core/services/user.service';
import { HeaderComponent } from '../../../shared/components/header/header.component';
import { firstValueFrom } from 'rxjs';


@Component({
  selector: 'app-board-page',
  standalone: true,
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './board-page.component.html',
  styleUrls: ['./board-page.component.scss']
})
export class BoardPageComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private tasksService = inject(TasksService);
  private userService = inject(UsersService);

  orgId!: string;
  boardId!: string;

  tasks: TaskDto[] = [];
  members: UserDto[] = [];
  loading = false;
  errorMessage = '';

  // Filter properties
  selectedUserId: string | null = null;
  showUserFilter = false;
  
  // Tag filter properties
  tagFilter: string = '';
  showTagFilter = false;

  statuses = ['ToDo', 'InProgress', 'InReview', 'Done']; // tus enums como string

  ngOnInit(): void {
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.boardId = this.route.snapshot.paramMap.get('boardId')!;
    this.loadTasks();
    this.loadMembers();
  }

  createTask() {
    this.router.navigate(['/org', this.orgId, 'board', this.boardId, 'create-task']);
  }

  viewTask(taskId: string) {
    this.router.navigate(['/org', this.orgId, 'board', this.boardId, 'task', taskId]);
  }

  async loadTasks() {
    this.loading = true;
    this.errorMessage = '';

    try {
      console.log('Loading tasks for boardId:', this.boardId);
      
      const results = await Promise.all(
        this.statuses.map(async status => {
          console.log(`Fetching tasks for status: ${status}`);
          // Pass selectedUserId and tagFilter as parameters for filtering
          const tasksForStatus = await firstValueFrom(
            this.tasksService.getFiltered(
              this.boardId, 
              status, 
              this.selectedUserId || undefined,
              this.tagFilter.trim() || undefined
            )
          );
          console.log(`Found ${tasksForStatus.length} tasks for status ${status}:`, tasksForStatus);
          return tasksForStatus;
        })
      );
      
      this.tasks = results.flat();
      console.log('Total tasks loaded:', this.tasks.length, this.tasks);
    } catch (err) {
      console.error('Error loading tasks:', err);
      this.errorMessage = 'Error loading tasks';
    } finally {
      this.loading = false;
    }
  }

  // Helper para mostrar por columnas
  tasksByStatus(status: string): TaskDto[] {
    return this.tasks.filter(t => t.status === status);
  }

  // Helper para obtener el color hexadecimal de una tag
  getTagColor(colorName: string): string {
    const color = TAG_COLORS.find(c => c.value === colorName);
    return color ? color.hex : '#6b7280'; // Color por defecto (gray) si no se encuentra
  }

  // Load organization members for filtering
  async loadMembers() {
    try {
      this.members = await firstValueFrom(this.userService.getUsersByOrganization(this.orgId));
    } catch (error) {
      console.error('Error loading members:', error);
    }
  }

  // Toggle user filter dropdown
  toggleUserFilter() {
    this.showUserFilter = !this.showUserFilter;
  }

  // Apply user filter
  applyUserFilter() {
    this.showUserFilter = false;
    this.loadTasks(); // Reload tasks with filter
  }

  // Clear user filter
  clearUserFilter() {
    this.selectedUserId = null;
    this.showUserFilter = false;
    this.loadTasks(); // Reload all tasks
  }

  // Get member name by ID
  getMemberName(userId: string | null): string {
    if (!userId) return 'All Members';
    const member = this.members.find(m => m.userId === userId);
    return member ? (member.username || member.email) : 'Unknown User';
  }

  // Tag filter methods
  toggleTagFilter() {
    this.showTagFilter = !this.showTagFilter;
    if (!this.showTagFilter) {
      // If hiding the filter, clear any existing filter
      this.clearTagFilter();
    }
  }

  applyTagFilter() {
    this.showTagFilter = false; // Close the dropdown
    this.loadTasks(); // Reload tasks with tag filter
  }

  clearTagFilter() {
    this.tagFilter = '';
    this.showTagFilter = false;
    this.loadTasks(); // Reload all tasks
  }

  // Handle Enter key in tag filter input
  onTagFilterKeyup(event: KeyboardEvent) {
    if (event.key === 'Enter') {
      this.applyTagFilter(); // This will now close the dropdown and apply filter
    }
  }

  // Get current tag filter display text
  getTagFilterText(): string {
    return this.tagFilter.trim() ? `Tag: "${this.tagFilter}"` : 'Filter by tag';
  }
}
