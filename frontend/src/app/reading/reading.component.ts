import { Component, computed, effect, inject, signal, untracked, OnDestroy } from '@angular/core';
import { DomSanitizer, SafeHtml } from '@angular/platform-browser';
import { RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import { QuranService } from '../services/quran.service';
import { LanguageService } from '../services/language.service';

export interface Ayah {
  number: number;
  arabicHtml: SafeHtml;
  arabicText: string;
  translation: string;
}

export interface TajweedRule {
  label: string;
  colorVar: string;
}

export interface SurahMeta {
  id: number;
  name: string;
  arabicName: string;
  totalAyahs: number;
  revelationType: string;
  juzNumber: number;
}

// ── Practice mode types ───────────────────────────────────────────────────────
type PracticeState = 'idle' | 'connecting' | 'ayah' | 'recording' | 'processing' | 'result' | 'complete';

interface PracticeAyah {
  number: number;
  text: string;
  translation: string;
  words: string[];
}

interface PracticeWordResult {
  word: string;
  matched: boolean;
  score: number;
}

interface SessionComplete {
  totalAyahs: number;
  completedAyahs: number;
  skippedAyahs: number;
  averageScore: number;
}

@Component({
  selector: 'app-reading',
  imports: [RouterLink, DecimalPipe],
  templateUrl: './reading.component.html',
  styleUrl: './reading.component.scss'
})
export class ReadingComponent implements OnDestroy {
  private readonly sanitizer     = inject(DomSanitizer);
  private readonly quranService  = inject(QuranService);
  private readonly languageService = inject(LanguageService);

  // ── Browse mode signals ─────────────────────────────────────────────────
  readonly isLoading      = signal(true);
  readonly showTranslation = signal(true);
  readonly activeAyah     = signal(1);
  readonly isPlaying      = signal(false);
  readonly fontSize       = signal(28);

  readonly surahMeta = signal<SurahMeta>({
    id: 2,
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

  // ── Practice mode signals ───────────────────────────────────────────────
  readonly practiceMode    = signal(false);
  readonly practiceState   = signal<PracticeState>('idle');
  readonly totalAyahs      = signal(0);
  readonly practiceAyah    = signal<PracticeAyah | null>(null);
  readonly partialText     = signal('');
  readonly wordResults     = signal<PracticeWordResult[]>([]);
  readonly practiceScore   = signal(0);
  readonly sessionComplete = signal<SessionComplete | null>(null);
  readonly isRecording     = signal(false);
  readonly practiceError   = signal('');
  readonly ayahsCompleted  = signal(0);
  readonly liveMatchedCount = signal(0);

  readonly ayahWordList = computed(() => {
    const ayah = this.practiceAyah();
    if (!ayah) return [];
    if (ayah.words?.length > 0) return ayah.words;
    return ayah.text.split(/\s+/).filter(w => w.length > 0);
  });

  private ws: WebSocket | null = null;
  private mediaRecorder: MediaRecorder | null = null;

  constructor() {
    effect(() => {
      this.languageService.currentLang();
      untracked(() => this.loadSurah());
    });
  }

  ngOnDestroy(): void {
    this.closeWs();
    this.stopMediaRecorder();
  }

  // ── Browse mode methods ─────────────────────────────────────────────────
  private loadSurah(): void {
    this.isLoading.set(true);
    this.quranService.getSurahAyahs(2).subscribe({
      next: detail => {
        this.surahMeta.set({
          id: 2,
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
            arabicText: a.arabicText ?? '',
            translation: a.translation
          }))
        );
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false)
    });
  }

  toggleTranslation(): void { this.showTranslation.update(v => !v); }
  selectAyah(num: number): void { this.activeAyah.set(num); this.isPlaying.set(true); }
  togglePlay(): void { this.isPlaying.update(v => !v); }
  prevAyah(): void { if (this.activeAyah() > 1) this.activeAyah.update(v => v - 1); }
  nextAyah(): void { if (this.activeAyah() < this.ayahs().length) this.activeAyah.update(v => v + 1); }
  increaseFontSize(): void { if (this.fontSize() < 40) this.fontSize.update(v => v + 2); }
  decreaseFontSize(): void { if (this.fontSize() > 20) this.fontSize.update(v => v - 2); }

  private trust(html: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(html);
  }

  // ── Practice mode methods ───────────────────────────────────────────────
  startPractice(): void {
    this.practiceMode.set(true);
    this.practiceState.set('connecting');
    this.practiceAyah.set(null);
    this.wordResults.set([]);
    this.sessionComplete.set(null);
    this.practiceError.set('');
    this.ayahsCompleted.set(0);

    const proto    = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const surahId  = this.surahMeta().id;
    const startAyah = this.activeAyah();
    this.ws = new WebSocket(`${proto}//${location.host}/ws/surah-reading?surahId=${surahId}&startAyah=${startAyah}`);

    this.ws.onmessage = (event) => this.handleMessage(JSON.parse(event.data as string));
    this.ws.onerror   = () => {
      this.practiceError.set('WebSocket connection failed. Is the backend running?');
      this.practiceState.set('idle');
    };
    this.ws.onclose   = () => {
      if (this.practiceState() !== 'complete') this.practiceMode.set(false);
    };
  }

  private handleMessage(msg: Record<string, unknown>): void {
    switch (msg['type']) {
      case 'session':
        this.totalAyahs.set(msg['totalAyahs'] as number);
        this.practiceState.set('ayah');
        break;

      case 'ayah':
        this.practiceAyah.set(msg as unknown as PracticeAyah);
        this.partialText.set('');
        this.wordResults.set([]);
        this.practiceScore.set(0);
        this.liveMatchedCount.set(0);
        this.practiceState.set('recording');
        void this.startRecording();
        break;

      case 'partial':
        this.partialText.set(msg['text'] as string);
        this.updateLiveMatch(msg['text'] as string);
        break;

      case 'result':
        this.wordResults.set((msg['words'] as PracticeWordResult[]) ?? []);
        this.practiceScore.set(msg['overallScore'] as number);
        this.isRecording.set(false);
        this.stopMediaRecorder();
        this.ayahsCompleted.update(n => n + 1);
        this.liveMatchedCount.set(0);
        this.practiceState.set('result');
        break;

      case 'complete':
        this.sessionComplete.set(msg as unknown as SessionComplete);
        this.practiceState.set('complete');
        this.isRecording.set(false);
        this.stopMediaRecorder();
        break;

      case 'error':
        this.practiceError.set(msg['message'] as string);
        break;
    }
  }

  async startRecording(): Promise<void> {
    this.practiceError.set('');
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      this.isRecording.set(true);

      const mimeType = MediaRecorder.isTypeSupported('audio/webm;codecs=opus')
        ? 'audio/webm;codecs=opus'
        : 'audio/webm';

      this.mediaRecorder = new MediaRecorder(stream, { mimeType });
      this.mediaRecorder.ondataavailable = (e) => {
        if (e.data.size > 0 && this.ws?.readyState === WebSocket.OPEN) {
          e.data.arrayBuffer().then(buf => this.ws?.send(buf));
        }
      };
      this.mediaRecorder.start(200);
    } catch {
      this.practiceError.set('Microphone access denied.');
    }
  }

  stopRecording(): void {
    this.stopMediaRecorder();
    this.ws?.send('DONE');
    this.practiceState.set('processing');
  }

  skipAyah(): void {
    this.stopMediaRecorder();
    this.liveMatchedCount.set(0);
    this.ws?.send('SKIP');
    this.practiceState.set('ayah');
  }

  nextPracticeAyah(): void {
    this.ws?.send('NEXT');
    this.practiceState.set('ayah');
  }

  stopSession(): void {
    this.stopMediaRecorder();
    this.ws?.send('STOP');
  }

  closePractice(): void {
    this.stopMediaRecorder();
    this.closeWs();
    this.practiceMode.set(false);
    this.practiceState.set('idle');
    this.sessionComplete.set(null);
  }

  private updateLiveMatch(partial: string): void {
    const words = this.ayahWordList();
    if (words.length === 0) return;
    const count = partial.trim().split(/\s+/).filter(Boolean).length;
    this.liveMatchedCount.set(Math.min(count, words.length));
  }

  private stopMediaRecorder(): void {
    if (this.mediaRecorder) {
      try { this.mediaRecorder.stop(); } catch { /* ignore */ }
      try { this.mediaRecorder.stream.getTracks().forEach(t => t.stop()); } catch { /* ignore */ }
      this.mediaRecorder = null;
    }
    this.isRecording.set(false);
  }

  private closeWs(): void {
    if (this.ws && this.ws.readyState < WebSocket.CLOSING) {
      this.ws.close();
    }
    this.ws = null;
  }

  // ── Helpers ─────────────────────────────────────────────────────────────
  scoreClass(score: number): string {
    if (score >= 80) return 'score--high';
    if (score >= 50) return 'score--mid';
    return 'score--low';
  }
}
