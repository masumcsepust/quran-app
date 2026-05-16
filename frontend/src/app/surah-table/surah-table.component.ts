import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { QuranService, SurahListItem } from '../services/quran.service';
import { NavbarComponent } from '../navbar/navbar.component';

type RevelationType = 'all' | 'Meccan' | 'Medinan';

@Component({
  selector: 'app-surah-table',
  standalone: true,
  imports: [FormsModule, NavbarComponent],
  templateUrl: './surah-table.component.html',
  styleUrl: './surah-table.component.scss'
})
export class SurahTableComponent implements OnInit {
  private readonly quranService = inject(QuranService);
  private readonly router = inject(Router);

  readonly isLoading = signal(true);
  readonly error = signal('');
  readonly surahs = signal<SurahListItem[]>([]);

  readonly searchQuery = signal('');
  readonly revelationFilter = signal<RevelationType>('all');

  readonly filteredSurahs = computed(() => {
    const q = this.searchQuery().toLowerCase().trim();
    const type = this.revelationFilter();

    return this.surahs().filter(s => {
      const matchesType = type === 'all' || s.revelationType === type;
      if (!q) return matchesType;

      const matchesSearch =
        s.nameTransliterated.toLowerCase().includes(q) ||
        s.nameTranslation.toLowerCase().includes(q) ||
        s.arabicName.includes(q) ||
        String(s.number).includes(q);

      return matchesType && matchesSearch;
    });
  });

  readonly meccanCount = computed(() =>
    this.surahs().filter(s => s.revelationType === 'Meccan').length
  );

  readonly medinanCount = computed(() =>
    this.surahs().filter(s => s.revelationType === 'Medinan').length
  );

  ngOnInit(): void {
    this.quranService.getSurahs().subscribe({
      next: data => {
        this.surahs.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.error.set('Failed to load surahs. Please check your connection and try again.');
        this.isLoading.set(false);
      }
    });
  }

  openSurah(surah: SurahListItem): void {
    this.router.navigate(['/reading'], { queryParams: { surahId: surah.id } });
  }

  setSearch(value: string): void {
    this.searchQuery.set(value);
  }

  setFilter(type: RevelationType): void {
    this.revelationFilter.set(type);
  }

  readonly skeletonRows = Array.from({ length: 12 });
}
