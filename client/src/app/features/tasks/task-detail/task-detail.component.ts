import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { CreateTaskRequest, UpdateTaskRequest, DeleteTaskRequest, TagDTO, TasksService, TaskDto, TAG_COLORS } from '../../../core/services/task.service';
import { UserDto, UsersService } from '../../../core/services/user.service';

@Component({
  selector: 'app-task-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './task-detail.component.html',
  styleUrls: ['./task-detail.component.scss']
})
export class TaskDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private tasksService = inject(TasksService);
  private userService = inject(UsersService);
  private authService = inject(AuthService);

  orgId!: string;
  boardId!: string;
  taskId!: string;

  // Task data
  task: TaskDto | null = null;
  
  // Edit mode properties
  isEditing = false;
  title = '';
  description = '';
  status = '';
  dueDate = '';
  assignedUserId: string | null = null;
  
  // Tags
  tags: TagDTO[] = [];
  newTagName = '';
  newTagColor = 'Blue';
  showColorPicker = false;
  availableColors = TAG_COLORS;

  // Members for assignment
  members: UserDto[] = [];
  
  // UI state
  loading = false;
  saving = false;
  deleting = false;
  errorMessage = '';

  // Available statuses
  availableStatuses = [
    { value: 'Todo', label: 'To Do' },
    { value: 'InProgress', label: 'In Progress' },
    { value: 'InReview', label: 'In Review' },
    { value: 'Done', label: 'Done' },
    { value: 'Deleted', label: 'Deleted' }
  ];

  ngOnInit(): void {
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.boardId = this.route.snapshot.paramMap.get('boardId')!;
    this.taskId = this.route.snapshot.paramMap.get('taskId')!;

    this.loadTask();
    this.loadMembers();
  }

  private parseBackendError(err: any): string {
    if (err.error && err.error.errors) {
      const errors = err.error.errors;
      return Object.keys(errors)
        .map(field => `${field}: ${errors[field].join(', ')}`)
        .join(' | ');
    }
    return err.error?.title || 'Unexpected error';
  }

  async loadTask() {
    this.loading = true;
    try {
      this.task = await firstValueFrom(this.tasksService.getById(this.taskId));
      
      if (this.task) {
        this.populateEditForm();
      } else {
        this.errorMessage = 'Task not found';
      }
    } catch (error) {
      console.error('Error loading task:', error);
      this.errorMessage = this.parseBackendError(error);
    } finally {
      this.loading = false;
    }
  }

  async loadMembers() {
    try {
      this.members = await firstValueFrom(this.userService.getUsersByOrganization(this.orgId));
    } catch (error) {
      console.error('Error loading members:', error);
      this.members = [];
    }
  }

  populateEditForm() {
    if (!this.task) return;
    
    this.title = this.task.title;
    this.description = this.task.description || '';
    this.status = this.task.status;
    this.dueDate = this.task.dueDate ? new Date(this.task.dueDate).toISOString().split('T')[0] : '';
    this.assignedUserId = this.task.assignedToId || null;
    this.tags = [...this.task.tags];
  }

  toggleEdit() {
    this.isEditing = !this.isEditing;
    if (this.isEditing) {
      this.populateEditForm();
    }
    this.errorMessage = '';
  }

  cancelEdit() {
    this.isEditing = false;
    this.errorMessage = '';
    this.populateEditForm(); // Reset to original values
  }

  async saveTask() {
    if (!this.title.trim()) {
      this.errorMessage = 'Title is required';
      return;
    }

    const updatePayload: UpdateTaskRequest = {
      taskId: this.taskId, // Include task ID in the body
      title: this.title,
      description: this.description,
      status: this.status,
      dueDate: this.dueDate ? new Date(this.dueDate) : null,
      assignedUserId: this.assignedUserId,
      boardId: this.boardId,
      tags: this.tags
    };

    this.saving = true;
    this.errorMessage = '';

    try {
      await firstValueFrom(this.tasksService.update(this.taskId, updatePayload));
      
      // Update local task object
      if (this.task) {
        this.task.title = this.title;
        this.task.description = this.description;
        this.task.status = this.status;
        this.task.dueDate = this.dueDate;
        this.task.assignedToId = this.assignedUserId;
        this.task.tags = [...this.tags];
      }
      
      this.isEditing = false;
    } catch (error) {
      console.error('Error updating task:', error);
      this.errorMessage = this.parseBackendError(error);
    } finally {
      this.saving = false;
    }
  }

  async deleteTask() {
    if (!confirm('Are you sure you want to delete this task? This action cannot be undone.')) {
      return;
    }

    this.deleting = true;
    this.errorMessage = '';

    try {
      const deleteRequest: DeleteTaskRequest = {
        taskId: this.taskId, // Use the correct task ID
        requestingUserId: this.authService.getUserId()!
      };

      await firstValueFrom(this.tasksService.delete(this.taskId, deleteRequest)); // Same variable

      this.router.navigate(['/org', this.orgId, 'board', this.boardId]);
    } catch (error) {
      console.error('Error deleting task:', error);
      this.errorMessage = this.parseBackendError(error);
    } finally {
      this.deleting = false;
    }
  }

  goBack() {
    this.router.navigate(['/org', this.orgId, 'board', this.boardId]);
  }

  // Tag management methods
  addTag() {
    if (!this.newTagName.trim()) return;
    this.tags.push({ name: this.newTagName, color: this.newTagColor });
    this.newTagName = '';
    this.newTagColor = 'Blue';
    this.showColorPicker = false;
  }

  removeTag(index: number) {
    this.tags.splice(index, 1);
  }

  selectColor(color: string) {
    this.newTagColor = color;
    this.showColorPicker = false;
  }

  toggleColorPicker() {
    this.showColorPicker = !this.showColorPicker;
  }

  getColorHex(colorName: string): string {
    const color = this.availableColors.find(c => c.value === colorName);
    return color ? color.hex : '#6b7280';
  }

  getStatusLabel(status: string): string {
    const statusObj = this.availableStatuses.find(s => s.value === status);
    return statusObj ? statusObj.label : status;
  }

  // dropdown helper
  getMemberName(userId: string): string {
    const member = this.members.find(m => m.userId === userId);
    return member ? (member.username || member.email) : 'Unknown User';
  }
}