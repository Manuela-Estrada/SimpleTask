// src/app/core/services/organization.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Invite {
  email: string;
  role: 'Owner' | 'Admin' | 'Member';
}

export interface CreateOrganizationRequest {
  name: string;
  invites: Invite[];
}

@Injectable({
  providedIn: 'root'
})
export class OrganizationService {
  private baseUrl = 'https://localhost:7262/api/Organizations';

  constructor(private http: HttpClient) {}

  createCollabOrganization(request: CreateOrganizationRequest): Observable<{ organizationId: string }> {
    return this.http.post<{ organizationId: string }>(`${this.baseUrl}/collab`, request);
  }
}
