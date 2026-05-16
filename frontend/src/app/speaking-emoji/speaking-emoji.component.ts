import {
  Component, ElementRef, OnDestroy, OnInit,
  ViewChild, computed, inject, signal
} from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  PronunciationService,
  LetterPronunciationDto,
  LetterSummaryDto
} from '../services/pronunciation.service';

const MOUTH_EMOJI: Record<string, string> = {
  idle:    '😐',
  open:    '😮',
  wide_aa: '😲',
  round:   '😗',
  bite:    '😬',
};

const VISEME_LABELS: Record<string, string> = {
  idle:    'Rest',
  open:    'Open',
  wide_aa: 'Wide Aa',
  round:   'Round',
  bite:    'Bite',
};

@Component({
  selector: 'app-speaking-emoji',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './speaking-emoji.component.html',
  styleUrl: './speaking-emoji.component.scss'
})
export class SpeakingEmojiComponent implements OnInit, OnDestroy {
  private readonly svc    = inject(PronunciationService);
  private readonly route  = inject(ActivatedRoute);
  private readonly router = inject(Router);

  @ViewChild('audioEl') audioRef?: ElementRef<HTMLAudioElement>;

  // ── Data signals ────────────────────────────────────────────────────────
  readonly isLoading = signal(true);
  readonly error     = signal('');
  readonly letters   = signal<LetterSummaryDto[]>([]);
  readonly letter    = signal<LetterPronunciationDto | null>(null);

  // ── Viseme signals ───────────────────────────────────────────────────────
  readonly currentMouth    = signal('/assets/visemes/idle.svg');
  readonly currentEmoji    = signal(MOUTH_EMOJI['idle']);
  readonly currentVisemeKey = signal('idle');

  // ── Custom player signals ────────────────────────────────────────────────
  readonly isPlaying    = signal(false);
  readonly audioProgress = signal(0);       // 0–100
  readonly audioDuration = signal(0);       // seconds
  readonly currentTime   = signal(0);       // seconds

  readonly currentTimeStr = computed(() => this.formatTime(this.currentTime()));
  readonly durationStr    = computed(() => this.formatTime(this.audioDuration()));
  readonly visemeLabel    = computed(() => VISEME_LABELS[this.currentVisemeKey()] ?? 'Rest');

  // ── Navigation computed ──────────────────────────────────────────────────
  readonly prevId = computed(() => {
    const id  = this.letter()?.id ?? 1;
    const ids = this.letters().map(l => l.id);
    const idx = ids.indexOf(id);
    return idx > 0 ? ids[idx - 1] : null;
  });

  readonly nextId = computed(() => {
    const id  = this.letter()?.id ?? 1;
    const ids = this.letters().map(l => l.id);
    const idx = ids.indexOf(id);
    return idx >= 0 && idx < ids.length - 1 ? ids[idx + 1] : null;
  });

  readonly currentLetterIndex = computed(() => {
    const id = this.letter()?.id;
    if (!id) return 0;
    return this.letters().findIndex(l => l.id === id) + 1;
  });

  // ── Waveform bars (decorative, 20 bars) ─────────────────────────────────
  readonly waveformBars = Array.from({ length: 20 }, (_, i) => i);

  ngOnInit(): void {
    this.svc.getAllLetters().subscribe({ next: data => this.letters.set(data) });
    this.route.paramMap.subscribe(params => {
      const id = parseInt(params.get('id') ?? '1', 10);
      this.loadLetter(id);
    });
  }

  private loadLetter(id: number): void {
    this.isLoading.set(true);
    this.error.set('');
    this.resetPlayer();

    this.svc.getLetter(id).subscribe({
      next: data => {
        this.letter.set(data);
        this.isLoading.set(false);
      },
      error: () => {
        this.error.set('Could not load pronunciation data. Is the API running?');
        this.isLoading.set(false);
      }
    });
  }

  // ── Custom player controls ───────────────────────────────────────────────
  togglePlay(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio) return;
    if (this.isPlaying()) {
      audio.pause();
    } else {
      audio.play();
    }
  }

  onPlay(): void  { this.isPlaying.set(true); }
  onPause(): void { this.isPlaying.set(false); }

  onLoadedMetadata(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio) return;
    this.audioDuration.set(audio.duration || 0);
  }

  onTimeUpdate(): void {
    const audio    = this.audioRef?.nativeElement;
    const timeline = this.letter()?.visemeTimeline;
    if (!audio) return;

    const t = audio.currentTime;
    this.currentTime.set(t);
    const dur = audio.duration || 1;
    this.audioProgress.set((t / dur) * 100);

    if (timeline?.length) {
      const frame = timeline.find(f => t >= f.start && t <= f.end);
      const key   = frame?.mouth ?? 'idle';
      this.currentVisemeKey.set(key);
      this.currentMouth.set(`/assets/visemes/${key}.svg`);
      this.currentEmoji.set(MOUTH_EMOJI[key] ?? MOUTH_EMOJI['idle']);
    }
  }

  onAudioEnded(): void {
    this.isPlaying.set(false);
    this.resetMouth();
    this.audioProgress.set(0);
    this.currentTime.set(0);
  }

  seek(event: MouseEvent): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio || !audio.duration) return;
    const bar  = event.currentTarget as HTMLElement;
    const rect = bar.getBoundingClientRect();
    const pct  = Math.max(0, Math.min(1, (event.clientX - rect.left) / rect.width));
    audio.currentTime = pct * audio.duration;
  }

  // ── Helpers ──────────────────────────────────────────────────────────────
  private formatTime(sec: number): string {
    if (!isFinite(sec) || sec < 0) return '0:00';
    const m = Math.floor(sec / 60);
    const s = Math.floor(sec % 60);
    return `${m}:${s.toString().padStart(2, '0')}`;
  }

  private resetMouth(): void {
    this.currentMouth.set('/assets/visemes/idle.svg');
    this.currentEmoji.set(MOUTH_EMOJI['idle']);
    this.currentVisemeKey.set('idle');
  }

  private resetPlayer(): void {
    this.audioRef?.nativeElement?.pause();
    this.isPlaying.set(false);
    this.audioProgress.set(0);
    this.currentTime.set(0);
    this.audioDuration.set(0);
    this.resetMouth();
  }

  navigate(id: number | null): void {
    if (id == null) return;
    this.router.navigate(['/pronunciation', id]);
  }

  ngOnDestroy(): void {
    this.audioRef?.nativeElement?.pause();
  }
}
