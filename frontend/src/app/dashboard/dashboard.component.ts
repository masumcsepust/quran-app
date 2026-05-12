import { Component, OnInit, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ProgressService } from '../services/progress.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, TranslateModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class DashboardComponent implements OnInit {
  readonly auth = inject(AuthService);
  readonly progressService = inject(ProgressService);

  readonly avatarInitial = computed(() => {
    const name = this.auth.currentUser()?.username ?? 'U';
    return name.charAt(0).toUpperCase();
  });

  readonly weeklyPct = computed(() => {
    const xp = this.progressService.totalXp();
    return Math.min(100, Math.round((xp / 200) * 100));
  });

  readonly ringOffset = computed(() => {
    const circumference = 213;
    return circumference - (this.weeklyPct() / 100) * circumference;
  });

  readonly dayDots: { label: string; state: 'done' | 'today' | 'pending' }[] = (() => {
    const labels = ['S', 'M', 'T', 'W', 'T', 'F', 'S'];
    const todayIndex = new Date().getDay();
    return labels.map((label, i) => ({
      label,
      state: (i < todayIndex ? 'done' : i === todayIndex ? 'today' : 'pending') as 'done' | 'today' | 'pending'
    }));
  })();

  ngOnInit(): void {
    if (!this.progressService.isLoaded()) {
      this.progressService.loadSummary().subscribe();
    }
  }

  logout(): void {
    this.auth.logout();
  }
}
