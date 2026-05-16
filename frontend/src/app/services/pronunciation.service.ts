import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface VisemeDto {
  start: number;
  end: number;
  mouth: string;
}

export interface LetterPronunciationDto {
  id: number;
  letterName: string;
  arabicChar: string;
  audioUrl: string;
  visemeTimeline: VisemeDto[];
}

export interface LetterSummaryDto {
  id: number;
  letterName: string;
  arabicChar: string;
}

@Injectable({ providedIn: 'root' })
export class PronunciationService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/pronunciation';

  getLetter(id: number): Observable<LetterPronunciationDto> {
    return this.http.get<LetterPronunciationDto>(`${this.base}/letters/${id}`);
  }

  getAllLetters(): Observable<LetterSummaryDto[]> {
    return this.http.get<LetterSummaryDto[]>(`${this.base}/letters`);
  }
}
