import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { TaskDto, TasksService, TAG_COLORS } from '../../../core/services/task.service';
import { firstValueFrom } from 'rxjs';


@Component({
  selector: 'app-board-page',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './board-page.component.html',
  styleUrls: ['./board-page.component.scss']
})
export class BoardPageComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private tasksService = inject(TasksService);

  orgId!: string;
  boardId!: string;

  tasks: TaskDto[] = [];
  loading = false;
  errorMessage = '';

  statuses = ['ToDo', 'InProgress', 'InReview', 'Done']; // tus enums como string

  ngOnInit(): void {
    this.orgId = this.route.snapshot.paramMap.get('orgId')!;
    this.boardId = this.route.snapshot.paramMap.get('boardId')!;
    this.loadTasks();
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
          const tasksForStatus = await firstValueFrom(this.tasksService.getFiltered(this.boardId, status));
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
}
