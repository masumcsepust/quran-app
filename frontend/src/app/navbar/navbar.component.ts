import { Component, computed, inject, OnInit } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map } from 'rxjs/operators';
import { NavigationEnd } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ProgressService } from '../services/progress.service';
import { LanguageService } from '../services/language.service';

interface NavLink {
  path: string;
  label: string;
  icon: string;
}

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss'
})
export class NavbarComponent implements OnInit {
  readonly auth = inject(AuthService);
  readonly progress = inject(ProgressService);
  readonly langService = inject(LanguageService);
  private readonly router = inject(Router);

  readonly currentUrl = toSignal(
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd),
      map(e => (e as NavigationEnd).urlAfterRedirects)
    ),
    { initialValue: this.router.url }
  );

  readonly avatarInitial = computed(() =>
    (this.auth.currentUser()?.username ?? 'U').charAt(0).toUpperCase()
  );

  readonly username = computed(() =>
    this.auth.currentUser()?.username ?? 'Learner'
  );

  readonly isAdmin = computed(() => this.auth.currentUser()?.role === 'Admin');

  readonly pageTitle = computed(() => {
    const url = this.currentUrl();
    if (url.startsWith('/dashboard'))    return 'Dashboard';
    if (url.startsWith('/explore'))      return 'Explore Surahs';
    if (url.startsWith('/pronunciation')) return 'Pronunciation';
    if (url.startsWith('/lesson'))       return 'Tajweed Lessons';
    if (url.startsWith('/reading'))      return 'Quran Reading';
    if (url.startsWith('/imam-hiring'))       return 'Imam Hiring';
    if (url.startsWith('/live-verification')) return 'Live Check';
    if (url.startsWith('/letters'))           return 'Arabic Letters';
    if (url.startsWith('/profile'))           return 'My Profile';
    if (url.startsWith('/admin/users'))         return 'Manage Users';
    if (url.startsWith('/admin/letters'))       return 'Manage Letters';
    if (url.match(/\/admin\/surahs\/\d+\/ayahs\/\d+\/words/)) return 'Manage Words';
    if (url.match(/\/admin\/surahs\/\d+\/ayahs/)) return 'Manage Ayahs';
    if (url.startsWith('/admin/surahs'))        return 'Manage Surahs';
    return 'NurQalam';
  });

  readonly navLinks: NavLink[] = [
    { path: '/dashboard',     label: 'Home',       icon: 'home'    },
    { path: '/explore',       label: 'Explore',    icon: 'explore' },
    { path: '/pronunciation', label: 'Pronounce',  icon: 'mic'     },
    { path: '/lesson/tajweed', label: 'Lessons',   icon: 'lesson'  },
    { path: '/reading',       label: 'Reading',    icon: 'reading' },
    { path: '/imam-hiring',      label: 'Imam Hiring', icon: 'hire'  },
    { path: '/live-verification', label: 'Live Check', icon: 'live' },
  ];

  isActive(path: string): boolean {
    const url = this.currentUrl();
    if (path === '/lesson/tajweed')  return url.startsWith('/lesson');
    if (path === '/pronunciation')   return url.startsWith('/pronunciation');
    if (path === '/admin/surahs')    return url.startsWith('/admin/surahs');
    return url.startsWith(path);
  }

  ngOnInit(): void {
    if (!this.progress.isLoaded()) {
      this.progress.loadSummary().subscribe();
    }
  }

  logout(): void {
    this.auth.logout();
  }
}
