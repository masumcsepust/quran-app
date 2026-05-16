import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

export interface VisemeFrame { start: number; end: number; mouth: string; }

export interface AnalyzeResponse {
  duration:   number;
  frameCount: number;
  mouthCues:  VisemeFrame[];
}

export interface LetterPickerDto {
  id:         number;
  letterName: string;
  arabicChar: string;
  audioUrl:   string;
}

export interface SaveVisemesRequest {
  letterId:  number;
  mouthCues: VisemeFrame[];
}

export interface SaveVisemesResponse {
  success: boolean;
  message: string;
}

@Injectable({ providedIn: 'root' })
export class LipSyncService {
  private readonly http = inject(HttpClient);
  private readonly base = '/api/v1/lip-sync';

  getLetters(): Observable<LetterPickerDto[]> {
    return this.http.get<LetterPickerDto[]>(`${this.base}/letters`);
  }

  analyze(file: File): Observable<AnalyzeResponse> {
    const form = new FormData();
    form.append('audio', file);
    return this.http.post<AnalyzeResponse>(`${this.base}/analyze`, form);
  }

  save(req: SaveVisemesRequest): Observable<SaveVisemesResponse> {
    return this.http.post<SaveVisemesResponse>(`${this.base}/save`, req);
  }
}
