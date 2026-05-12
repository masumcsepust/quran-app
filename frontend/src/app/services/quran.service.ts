import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface SurahListItem {
  id: number;
  number: number;
  arabicName: string;
  nameTransliterated: string;
  nameTranslation: string;
  totalAyahs: number;
  revelationType: string;
  juzNumber: number;
}

export interface AyahItem {
  number: number;
  arabicText: string;
  arabicHtml: string;
  translation: string;
}

export interface SurahDetail extends SurahListItem {
  surahId: number;
  ayahs: AyahItem[];
}

@Injectable({ providedIn: 'root' })
export class QuranService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/v1/quran';

  getSurahs(): Observable<SurahListItem[]> {
    return this.http.get<SurahListItem[]>(`${this.apiUrl}/surahs`);
  }

  getSurahAyahs(surahId: number): Observable<SurahDetail> {
    return this.http.get<SurahDetail>(`${this.apiUrl}/surahs/${surahId}/ayahs`);
  }
}
