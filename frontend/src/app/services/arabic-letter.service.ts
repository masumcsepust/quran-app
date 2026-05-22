import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface ArabicLetterDto {
  id: number;
  letterName: string;
  arabicChar: string;
  audioUrl: string;
  visemeTimelineJson: string;
}

export interface SaveArabicLetterRequest {
  letterName: string;
  arabicChar: string;
  audioUrl: string;
  visemeTimelineJson: string;
}

@Injectable({ providedIn: 'root' })
export class ArabicLetterService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/arabic-letters';

  getAll(): Observable<ArabicLetterDto[]> {
    return this.http.get<ArabicLetterDto[]>(this.base);
  }

  getById(id: number): Observable<ArabicLetterDto> {
    return this.http.get<ArabicLetterDto>(`${this.base}/${id}`);
  }

  create(req: SaveArabicLetterRequest): Observable<ArabicLetterDto> {
    return this.http.post<ArabicLetterDto>(this.base, req);
  }

  update(id: number, req: SaveArabicLetterRequest): Observable<ArabicLetterDto> {
    return this.http.put<ArabicLetterDto>(`${this.base}/${id}`, req);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.base}/${id}`);
  }
}
