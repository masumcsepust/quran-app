import { Component, effect, inject, signal, untracked } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { QuranService } from '../services/quran.service';
import { LanguageService } from '../services/language.service';

export interface Ayah {
  number: number;
  arabicHtml: SafeHtml;
  translation: string;
}

export interface TajweedRule {
  label: string;
  colorVar: string;
}

export interface SurahMeta {
  name: string;
  arabicName: string;
  totalAyahs: number;
  revelationType: string;
  juzNumber: number;
}

@Component({
  selector: 'app-reading',
  imports: [RouterLink],
  templateUrl: './reading.component.html',
  styleUrl: './reading.component.scss'
})
export class ReadingComponent {
  private readonly sanitizer = inject(DomSanitizer);
  private readonly quranService = inject(QuranService);
  private readonly languageService = inject(LanguageService);

  readonly isLoading = signal(true);
  readonly showTranslation = signal(true);
  readonly activeAyah = signal(1);
  readonly isPlaying = signal(false);
  readonly fontSize = signal(28);

  readonly surahMeta = signal<SurahMeta>({
    name: 'Al-Baqarah',
    arabicName: 'البقرة',
    totalAyahs: 286,
    revelationType: 'Medinan',
    juzNumber: 1
  });

  readonly ayahs = signal<Ayah[]>([]);

  readonly tajweedRules: TajweedRule[] = [
    { label: 'Ghunnah',  colorVar: '--tj-ghunna' },
    { label: 'Madd',     colorVar: '--tj-madd' },
    { label: 'Qalqalah', colorVar: '--tj-qalqalah' },
    { label: 'Ikhfa',    colorVar: '--tj-ikhfa' },
    { label: 'Idgham',   colorVar: '--tj-idgham' }
  ];

  constructor() {
    effect(() => {
      this.languageService.currentLang();
      untracked(() => this.loadSurah());
    });
  }

  private loadSurah(): void {
    this.isLoading.set(true);
    this.quranService.getSurahAyahs(2).subscribe({
      next: detail => {
        this.surahMeta.set({
          name: detail.nameTransliterated,
          arabicName: detail.arabicName,
          totalAyahs: detail.totalAyahs,
          revelationType: detail.revelationType,
          juzNumber: detail.juzNumber
        });
        this.ayahs.set(
          detail.ayahs.map(a => ({
            number: a.number,
            arabicHtml: this.trust(a.arabicHtml),
            translation: a.translation
          }))
        );
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
      }
    });
  }

  toggleTranslation(): void {
    this.showTranslation.update(v => !v);
  }

  selectAyah(num: number): void {
    this.activeAyah.set(num);
    this.isPlaying.set(true);
  }

  togglePlay(): void {
    this.isPlaying.update(v => !v);
  }

  prevAyah(): void {
    if (this.activeAyah() > 1) this.activeAyah.update(v => v - 1);
  }

  nextAyah(): void {
    if (this.activeAyah() < this.ayahs().length) this.activeAyah.update(v => v + 1);
  }

  increaseFontSize(): void {
    if (this.fontSize() < 40) this.fontSize.update(v => v + 2);
  }

  decreaseFontSize(): void {
    if (this.fontSize() > 20) this.fontSize.update(v => v - 2);
  }

  private trust(html: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(html);
  }
}
