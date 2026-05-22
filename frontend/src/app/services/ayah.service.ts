import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface AyahDto {
  id: number;
  surahId: number;
  number: number;
  arabicText: string;
  arabicHtml: string;
  translation: string;
  translationBn: string;
}

export interface SaveAyahRequest {
  number: number;
  arabicText: string;
  arabicHtml: string;
  translation: string;
  translationBn: string;
}

@Injectable({ providedIn: 'root' })
export class AyahService {
  private readonly http = inject(HttpClient);

  private base(surahId: number): string {
    return `/api/v1/surahs/${surahId}/ayahs`;
  }

  getBySurah(surahId: number): Observable<AyahDto[]> {
    return this.http.get<AyahDto[]>(this.base(surahId));
  }

  getById(surahId: number, ayahId: number): Observable<AyahDto> {
    return this.http.get<AyahDto>(`${this.base(surahId)}/${ayahId}`);
  }

  create(surahId: number, req: SaveAyahRequest): Observable<AyahDto> {
    return this.http.post<AyahDto>(this.base(surahId), req);
  }

  update(surahId: number, ayahId: number, req: SaveAyahRequest): Observable<AyahDto> {
    return this.http.put<AyahDto>(`${this.base(surahId)}/${ayahId}`, req);
  }

  delete(surahId: number, ayahId: number): Observable<void> {
    return this.http.delete<void>(`${this.base(surahId)}/${ayahId}`);
  }
}
