import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Board {
  boardId?: string;
  name: string;
  organizationId: string;
}

@Injectable({ providedIn: 'root' })
export class BoardsService {
  private http = inject(HttpClient);
  private baseUrl = 'https://localhost:7262/api/Boards'; // 👈 tu endpoint

  getBoardsByOrganization(orgId: string): Observable<Board[]> {
    return this.http.get<Board[]>(`${this.baseUrl}/byOrganization`, {
      params: { organizationId: orgId }
    });
  }

  createBoard(board: Board): Observable<Board> {
    return this.http.post<Board>(`${this.baseUrl}`, board);
  }

  getBoardById(boardId: string): Observable<Board> {
    return this.http.get<Board>(`${this.baseUrl}/${boardId}`);
  }
}
