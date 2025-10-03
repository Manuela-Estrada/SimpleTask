import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { CreateTaskRequest, TagDTO, TasksService, TAG_COLORS } from '../../../core/services/task.service';
import { UserDto, UsersService } from '../../../core/services/user.service';

@Component({
  selector: 'app-create-task',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './create-task.component.html',
  styleUrls: ['./create-task.component.scss']
})
export class CreateTaskComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private tasksService = inject(TasksService);
  private userService = inject(UsersService);
  private authService = inject(AuthService);

  orgId!: string;
  boardId!: string;

  title = '';
  description = '';
  status = 'ToDo'; // Default to ToDo (matches backend enum)
  dueDate: string = '';
  assignedUserId: string | null = null;

  // Available status options
  availableStatuses = [
    { value: 'ToDo', label: 'To Do' },
    { value: 'InProgress', label: 'In Progress' },
    { value: 'InReview', label: 'In Review' },
    { value: 'Done', label: 'Done' }
  ];

  tags: TagDTO[] = [];
  newTagName = '';
  newTagColor = 'Blue'; // Default to Blue (backend enum value)
  showColorPicker = false;

  // Available colors
  availableColors = TAG_COLORS;

  members: UserDto[] = [];

  loading = false;
  errorMessage = '';

  ngOnInit(): void {
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.boardId = this.route.snapshot.paramMap.get('boardId')!;

    // cargar usuarios de la organización
    this.userService.getUsersByOrganization(this.orgId).subscribe({
      next: (res) => this.members = res,
      error: (err) => console.error(err)
    });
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

  addTag() {
    if (!this.newTagName.trim()) return;
    this.tags.push({ name: this.newTagName, color: this.newTagColor });
    this.newTagName = '';
    this.newTagColor = 'Blue'; // Reset to default
    this.showColorPicker = false;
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

  removeTag(index: number) {
    this.tags.splice(index, 1);
  }

  async createTask() {
    if (!this.title.trim()) {
      this.errorMessage = 'Title is required';
      return;
    }

    const payload = {
      title: this.title,
      description: this.description,
      status: this.status,
      dueDate: this.dueDate ? new Date(this.dueDate) : null,
      createdBy: this.authService.getUserId(),
      boardId: this.boardId,
      assignedUserId: this.assignedUserId, // Fixed: was assignedToId, now assignedUserId
      tags: this.tags
    } as CreateTaskRequest;

    this.loading = true;
    this.tasksService.create(payload).subscribe({
      next: (res) => {
        console.log('Task created', res);
        this.router.navigate(['/org', this.orgId, 'board', this.boardId]);
      },
      error: (err) => {
        console.error('Error creating task: ', err);
        this.errorMessage = this.parseBackendError(err);
        this.loading = false;
      }
    });
  }

  cancel() {
    this.router.navigate(['/org', this.orgId, 'board', this.boardId]);
  }
}
