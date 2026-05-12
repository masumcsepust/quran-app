import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { ProgressService } from '../services/progress.service';
import { ProfileBadge, ProfileData, ProfileService } from '../services/profile.service';

export interface SettingsItem {
  icon: string;
  label: string;
  detail?: string;
}

@Component({
  selector: 'app-profile',
  imports: [],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit {
  readonly auth = inject(AuthService);
  readonly progressService = inject(ProgressService);
  private readonly profileService = inject(ProfileService);

  readonly isLoading = signal(true);
  readonly isPremium = signal(true);
  readonly planName = signal('Premium Monthly');
  readonly renewalDate = signal('June 11, 2026');

  private readonly profileData = signal<ProfileData | null>(null);

  readonly avatarInitial = computed(() =>
    (this.auth.currentUser()?.username ?? 'U').charAt(0).toUpperCase()
  );

  readonly userLevel = computed(() =>
    this.profileData()?.userLevel ?? this.computeLevel()
  );

  readonly badges = computed<ProfileBadge[]>(() =>
    this.profileData()?.badges ?? []
  );

  readonly earnedBadgesCount = computed(() =>
    this.badges().filter(b => b.earned).length
  );

  readonly xpBarWidth = computed(() => {
    const xp = this.profileData()?.totalXp ?? this.progressService.totalXp();
    return Math.min(100, Math.round((xp / 500) * 100)) + '%';
  });

  readonly totalXp = computed(() =>
    this.profileData()?.totalXp ?? this.progressService.totalXp()
  );

  readonly currentStreak = computed(() =>
    this.profileData()?.currentStreak ?? this.progressService.currentStreak()
  );

  readonly completedLessonsCount = computed(() =>
    this.profileData()?.completedLessonsCount ?? this.progressService.completedLessonsCount()
  );

  readonly settingsItems: SettingsItem[] = [
    { icon: '🔔', label: 'Notifications & Reminders', detail: 'Daily at 6:00 AM' },
    { icon: '🌐', label: 'Language & Translation',    detail: 'English (Sahih Int.)' },
    { icon: '🎨', label: 'Display & Font Size',       detail: 'System default' },
    { icon: '🤲', label: 'Dua & Remembrance',         detail: 'Morning & Evening' },
    { icon: '🔒', label: 'Privacy & Security' },
    { icon: '💬', label: 'Help & Support' },
    { icon: '⭐', label: 'Rate the App' }
  ];

  ngOnInit(): void {
    this.profileService.getProfile().subscribe({
      next: data => {
        this.profileData.set(data);
        if (!this.progressService.isLoaded()) {
          this.progressService.applyLessonCompletion({
            xpEarned: 0,
            totalXp: data.totalXp,
            completedLessonsCount: data.completedLessonsCount,
            currentStreakDays: data.currentStreak
          });
        }
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  logout(): void {
    this.auth.logout();
  }

  private computeLevel(): string {
    const xp = this.progressService.totalXp();
    if (xp >= 500) return 'Advanced Reciter';
    if (xp >= 200) return 'Intermediate Reciter';
    if (xp >= 50)  return 'Beginner Reciter';
    return 'New Learner';
  }
}
