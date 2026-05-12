import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { LessonCompletionResult, ProgressService } from './progress.service';

export interface LessonItem {
  id: number;
  title: string;
  arabicText: string;
  description: string;
  rewardXp: number;
  isPremium: boolean;
  isCompleted: boolean;
}

export interface CompleteLessonRequest {
  contentId: number;
}

@Injectable({ providedIn: 'root' })
export class LearningService {
  private readonly http = inject(HttpClient);
  private readonly progressService = inject(ProgressService);
  private readonly apiUrl = '/api/v1/learning';

  getLessons(): Observable<LessonItem[]> {
    return this.http.get<LessonItem[]>(`${this.apiUrl}/lessons`);
  }

  completeLesson(contentId: number): Observable<LessonCompletionResult> {
    return this.http
      .post<LessonCompletionResult>(`${this.apiUrl}/complete-lesson`, { contentId })
      .pipe(
        tap(result => this.progressService.applyLessonCompletion(result))
      );
  }
}
