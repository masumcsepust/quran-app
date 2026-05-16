import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { LearningService, LessonItem } from '../../services/learning.service';
import { LanguageService } from '../../services/language.service';
import { PhonicsPlayerComponent } from '../../phonics-player/phonics-player.component';

export interface TajweedLesson {
  id: number;
  arabicChar: string;
  name: string;
  subtitle: string;
  duration: string;
  type: 'free' | 'premium';
  completed: boolean;
  contentId: number;
}

@Component({
  selector: 'app-tajweed-lesson',
  imports: [RouterLink, PhonicsPlayerComponent],
  templateUrl: './tajweed-lesson.component.html',
  styleUrl: './tajweed-lesson.component.scss'
})
export class TajweedLessonComponent {
  private readonly learningService = inject(LearningService);
  private readonly languageService = inject(LanguageService);
  private readonly router = inject(Router);

  readonly isLoading = signal(true);
  readonly isCompleting = signal(false);
  readonly isCompleted = signal(false);
  readonly errorMessage = signal('');
  readonly toast = signal<{ visible: boolean; message: string }>({ visible: false, message: '' });

  readonly selectedId = signal<number>(1);
  readonly lessons = signal<TajweedLesson[]>([]);

  readonly selectedLesson = computed(() =>
    this.lessons().find(l => l.id === this.selectedId()) ?? this.lessons()[0]
  );

  readonly completedCount = computed(() =>
    this.lessons().filter(l => l.completed).length
  );

  readonly progressPct = computed(() => {
    const total = this.lessons().length;
    return total === 0 ? 0 : Math.round((this.completedCount() / total) * 100);
  });

  constructor() {
    effect(() => {
      // Access currentLang to track it
      this.languageService.currentLang();
      untracked(() => this.loadLessons());
    });
  }

  private loadLessons(): void {
    this.isLoading.set(true);
    this.learningService.getLessons().subscribe({
      next: items => {
        this.lessons.set(items.map(item => ({
          id: item.id,
          arabicChar: item.arabicText,
          name: item.title,
          subtitle: item.description,
          duration: `${Math.round(item.rewardXp / 5)} min`,
          type: item.isPremium ? 'premium' : 'free',
          completed: item.isCompleted,
          contentId: item.id
        })));
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  selectLesson(lesson: TajweedLesson): void {
    this.selectedId.set(lesson.id);
    this.isCompleted.set(false);
    this.errorMessage.set('');
  }

  finishLesson(): void {
    const lesson = this.selectedLesson();
    if (!lesson || this.isCompleting() || lesson.completed || lesson.type === 'premium') return;

    const lessonId = lesson.id;
    this.isCompleting.set(true);
    this.errorMessage.set('');

    this.learningService.completeLesson(lesson.contentId).subscribe({
      next: result => {
        this.isCompleting.set(false);
        this.isCompleted.set(true);
        this.lessons.update(ls =>
          ls.map(l => l.id === lessonId ? { ...l, completed: true } : l)
        );
        this.showToast(`+${result.xpEarned} XP Earned! 🌟`);
      },
      error: () => {
        this.isCompleting.set(false);
        this.errorMessage.set('Could not save progress. Please try again.');
      }
    });
  }

  goToDashboard(): void {
    this.router.navigate(['/dashboard']);
  }

  private showToast(message: string): void {
    this.toast.set({ visible: true, message });
    setTimeout(() => this.toast.set({ visible: false, message: '' }), 3500);
  }
}
