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

export interface Organization {
  organizationId: string;
  name: string;
}

export interface OrganizationDetails {
  id: string;
  name: string;
  isActive: boolean;
}

export interface Board {
  boardId: string;
  name: string;
  organizationId: string;
}

export interface AddUserToOrganizationRequest {
  organizationId: string;
  email: string;
  role: 'Owner' | 'Admin' | 'Member';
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

  getOrganizationsByUser(userId: string): Observable<Organization[]> {
    return this.http.get<Organization[]>(`${this.baseUrl}/byUser`, { params: { userId : userId } });
  }

  getOrganizationsByUserStats(userId: string): Observable<OrganizationDetails[]> {
    return this.http.get<OrganizationDetails[]>(`${this.baseUrl}/byUser`, { params: { userId : userId } });
  }

  getOrganizationById(organizationId: string): Observable<Organization> {
    return this.http.get<Organization>(`${this.baseUrl}/${organizationId}`);
  }

  addUserToOrganization(organizationId: string, request: AddUserToOrganizationRequest): Observable<void> {
    return this.http.post<void>(`${this.baseUrl}/${organizationId}/addUser`, request);
  }
}
