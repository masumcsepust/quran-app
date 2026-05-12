import { HttpClient } from '@angular/common/http';
import { inject, Injectable, signal } from '@angular/core';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';

export interface ProgressSummary {
  currentStreakDays: number;
  totalXp: number;
  completedLessonsCount: number;
  isActivityRecordedToday: boolean;
}

export interface LessonCompletionResult {
  xpEarned: number;
  totalXp: number;
  completedLessonsCount: number;
  currentStreakDays: number;
}

@Injectable({ providedIn: 'root' })
export class ProgressService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/v1/progress';

  // Shared state — all components reading these signals stay in sync automatically.
  readonly currentStreak = signal(0);
  readonly totalXp = signal(0);
  readonly completedLessonsCount = signal(0);
  readonly isActivityRecordedToday = signal(false);
  readonly isLoaded = signal(false);

  loadSummary(): Observable<ProgressSummary> {
    return this.http.get<ProgressSummary>(`${this.apiUrl}/summary`).pipe(
      tap(s => this.applySnapshot(s))
    );
  }

  applyLessonCompletion(result: LessonCompletionResult): void {
    this.currentStreak.set(result.currentStreakDays);
    this.totalXp.set(result.totalXp);
    this.completedLessonsCount.set(result.completedLessonsCount);
    this.isActivityRecordedToday.set(true);
    this.isLoaded.set(true);
  }

  private applySnapshot(s: ProgressSummary): void {
    this.currentStreak.set(s.currentStreakDays);
    this.totalXp.set(s.totalXp);
    this.completedLessonsCount.set(s.completedLessonsCount);
    this.isActivityRecordedToday.set(s.isActivityRecordedToday);
    this.isLoaded.set(true);
  }
}
