import {
  Component, ElementRef, OnDestroy, OnInit,
  ViewChild, computed, inject, signal
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import {
  LipSyncService, AnalyzeResponse, LetterPickerDto, VisemeFrame
} from '../services/lip-sync.service';

const MOUTH_EMOJI: Record<string, string> = {
  idle:    '😐', open: '😮', wide_aa: '😲', round: '😗', bite: '😬',
};

const VISEME_COLOR: Record<string, string> = {
  idle:    '#94a3b8',
  open:    '#3b82f6',
  wide_aa: '#06b6d4',
  round:   '#a855f7',
  bite:    '#f59e0b',
};

@Component({
  selector: 'app-lip-sync-studio',
  standalone: true,
  imports: [RouterLink, FormsModule],
  templateUrl: './lip-sync-studio.component.html',
  styleUrl:    './lip-sync-studio.component.scss',
})
export class LipSyncStudioComponent implements OnInit, OnDestroy {
  private readonly svc = inject(LipSyncService);

  @ViewChild('audioEl') audioRef?: ElementRef<HTMLAudioElement>;
  @ViewChild('fileInput') fileInputRef?: ElementRef<HTMLInputElement>;

  // ── Data ─────────────────────────────────────────────────────────────────
  readonly letters      = signal<LetterPickerDto[]>([]);
  readonly selectedId   = signal<number | null>(null);
  readonly result       = signal<AnalyzeResponse | null>(null);
  readonly audioSrc     = signal('');
  readonly audioFile    = signal<File | null>(null);
  readonly dragOver     = signal(false);

  // ── Status ────────────────────────────────────────────────────────────────
  readonly isAnalyzing  = signal(false);
  readonly isSaving     = signal(false);
  readonly analyzeError = signal('');
  readonly saveMsg      = signal('');
  readonly saveMsgType  = signal<'ok' | 'err'>('ok');

  // ── Playback ─────────────────────────────────────────────────────────────
  readonly isPlaying    = signal(false);
  readonly progress     = signal(0);
  readonly currentTime  = signal(0);
  readonly duration     = signal(0);
  readonly currentViseme = signal('idle');
  readonly currentEmoji  = computed(() => MOUTH_EMOJI[this.currentViseme()] ?? '😐');

  // ── Computed helpers ──────────────────────────────────────────────────────
  readonly selectedLetter = computed(() =>
    this.letters().find(l => l.id === this.selectedId()) ?? null
  );

  readonly canAnalyze = computed(() =>
    this.audioFile() !== null && !this.isAnalyzing()
  );

  readonly canSave = computed(() =>
    this.result() !== null && this.selectedId() !== null && !this.isSaving()
  );

  readonly timeStr = computed(() => this.fmt(this.currentTime()));
  readonly durStr  = computed(() => this.fmt(this.duration()));

  readonly visemeColor = computed(() => VISEME_COLOR[this.currentViseme()] ?? '#94a3b8');

  // Expose keys for legend
  readonly visemeKeys = Object.keys(VISEME_COLOR);

  ngOnInit(): void {
    this.svc.getLetters().subscribe({ next: d => this.letters.set(d) });
  }

  // ── File handling ─────────────────────────────────────────────────────────
  onFilePick(event: Event): void {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) this.setAudioFile(file);
  }

  onDrop(event: DragEvent): void {
    event.preventDefault();
    this.dragOver.set(false);
    const file = event.dataTransfer?.files[0];
    if (file) this.setAudioFile(file);
  }

  onDragOver(event: DragEvent): void { event.preventDefault(); this.dragOver.set(true); }
  onDragLeave(): void { this.dragOver.set(false); }

  private setAudioFile(file: File): void {
    this.audioFile.set(file);
    this.audioSrc.set(URL.createObjectURL(file));
    this.result.set(null);
    this.saveMsg.set('');
    this.analyzeError.set('');
    this.resetPlayback();
    setTimeout(() => this.audioRef?.nativeElement?.load(), 50);
  }

  // ── Analyze ───────────────────────────────────────────────────────────────
  analyze(): void {
    const file = this.audioFile();
    if (!file) return;
    this.isAnalyzing.set(true);
    this.analyzeError.set('');
    this.result.set(null);
    this.saveMsg.set('');

    this.svc.analyze(file).subscribe({
      next: r  => { this.result.set(r); this.isAnalyzing.set(false); },
      error: e => {
        this.analyzeError.set(e?.error?.error ?? 'Analysis failed. Is the API running?');
        this.isAnalyzing.set(false);
      }
    });
  }

  // ── Save ──────────────────────────────────────────────────────────────────
  save(): void {
    const id     = this.selectedId();
    const frames = this.result()?.mouthCues;
    if (!id || !frames) return;

    this.isSaving.set(true);
    this.saveMsg.set('');

    this.svc.save({ letterId: id, mouthCues: frames }).subscribe({
      next: r => {
        this.saveMsg.set(r.message);
        this.saveMsgType.set('ok');
        this.isSaving.set(false);
      },
      error: e => {
        this.saveMsg.set(e?.error?.error ?? 'Save failed.');
        this.saveMsgType.set('err');
        this.isSaving.set(false);
      }
    });
  }

  // ── Playback ──────────────────────────────────────────────────────────────
  togglePlay(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio) return;
    this.isPlaying() ? audio.pause() : audio.play();
  }

  onPlay():  void { this.isPlaying.set(true); }
  onPause(): void { this.isPlaying.set(false); }

  onLoadedMetadata(): void {
    const dur = this.audioRef?.nativeElement?.duration ?? 0;
    this.duration.set(dur);
  }

  onTimeUpdate(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio) return;
    const t   = audio.currentTime;
    const dur = audio.duration || 1;
    this.currentTime.set(t);
    this.progress.set((t / dur) * 100);

    const frames = this.result()?.mouthCues;
    if (frames?.length) {
      const f = frames.find(f => t >= f.start && t <= f.end);
      this.currentViseme.set(f?.mouth ?? 'idle');
    }
  }

  onEnded(): void {
    this.isPlaying.set(false);
    this.resetPlayback();
  }

  seek(event: MouseEvent): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio?.duration) return;
    const bar  = event.currentTarget as HTMLElement;
    const pct  = (event.clientX - bar.getBoundingClientRect().left) / bar.offsetWidth;
    audio.currentTime = Math.max(0, Math.min(1, pct)) * audio.duration;
  }

  private resetPlayback(): void {
    this.isPlaying.set(false);
    this.progress.set(0);
    this.currentTime.set(0);
    this.currentViseme.set('idle');
  }

  // ── Helpers ───────────────────────────────────────────────────────────────
  visemeFrameColor(mouth: string): string { return VISEME_COLOR[mouth] ?? '#94a3b8'; }
  visemeEmoji(key: string): string        { return MOUTH_EMOJI[key]    ?? '😐'; }
  private fmt(s: number): string {
    if (!isFinite(s) || s < 0) return '0:00';
    return `${Math.floor(s / 60)}:${String(Math.floor(s % 60)).padStart(2, '0')}`;
  }

  ngOnDestroy(): void { this.audioRef?.nativeElement?.pause(); }
}
