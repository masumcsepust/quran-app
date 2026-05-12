import { Component, computed, inject, signal } from '@angular/core';
import { NavigationEnd, Router, RouterLink, RouterOutlet } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { filter, map } from 'rxjs/operators';
import { AuthService } from './services/auth.service';
import { LanguageService } from './services/language.service';
import { TranslateModule } from '@ngx-translate/core';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, TranslateModule],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss'
})
export class AppComponent {
  readonly auth = inject(AuthService);
  readonly langService = inject(LanguageService);
  private readonly router = inject(Router);

  readonly currentUrl = toSignal(
    this.router.events.pipe(
      filter(e => e instanceof NavigationEnd),
      map(e => {
        this.isMobileSidebarOpen.set(false);
        return (e as NavigationEnd).urlAfterRedirects;
      })
    ),
    { initialValue: this.router.url }
  );

  readonly isMobileSidebarOpen = signal(false);

  readonly showSidebar = computed(() => {
    const url = this.currentUrl();
    return !url.startsWith('/login') && !url.startsWith('/register');
  });

  isActive(path: string): boolean {
    return this.currentUrl().startsWith(path);
  }

  get avatarInitial(): string {
    return (this.auth.currentUser()?.username ?? 'U').charAt(0).toUpperCase();
  }

  toggleSidebar(): void {
    this.isMobileSidebarOpen.update(v => !v);
  }

  closeSidebar(): void {
    this.isMobileSidebarOpen.set(false);
  }
}
