import { HttpClient, HttpParams } from "@angular/common/http";
import { inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";

export interface TagDto { 
	name: string; 
	color: string; 
}

export interface TaskDto {
  taskId: string;
  title: string;
  description?: string;
  status: string; // si usas JsonStringEnumConverter vendrá string
  dueDate?: string;
  createdById: string;
  createdByName?: string;
  assignedToId?: string | null;
  assignedToName?: string | null;
  boardId: string;
  tags: TagDto[];
}

@Injectable({ providedIn: 'root' })
export class TasksService {
  http = inject(HttpClient);
  base = 'https://localhost:7262/api/Tasks';

  getFiltered(boardId: string, status: string, assignedUserId?: string, tagName?: string): Observable<TaskDto[]> {
    let params = new HttpParams()
      .set('BoardId', boardId)
      .set('Status', status);

    if (assignedUserId) params = params.set('AssignedUserId', assignedUserId);
    if (tagName) params = params.set('TagName', tagName);

    return this.http.get<TaskDto[]>(`${this.base}/filtered`, { params });
  }

  create(payload: any) { // payload según CreateTaskCommand del backend
    return this.http.post<{ taskId: string }>(`${this.base}`, payload);
  }

  update(id: string, payload: any) { return this.http.put(`${this.base}/${id}`, payload); }
  delete(id: string) { return this.http.delete(`${this.base}/${id}`); }
}
