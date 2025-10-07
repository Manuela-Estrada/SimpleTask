import { HttpClient, HttpParams } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";

export interface TagDTO {
  name: string;
  color: string; // String instead of enum (backend handles serialization)
}

// Available colors for tags (matching your backend enum)
export const TAG_COLORS = [
  { name: 'Red', value: 'Red', hex: '#ff0000ff' },
  { name: 'Blue', value: 'Blue', hex: '#00e5ff' },
  { name: 'Green', value: 'Green', hex: '#0fffafff' },
  { name: 'Yellow', value: 'Yellow', hex: '#faff00' },
  { name: 'Purple', value: 'Purple', hex: '#d45dffff' },
  { name: 'Orange', value: 'Orange', hex: '#ff8832ff' },
  { name: 'Pink', value: 'Pink', hex: '#ff46bbff' },
  { name: 'Gray', value: 'Gray', hex: '#6b7280' }
] as const;

export interface CreateTaskRequest {
  title: string;
  description: string;
  status: string; // String instead of enum (backend handles serialization)
  dueDate?: Date | null; // ISO string format
  createdBy: string; // GUID as string
  assignedUserId?: string | null; // GUID as string, optional
  boardId: string; // GUID as string
  tags?: TagDTO[]; // Optional list of tags
}

export interface UpdateTaskRequest {
  taskId: string; // Task ID must be included in the body
  title: string;
  description: string;
  status: string;
  dueDate?: Date | null;
  assignedUserId?: string | null;
  boardId: string; 
  tags?: TagDTO[];
}

export interface UpdateTaskStatusRequest {
  taskId: string; // Task ID to update
  status: string; 
}

export interface DeleteTaskRequest {
  taskId: string; // Task ID to delete
  requestingUserId: string; // User ID making the request
}

export interface TaskDto {
  taskId: string;
  title: string;
  description?: string;
  status: string; 
  dueDate?: string;
  createdById: string;
  createdByName?: string;
  assignedToId?: string | null;
  assignedToName?: string | null;
  boardId: string;
  tags: TagDTO[];
}

@Injectable({ providedIn: 'root' })
export class TasksService {
  http = inject(HttpClient);
  base = 'https://localhost:7262/api/Task';

  getFiltered(boardId: string, status: string, assignedUserId?: string, tagName?: string): Observable<TaskDto[]> {
    let params = new HttpParams()
      .set('BoardId', boardId)
      .set('Status', status);

    if (assignedUserId) params = params.set('AssignedUserId', assignedUserId);
    if (tagName) params = params.set('TagName', tagName);

    return this.http.get<TaskDto[]>(`${this.base}/filtered`, { params });
  }

  getById(taskId: string): Observable<TaskDto> {
    return this.http.get<TaskDto>(`${this.base}/${taskId}`);
  }

  create(request: CreateTaskRequest): Observable<{ taskId: string }> {
    return this.http.post<{ taskId: string }>(`${this.base}`, request);
  }

  update(id: string, request: UpdateTaskRequest): Observable<any> { 
    return this.http.put(`${this.base}/${id}`, request); 
  }

  updateStatus(id: string, request: UpdateTaskStatusRequest): Observable<any> { 
    return this.http.put(`${this.base}/${id}/status`, request); 
  }

  delete(id: string, request: DeleteTaskRequest): Observable<any> { 
    return this.http.delete(`${this.base}/${id}`, { body: request }); 
  }
}
