import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface WordDto {
  id: number;
  verseId: number;
  wordOrdered: number;
  textAr: string;
  textBn: string;
  textEn: string;
}

export interface SaveWordRequest {
  wordOrdered: number;
  textAr: string;
  textBn: string;
  textEn: string;
}

export interface BulkUploadResult {
  inserted: number;
  updated: number;
  skipped: number;
}

export interface ProcessWordsResult {
  ayahsProcessed: number;
  inserted: number;
  updated: number;
}

@Injectable({ providedIn: 'root' })
export class WordService {
  private readonly http = inject(HttpClient);

  private base(ayahId: number): string {
    return `/api/v1/ayahs/${ayahId}/words`;
  }

  getByAyah(ayahId: number): Observable<WordDto[]> {
    return this.http.get<WordDto[]>(this.base(ayahId));
  }

  getById(ayahId: number, wordId: number): Observable<WordDto> {
    return this.http.get<WordDto>(`${this.base(ayahId)}/${wordId}`);
  }

  create(ayahId: number, req: SaveWordRequest): Observable<WordDto> {
    return this.http.post<WordDto>(this.base(ayahId), req);
  }

  update(ayahId: number, wordId: number, req: SaveWordRequest): Observable<WordDto> {
    return this.http.put<WordDto>(`${this.base(ayahId)}/${wordId}`, req);
  }

  delete(ayahId: number, wordId: number): Observable<void> {
    return this.http.delete<void>(`${this.base(ayahId)}/${wordId}`);
  }

  bulkUpload(ayahId: number, file: File): Observable<BulkUploadResult> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<BulkUploadResult>(`${this.base(ayahId)}/bulk-upload`, form);
  }

  processSurahWords(surahId: number): Observable<ProcessWordsResult> {
    return this.http.post<ProcessWordsResult>(`/api/v1/surahs/${surahId}/process-words`, {});
  }
}
