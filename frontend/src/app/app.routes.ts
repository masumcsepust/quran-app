import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { guestGuard } from './guards/guest.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login.component').then(m => m.LoginComponent),
    canActivate: [guestGuard]
  },
  {
    path: 'register',
    loadComponent: () => import('./auth/register/register.component').then(m => m.RegisterComponent),
    canActivate: [guestGuard]
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [authGuard]
  },
  {
    path: 'explore',
    loadComponent: () => import('./surah-table/surah-table.component').then(m => m.SurahTableComponent),
    canActivate: [authGuard]
  },
  {
    path: 'pronunciation',
    redirectTo: 'pronunciation/1',
    pathMatch: 'full'
  },
  {
    path: 'pronunciation/:id',
    loadComponent: () => import('./speaking-emoji/speaking-emoji.component').then(m => m.SpeakingEmojiComponent),
    canActivate: [authGuard]
  },
  {
    path: 'lesson/tajweed',
    loadComponent: () => import('./lesson/tajweed-lesson/tajweed-lesson.component').then(m => m.TajweedLessonComponent),
    canActivate: [authGuard]
  },
  {
    path: 'reading',
    loadComponent: () => import('./reading/reading.component').then(m => m.ReadingComponent),
    canActivate: [authGuard]
  },
  {
    path: 'profile',
    loadComponent: () => import('./profile/profile.component').then(m => m.ProfileComponent),
    canActivate: [authGuard]
  },
  {
    path: 'lip-sync',
    loadComponent: () => import('./lip-sync-studio/lip-sync-studio.component').then(m => m.LipSyncStudioComponent),
    canActivate: [authGuard]
  },
  {
    path: 'imam-hiring',
    loadComponent: () => import('./imam-hiring/imam-hiring.component').then(m => m.ImamHiringComponent),
    canActivate: [authGuard]
  },
  {
    path: 'live-verification',
    loadComponent: () => import('./live-verification/live-verification.component').then(m => m.LiveVerificationComponent),
    canActivate: [authGuard]
  },
  {
    path: 'letters',
    loadComponent: () => import('./letter-learning/letter-learning.component').then(m => m.LetterLearningComponent),
    canActivate: [authGuard]
  },
  {
    path: 'admin/users',
    loadComponent: () => import('./admin/admin-users.component').then(m => m.AdminUsersComponent),
    canActivate: [authGuard, roleGuard('Admin')]
  },
  {
    path: 'admin/letters',
    loadComponent: () => import('./admin/admin-letters.component').then(m => m.AdminLettersComponent),
    canActivate: [authGuard, roleGuard('Admin')]
  },
  {
    path: 'admin/surahs',
    loadComponent: () => import('./admin/admin-surahs.component').then(m => m.AdminSurahsComponent),
    canActivate: [authGuard, roleGuard('Admin')]
  },
  {
    path: 'admin/surahs/:surahId/ayahs',
    loadComponent: () => import('./admin/admin-ayahs.component').then(m => m.AdminAyahsComponent),
    canActivate: [authGuard, roleGuard('Admin')]
  },
  {
    path: 'admin/words',
    loadComponent: () => import('./admin/admin-words.component').then(m => m.AdminWordsComponent),
    canActivate: [authGuard, roleGuard('Admin')]
  },
];
