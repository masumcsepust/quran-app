import {
  Component, ElementRef, Input, OnChanges,
  OnDestroy, ViewChild, inject, signal
} from '@angular/core';
import {
  PronunciationService,
  LetterSummaryDto,
  VisemeDto
} from '../services/pronunciation.service';

type VisemeKey = 'idle' | 'open' | 'wide_aa' | 'round' | 'bite';

@Component({
  selector: 'app-phonics-player',
  standalone: true,
  imports: [],
  templateUrl: './phonics-player.component.html',
  styleUrl: './phonics-player.component.scss'
})
export class PhonicsPlayerComponent implements OnChanges, OnDestroy {
  @Input() arabicChar  = 'ا';
  @Input() letterName  = 'Alif';
  @Input() phoneticSound = 'Aa';

  @ViewChild('audioEl') audioRef!: ElementRef<HTMLAudioElement>;

  private readonly svc = inject(PronunciationService);

  readonly currentViseme  = signal<VisemeKey>('idle');
  readonly isPlaying      = signal(false);
  readonly hasPlayed      = signal(false);
  readonly isLoading      = signal(false);
  readonly audioSrc       = signal('');
  readonly noAudio        = signal(false);

  private timeline: VisemeDto[] = [];
  private allLetters: LetterSummaryDto[] = [];

  ngOnChanges(): void {
    this.resetState();
    this.loadForLetter();
  }

  private loadForLetter(): void {
    if (this.allLetters.length === 0) {
      // First time: fetch the summary list, then match
      this.isLoading.set(true);
      this.svc.getAllLetters().subscribe({
        next: list => {
          this.allLetters = list;
          this.fetchByChar();
        },
        error: () => { this.isLoading.set(false); this.noAudio.set(true); }
      });
    } else {
      this.fetchByChar();
    }
  }

  private fetchByChar(): void {
    // letterName input is "Ba — ب" style; extract just the English name before " —"
    const baseName = this.letterName.split(/\s*[—\-]\s*/)[0].trim();
    const match = this.allLetters.find(
      l => l.letterName.toLowerCase() === baseName.toLowerCase()
    );
    if (!match) {
      this.isLoading.set(false);
      this.noAudio.set(true);
      return;
    }
    this.isLoading.set(true);
    this.svc.getLetter(match.id).subscribe({
      next: data => {
        this.timeline = data.visemeTimeline;
        this.audioSrc.set(data.audioUrl);
        this.noAudio.set(false);
        this.isLoading.set(false);
        // Reload the audio element with the new src
        setTimeout(() => this.audioRef?.nativeElement?.load(), 0);
      },
      error: () => { this.isLoading.set(false); this.noAudio.set(true); }
    });
  }

  play(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio || this.isPlaying()) return;
    audio.currentTime = 0;
    audio.play();
  }

  onTimeUpdate(): void {
    const audio = this.audioRef?.nativeElement;
    if (!audio) return;
    const t     = audio.currentTime;
    const frame = this.timeline.find(f => t >= f.start && t <= f.end);
    this.currentViseme.set((frame?.mouth as VisemeKey) ?? 'idle');
    this.isPlaying.set(true);
    this.hasPlayed.set(true);
  }

  onAudioEnded(): void {
    this.currentViseme.set('idle');
    this.isPlaying.set(false);
  }

  private resetState(): void {
    this.audioRef?.nativeElement?.pause();
    this.currentViseme.set('idle');
    this.isPlaying.set(false);
    this.hasPlayed.set(false);
    this.noAudio.set(false);
    this.timeline = [];
    this.audioSrc.set('');
  }

  ngOnDestroy(): void {
    this.audioRef?.nativeElement?.pause();
  }
}
