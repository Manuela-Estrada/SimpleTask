import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

export interface UserDto { userId: string; email: string; username?: string; }

@Injectable({ providedIn: 'root' })
export class UsersService {
    
  private baseUrl = 'https://localhost:7262/api/Users';

  constructor(private http: HttpClient) {}

  getUserById(userId: string): Observable<UserDto> {
    return this.http.get<UserDto>(`${this.baseUrl}/${userId}`);
  }

	// para el dropdown de asignar usuarios a tareas
  getUsersByOrganization(orgId: string): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${this.baseUrl}/${orgId}/users`);
  }
}
