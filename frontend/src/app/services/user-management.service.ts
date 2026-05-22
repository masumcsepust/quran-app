import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface UserDto {
  id: number;
  username: string;
  email: string;
  role: string;
  createdAt: string;
}

export interface UpdateUserRequest {
  username: string;
  role: number;
}

export const ROLE_VALUES: Record<string, number> = { Student: 0, Imam: 1, Admin: 2 };
export const ROLE_NAMES = ['Student', 'Imam', 'Admin'];

@Injectable({ providedIn: 'root' })
export class UserManagementService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/v1/users';

  getAll(): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(this.baseUrl);
  }

  getByRole(role: number): Observable<UserDto[]> {
    return this.http.get<UserDto[]>(`${this.baseUrl}/by-role`, { params: { role } });
  }

  getById(id: number): Observable<UserDto> {
    return this.http.get<UserDto>(`${this.baseUrl}/${id}`);
  }

  updateRole(id: number, role: number): Observable<UserDto> {
    return this.http.put<UserDto>(`${this.baseUrl}/${id}/role`, { role });
  }

  update(id: number, request: UpdateUserRequest): Observable<UserDto> {
    return this.http.put<UserDto>(`${this.baseUrl}/${id}`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
