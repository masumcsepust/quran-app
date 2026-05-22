import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface SurahDto {
  id: number;
  number: number;
  arabicName: string;
  nameTransliterated: string;
  nameTranslation: string;
  nameTranslationBn: string;
  totalAyahs: number;
  revelationType: string;
  juzNumber: number;
}

export interface SaveSurahRequest {
  number: number;
  arabicName: string;
  nameTransliterated: string;
  nameTranslation: string;
  nameTranslationBn: string;
  totalAyahs: number;
  revelationType: string;
  juzNumber: number;
}

@Injectable({ providedIn: 'root' })
export class SurahService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/surahs';

  getAll(): Observable<SurahDto[]> {
    return this.http.get<SurahDto[]>(this.base);
  }

  getById(id: number): Observable<SurahDto> {
    return this.http.get<SurahDto>(`${this.base}/${id}`);
  }

  create(req: SaveSurahRequest): Observable<SurahDto> {
    return this.http.post<SurahDto>(this.base, req);
  }

  update(id: number, req: SaveSurahRequest): Observable<SurahDto> {
    return this.http.put<SurahDto>(`${this.base}/${id}`, req);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
