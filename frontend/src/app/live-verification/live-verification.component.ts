import { Component, ElementRef, OnDestroy, ViewChild, computed, signal } from '@angular/core';

type State = 'idle' | 'connecting' | 'recording' | 'processing' | 'done' | 'error';
type LineState = 'idle' | 'correct' | 'wrong';

interface WordResult {
  index: number;
  expected: string;
  spoken: string;
  isCorrect: boolean;
}

interface VerificationResult {
  transcription: string;
  results: WordResult[];
  allCorrect: boolean;
}

interface VerseLine {
  arabic: string;
  roman: string;
}

const FATIHA: VerseLine[] = [
  { arabic: 'بِسْمِ اللَّهِ الرَّحْمَٰنِ الرَّحِيمِ',
    roman:  'বিসমিল্লাহির রাহমানির রাহিম' },
  { arabic: 'الْحَمْدُ لِلَّهِ رَبِّ الْعَالَمِينَ',
    roman:  'আলহামদুলিল্লাহি রাব্বিল আলামিন' },
  { arabic: 'الرَّحْمَٰنِ الرَّحِيمِ',
    roman:  'আর-রাহমানির রাহিম' },
  { arabic: 'مَالِكِ يَوْمِ الدِّينِ',
    roman:  'মালিকি ইয়াওমিদ্দীন' },
  { arabic: 'إِيَّاكَ نَعْبُدُ وَإِيَّاكَ نَسْتَعِينُ',
    roman:  'ইয়্যাকা না\'বুদু ওয়া ইয়্যাকা নাস্তাইন' },
  { arabic: 'اهْدِنَا الصِّرَاطَ الْمُسْتَقِيمَ',
    roman:  'ইহদিনাস সিরাতাল মুস্তাকিম' },
  { arabic: 'صِرَاطَ الَّذِينَ أَنْعَمْتَ عَلَيْهِمْ غَيْرِ الْمَغْضُوبِ عَلَيْهِمْ وَلَا الضَّالِّينَ',
    roman:  'সিরাতাল্লাজিনা আন\'আমতা আলাইহিম, গাইরিল মাগদুবি আলাইহিম ওয়ালাদ দ্বাল্লিন' },
];

const CHUNK = 4096;

@Component({
  selector: 'app-live-verification',
  standalone: true,
  imports: [],
  templateUrl: './live-verification.component.html',
  styleUrl: './live-verification.component.scss'
})
export class LiveVerificationComponent implements OnDestroy {

  @ViewChild('fileInput') fileInputRef?: ElementRef<HTMLInputElement>;

  readonly lines           = FATIHA;
  readonly activeLineIndex = signal(0);
  readonly lineStates      = signal<LineState[]>(FATIHA.map(() => 'idle'));

  readonly state        = signal<State>('idle');
  readonly errorMsg     = signal('');
  readonly result       = signal<VerificationResult | null>(null);
  readonly selectedFile = signal<string | null>(null);
  readonly partialText  = signal<string>('');
  readonly playingWord  = signal<string>('');

  readonly waveformBars = Array.from({ length: 30 }, (_, i) => i);

  private ws: WebSocket | null = null;
  private recorder: MediaRecorder | null = null;
  private stream: MediaStream | null = null;

  readonly isBusy = computed(() =>
    this.state() === 'connecting' || this.state() === 'processing'
  );

  readonly correctCount = computed(() =>
    this.result()?.results.filter(w => w.isCorrect).length ?? 0
  );

  readonly scoreLabel = computed(() => {
    const r = this.result();
    if (!r) return '';
    const pct = Math.round((this.correctCount() / r.results.length) * 100);
    if (pct === 100) return 'নিখুঁত! 🌟';
    if (pct >= 75)   return 'চমৎকার! 👍';
    if (pct >= 50)   return 'অনুশীলন চালিয়ে যান';
    return 'আবার চেষ্টা করুন';
  });

  // Words of the currently active line
  readonly targetWords = computed(() =>
    this.lines[this.activeLineIndex()].arabic.split(/\s+/).filter(Boolean)
  );

  // Real-time per-word colour state — driven by partialText during recording,
  // then locked to the server result once done
  readonly liveWordStates = computed((): LineState[] => {
    const result = this.result();
    if (result) {
      return result.results.map(w => w.isCorrect ? 'correct' : 'wrong');
    }

    const partial = this.partialText();
    const words   = this.targetWords();
    if (!partial) return words.map(() => 'idle');

    const spoken = partial.trim().split(/\s+/).filter(Boolean);
    return words.map((target, i) => {
      if (i >= spoken.length) return 'idle';
      return this.normalizeArabic(target) === this.normalizeArabic(spoken[i])
        ? 'correct' : 'wrong';
    });
  });

  // ── TTS ─────────────────────────────────────────────────────────────────

  speakWord(word: string): void {
    if (this.playingWord() === word) return;
    this.playingWord.set(word);
    const audio = new Audio(`/api/pronunciation/speak?text=${encodeURIComponent(word)}`);
    audio.onended = () => this.playingWord.set('');
    audio.onerror = () => this.playingWord.set('');
    audio.play().catch(() => this.playingWord.set(''));
  }

  // ── Line selection ───────────────────────────────────────────────────────

  selectLine(index: number): void {
    const s = this.state();
    if (s === 'connecting' || s === 'recording' || s === 'processing') return;
    this.cleanup();
    this.activeLineIndex.set(index);
    this.result.set(null);
    this.partialText.set('');
    this.errorMsg.set('');
    this.state.set('idle');
  }

  nextLine(): void {
    const next = this.activeLineIndex() + 1;
    if (next < this.lines.length) this.selectLine(next);
  }

  // ── Mic recording ────────────────────────────────────────────────────────

  toggleRecording(): void {
    if (this.state() === 'recording') {
      this.stopRecording();
    } else {
      this.selectedFile.set(null);
      this.result.set(null);
      this.partialText.set('');
      this.beginWsSession(() => this.startMediaRecorder());
    }
  }

  // ── WAV file upload ─────────────────────────────────────────────────────

  triggerFilePicker(): void {
    this.fileInputRef?.nativeElement.click();
  }

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file  = input.files?.[0];
    input.value = '';
    if (!file) return;
    this.selectedFile.set(file.name);
    this.result.set(null);
    this.errorMsg.set('');
    this.partialText.set('');
    this.beginWsSession(() => this.streamFile(file));
  }

  // ── Shared WebSocket session ────────────────────────────────────────────

  private beginWsSession(onReady: () => void): void {
    this.cleanup();
    this.state.set('connecting');

    const proto  = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const target = encodeURIComponent(this.lines[this.activeLineIndex()].arabic);
    this.ws = new WebSocket(`${proto}//${location.host}/ws/pronunciation?target=${target}`);
    this.ws.binaryType = 'arraybuffer';

    this.ws.onopen    = () => onReady();
    this.ws.onmessage = (e) => this.handleMessage(e);
    this.ws.onerror   = () => this.showError('WebSocket connection failed. Is the API running?');
    this.ws.onclose   = () => {
      if (this.state() === 'processing') {
        this.showError('Connection closed before a response was received.');
      }
    };
  }

  // ── Mic path ────────────────────────────────────────────────────────────

  private startMediaRecorder(): void {
    navigator.mediaDevices.getUserMedia({ audio: true })
      .then(stream => {
        this.stream = stream;

        const mime = ['audio/webm;codecs=opus', 'audio/webm', 'audio/ogg', '']
          .find(t => !t || MediaRecorder.isTypeSupported(t)) ?? '';

        this.recorder = new MediaRecorder(stream, mime ? { mimeType: mime } : {});

        this.recorder.ondataavailable = async (e) => {
          if (e.data.size > 0 && this.ws?.readyState === WebSocket.OPEN) {
            this.ws.send(await e.data.arrayBuffer());
          }
        };

        this.recorder.onstop = () => {
          setTimeout(() => {
            if (this.ws?.readyState === WebSocket.OPEN) this.ws.send('DONE');
          }, 150);
        };

        this.recorder.start(200);
        this.state.set('recording');
      })
      .catch(() => this.showError('মাইক্রোফোনের অ্যাক্সেস অস্বীকার করা হয়েছে। অনুমতি দিন এবং আবার চেষ্টা করুন।'));
  }

  private stopRecording(): void {
    this.state.set('processing');
    this.recorder?.stop();
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
  }

  // ── File upload path ────────────────────────────────────────────────────

  private async streamFile(file: File): Promise<void> {
    this.state.set('processing');
    try {
      const buffer = await file.arrayBuffer();
      for (let offset = 0; offset < buffer.byteLength; offset += CHUNK) {
        if (this.ws?.readyState !== WebSocket.OPEN) return;
        this.ws.send(buffer.slice(offset, offset + CHUNK));
      }
      if (this.ws?.readyState === WebSocket.OPEN) this.ws.send('DONE');
    } catch {
      this.showError('অডিও ফাইল পড়তে ব্যর্থ হয়েছে।');
    }
  }

  // ── Message handling ────────────────────────────────────────────────────

  private handleMessage(e: MessageEvent): void {
    try {
      const data = JSON.parse(e.data as string) as Record<string, unknown>;

      if ('partial' in data) {
        this.partialText.set(data['partial'] as string);
        return;
      }

      if ('error' in data) {
        this.showError(data['error'] as string);
        return;
      }

      // Final VerificationResult — lock line colour
      const verification = data as unknown as VerificationResult;
      this.partialText.set('');
      this.result.set(verification);
      this.state.set('done');

      const states = [...this.lineStates()];
      states[this.activeLineIndex()] = verification.allCorrect ? 'correct' : 'wrong';
      this.lineStates.set(states);
    } catch {
      this.showError('সার্ভার থেকে অপঠনযোগ্য প্রতিক্রিয়া পাওয়া গেছে।');
    }
  }

  reset(): void {
    this.cleanup();
    this.state.set('idle');
    this.result.set(null);
    this.errorMsg.set('');
    this.selectedFile.set(null);
    this.partialText.set('');
    this.playingWord.set('');
  }

  private showError(msg: string): void {
    this.errorMsg.set(msg);
    this.state.set('error');
    this.cleanup();
  }

  private cleanup(): void {
    this.recorder?.stop();
    this.recorder = null;
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
    if (this.ws && this.ws.readyState < WebSocket.CLOSING) this.ws.close();
    this.ws = null;
  }

  // Mirrors WordMatchingService.NormalizeArabic for client-side live preview
  private normalizeArabic(text: string): string {
    return text
      .replace(/[ً-ٰٟۖ-ۜـ]/g, '')
      .replace(/[آأإٱ]/g, 'ا')
      .replace(/ى/g, 'ي')
      .replace(/ة/g, 'ه')
      .trim();
  }

  ngOnDestroy(): void {
    this.cleanup();
  }
}
