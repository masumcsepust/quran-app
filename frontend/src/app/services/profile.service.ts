import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ProfileBadge {
  id: number;
  icon: string;
  label: string;
  condition: string;
  earned: boolean;
}

export interface ProfileData {
  username: string;
  email: string;
  userLevel: string;
  totalXp: number;
  currentStreak: number;
  completedLessonsCount: number;
  badges: ProfileBadge[];
}

@Injectable({ providedIn: 'root' })
export class ProfileService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/v1/profile';

  getProfile(): Observable<ProfileData> {
    return this.http.get<ProfileData>(this.apiUrl);
  }
}
