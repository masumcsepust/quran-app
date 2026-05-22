import {
  Component, ElementRef, OnDestroy, OnInit,
  ViewChild, computed, inject, signal
} from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { DecimalPipe } from '@angular/common';
import {
  PronunciationService,
  LetterPronunciationDto,
  LetterSummaryDto
} from '../services/pronunciation.service';

// Emoji fallback when SVG viseme files are unavailable
const MOUTH_EMOJI: Record<string, string> = {
  idle: '😐', open: '😮', wide_aa: '😲', round: '😗', bite: '😬',
};

// Phoneme mouth-shape sequence per Arabic letter character.
// Each shape maps to /assets/visemes/<shape>.svg
// Frames play at FRAME_MS intervals when TTS speaks the letter name.
const LETTER_PHONEMES: Record<string, string[]> = {
  'ا': ['wide_aa', 'open', 'idle'],                     // Alif  : aa-l
  'ب': ['bite', 'wide_aa', 'idle'],                     // Baa   : b-aa
  'ت': ['open', 'wide_aa', 'idle'],                     // Taa   : t-aa
  'ث': ['bite', 'wide_aa', 'idle'],                     // Thaa  : th-aa
  'ج': ['open', 'open', 'bite', 'idle'],                // Jiim  : j-ii-m
  'ح': ['open', 'wide_aa', 'idle'],                     // Haa   : h-aa
  'خ': ['open', 'wide_aa', 'idle'],                     // Khaa  : kh-aa
  'د': ['open', 'wide_aa', 'open', 'idle'],             // Daal  : d-aa-l
  'ذ': ['bite', 'wide_aa', 'open', 'idle'],             // Dhaal : dh-aa-l
  'ر': ['open', 'wide_aa', 'idle'],                     // Raa   : r-aa
  'ز': ['open', 'wide_aa', 'open', 'idle'],             // Zaay  : z-aa-y
  'س': ['open', 'open', 'bite', 'idle'],                // Siin  : s-ii-n
  'ش': ['open', 'open', 'bite', 'idle'],                // Shiin : sh-ii-n
  'ص': ['open', 'wide_aa', 'open', 'idle'],             // Saad  : s-aa-d
  'ض': ['open', 'wide_aa', 'open', 'idle'],             // Daad  : d-aa-d
  'ط': ['open', 'wide_aa', 'idle'],                     // Taa'  : t-aa
  'ظ': ['bite', 'wide_aa', 'idle'],                     // Zhaa  : zh-aa
  'ع': ['wide_aa', 'open', 'bite', 'idle'],             // Ayn   : a-y-n
  'غ': ['open', 'wide_aa', 'bite', 'idle'],             // Ghayn : gh-aa-n
  'ف': ['bite', 'wide_aa', 'idle'],                     // Faa   : f-aa
  'ق': ['open', 'wide_aa', 'bite', 'idle'],             // Qaaf  : q-aa-f
  'ك': ['open', 'wide_aa', 'bite', 'idle'],             // Kaaf  : k-aa-f
  'ل': ['open', 'wide_aa', 'bite', 'idle'],             // Laam  : l-aa-m
  'م': ['bite', 'open', 'bite', 'idle'],                // Miim  : m-ii-m
  'ن': ['open', 'round', 'bite', 'idle'],               // Nuun  : n-uu-n
  'ه': ['open', 'wide_aa', 'idle'],                     // Haa'  : h-aa
  'و': ['round', 'wide_aa', 'round', 'idle'],           // Waaw  : w-aa-w
  'ي': ['open', 'wide_aa', 'idle'],                     // Yaa   : y-aa
};

const FRAME_MS = 160; // ms per viseme frame

type RecordState = 'idle' | 'connecting' | 'recording' | 'processing' | 'done' | 'error';
type ActivePanel = 'pronounce' | 'trace' | 'camera';

interface PhonemeScore   { phoneme: string; accuracyScore: number; }
interface WordAssessment { word: string; accuracyScore: number; phonemes: PhonemeScore[]; }
interface AssessmentResult {
  recognizedText:     string;
  accuracyScore:      number;
  fluencyScore:       number;
  completenessScore:  number;
  pronunciationScore: number;
  isAccepted:         boolean;
  words:              WordAssessment[];
}

interface LetterMeta {
  arabicName:     string;
  nameBn:         string;
  nameRoman:      string;
  example:        string;
  exampleMeaning: string;
  emoji:          string;
}

const LETTER_META: Record<string, LetterMeta> = {
  'ا': { arabicName: 'أَلِف', nameBn: 'আলিফ',   nameRoman: 'Alif',   example: 'أَسَد',     exampleMeaning: 'সিংহ',        emoji: '🦁' },
  'ب': { arabicName: 'بَاء',  nameBn: 'বা',      nameRoman: 'Baa',    example: 'بَيت',     exampleMeaning: 'ঘর',          emoji: '🏠' },
  'ت': { arabicName: 'تَاء',  nameBn: 'তা',      nameRoman: 'Taa',    example: 'تُفَّاح',  exampleMeaning: 'আপেল',        emoji: '🍎' },
  'ث': { arabicName: 'ثَاء',  nameBn: 'ছা',      nameRoman: 'Thaa',   example: 'ثَعلَب',   exampleMeaning: 'শিয়াল',      emoji: '🦊' },
  'ج': { arabicName: 'جِيم',  nameBn: 'জিম',     nameRoman: 'Jiim',   example: 'جَبَل',    exampleMeaning: 'পর্বত',       emoji: '⛰️' },
  'ح': { arabicName: 'حَاء',  nameBn: 'হা',      nameRoman: 'Haa',    example: 'حَمَل',    exampleMeaning: 'ভেড়া',        emoji: '🐑' },
  'خ': { arabicName: 'خَاء',  nameBn: 'খা',      nameRoman: 'Khaa',   example: 'خُبز',     exampleMeaning: 'রুটি',        emoji: '🍞' },
  'د': { arabicName: 'دَال',  nameBn: 'দাল',     nameRoman: 'Daal',   example: 'دَجَاج',   exampleMeaning: 'মুরগি',       emoji: '🐔' },
  'ذ': { arabicName: 'ذَال',  nameBn: 'জাল',     nameRoman: 'Dhaal',  example: 'ذِئب',     exampleMeaning: 'নেকড়ে',      emoji: '🐺' },
  'ر': { arabicName: 'رَاء',  nameBn: 'রা',      nameRoman: 'Raa',    example: 'رَجُل',    exampleMeaning: 'পুরুষ',       emoji: '👨' },
  'ز': { arabicName: 'زَاي',  nameBn: 'জাই',     nameRoman: 'Zaay',   example: 'زَهرَة',   exampleMeaning: 'ফুল',         emoji: '🌸' },
  'س': { arabicName: 'سِين',  nameBn: 'সিন',     nameRoman: 'Siin',   example: 'سَمَكَة',  exampleMeaning: 'মাছ',         emoji: '🐟' },
  'ش': { arabicName: 'شِين',  nameBn: 'শিন',     nameRoman: 'Shiin',  example: 'شَمس',     exampleMeaning: 'সূর্য',       emoji: '☀️' },
  'ص': { arabicName: 'صَاد',  nameBn: 'সাদ',     nameRoman: 'Saad',   example: 'صَقر',     exampleMeaning: 'বাজপাখি',     emoji: '🦅' },
  'ض': { arabicName: 'ضَاد',  nameBn: 'দোয়াদ',  nameRoman: 'Daad',   example: 'ضَفدَع',   exampleMeaning: 'ব্যাঙ',        emoji: '🐸' },
  'ط': { arabicName: 'طَاء',  nameBn: 'তোয়া',   nameRoman: "Taa'",   example: 'طَاوُوس',  exampleMeaning: 'ময়ূর',        emoji: '🦚' },
  'ظ': { arabicName: 'ظَاء',  nameBn: 'জোয়া',   nameRoman: 'Zhaa',   example: 'ظَبي',     exampleMeaning: 'হরিণ',        emoji: '🦌' },
  'ع': { arabicName: 'عَين',  nameBn: 'আইন',     nameRoman: 'Ayn',    example: 'عَسَل',    exampleMeaning: 'মধু',         emoji: '🍯' },
  'غ': { arabicName: 'غَين',  nameBn: 'গাইন',    nameRoman: 'Ghayn',  example: 'غَزَال',   exampleMeaning: 'গজেল',        emoji: '🦌' },
  'ف': { arabicName: 'فَاء',  nameBn: 'ফা',      nameRoman: 'Faa',    example: 'فِيل',     exampleMeaning: 'হাতি',        emoji: '🐘' },
  'ق': { arabicName: 'قَاف',  nameBn: 'কাফ',     nameRoman: 'Qaaf',   example: 'قِطَّة',   exampleMeaning: 'বিড়াল',      emoji: '🐱' },
  'ك': { arabicName: 'كَاف',  nameBn: 'কাফ',     nameRoman: 'Kaaf',   example: 'كَلب',     exampleMeaning: 'কুকুর',       emoji: '🐶' },
  'ل': { arabicName: 'لَام',  nameBn: 'লাম',     nameRoman: 'Laam',   example: 'لَيمُون',  exampleMeaning: 'লেবু',        emoji: '🍋' },
  'م': { arabicName: 'مِيم',  nameBn: 'মিম',     nameRoman: 'Miim',   example: 'مَاء',     exampleMeaning: 'পানি',        emoji: '💧' },
  'ن': { arabicName: 'نُون',  nameBn: 'নুন',     nameRoman: 'Nuun',   example: 'نَمر',     exampleMeaning: 'বাঘ',         emoji: '🐯' },
  'ه': { arabicName: 'هَاء',  nameBn: 'হা',      nameRoman: "Haa'",   example: 'هِلَال',   exampleMeaning: 'অর্ধচন্দ্র',  emoji: '🌙' },
  'و': { arabicName: 'وَاو',  nameBn: 'ওয়াও',   nameRoman: 'Waaw',   example: 'وَردَة',   exampleMeaning: 'গোলাপ',       emoji: '🌹' },
  'ي': { arabicName: 'يَاء',  nameBn: 'ইয়া',    nameRoman: 'Yaa',    example: 'يَد',      exampleMeaning: 'হাত',         emoji: '✋' },
};

@Component({
  selector: 'app-speaking-emoji',
  standalone: true,
  imports: [RouterLink, DecimalPipe],
  templateUrl: './speaking-emoji.component.html',
  styleUrl: './speaking-emoji.component.scss'
})
export class SpeakingEmojiComponent implements OnInit, OnDestroy {
  private readonly svc    = inject(PronunciationService);
  private readonly route  = inject(ActivatedRoute);
  private readonly router = inject(Router);

  @ViewChild('traceCanvas') canvasRef?: ElementRef<HTMLCanvasElement>;

  // ── API data ──────────────────────────────────────────────────────────────
  readonly isLoading = signal(true);
  readonly letters   = signal<LetterSummaryDto[]>([]);
  readonly letter    = signal<LetterPronunciationDto | null>(null);

  // ── Session progress ──────────────────────────────────────────────────────
  readonly masteredIds = signal<Set<number>>(new Set());

  readonly progressPct = computed(() => {
    const total = this.letters().length;
    return total > 0 ? Math.round((this.masteredIds().size / total) * 100) : 0;
  });

  // ── Letter metadata ───────────────────────────────────────────────────────
  readonly currentMeta = computed(() => {
    const p = this.letter();
    return p ? (LETTER_META[p.arabicChar] ?? null) : null;
  });

  readonly referenceText = computed(() =>
    this.currentMeta()?.arabicName ?? this.letter()?.letterName ?? 'أَلِف'
  );

  // ── Navigation ────────────────────────────────────────────────────────────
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

  // ── Mouth viseme — SVG + emoji fallback, driven by letter phoneme data ────
  readonly currentMouth = signal('/assets/visemes/idle.svg');
  readonly currentEmoji = signal(MOUTH_EMOJI['idle']);
  readonly isSpeaking   = signal(false);

  // ── Panel ─────────────────────────────────────────────────────────────────
  readonly activePanel = signal<ActivePanel>('pronounce');

  // ── Assessment ────────────────────────────────────────────────────────────
  readonly recordState = signal<RecordState>('idle');
  readonly errorMsg    = signal('');
  readonly result      = signal<AssessmentResult | null>(null);
  readonly playingWord = signal('');

  readonly isBusy = computed(() =>
    this.recordState() === 'connecting' || this.recordState() === 'processing'
  );

  // ── Trace canvas ──────────────────────────────────────────────────────────
  private drawing = false;
  private lastX   = 0;
  private lastY   = 0;

  private ws:         WebSocket | null     = null;
  private recorder:   MediaRecorder | null = null;
  private stream:     MediaStream | null   = null;
  private emojiTimer: ReturnType<typeof setInterval> | null = null;

  // ── Lifecycle ─────────────────────────────────────────────────────────────

  ngOnInit(): void {
    this.svc.getAllLetters().subscribe({ next: data => this.letters.set(data) });
    this.route.paramMap.subscribe(params => {
      const id = parseInt(params.get('id') ?? '1', 10);
      this.loadLetter(id);
    });
  }

  private loadLetter(id: number): void {
    this.isLoading.set(true);
    this.resetAssessment();
    this.svc.getLetter(id).subscribe({
      next:  data => { this.letter.set(data); this.isLoading.set(false); this.initCanvas(); },
      error: ()   => { this.letter.set(null); this.isLoading.set(false); }
    });
  }

  // ── Panel ─────────────────────────────────────────────────────────────────

  switchPanel(panel: ActivePanel): void {
    this.activePanel.set(panel);
    if (panel === 'trace') setTimeout(() => this.initCanvas(), 50);
  }

  // ── Viseme helpers ────────────────────────────────────────────────────────

  private applyMouth(key: string): void {
    this.currentMouth.set(`/assets/visemes/${key}.svg`);
    this.currentEmoji.set(MOUTH_EMOJI[key] ?? MOUTH_EMOJI['idle']);
  }

  private resetMouth(): void { this.applyMouth('idle'); }

  // Play the phoneme sequence defined for an Arabic letter character.
  // Falls back to generic cycling if no sequence is mapped.
  private playLetterPhonemes(arabicChar: string): void {
    const shapes = LETTER_PHONEMES[arabicChar];
    if (!shapes?.length) { this.startGenericAnim(); return; }

    this.stopAnim();
    this.isSpeaking.set(true);
    let i = 0;
    this.emojiTimer = setInterval(() => {
      if (i >= shapes.length) { this.stopAnim(); return; }
      this.applyMouth(shapes[i]);
      i++;
    }, FRAME_MS);
  }

  // Generic cycling used for example words or when no mapping exists
  private startGenericAnim(): void {
    const cycle = ['open', 'wide_aa', 'round', 'bite', 'open', 'idle'];
    this.stopAnim();
    this.isSpeaking.set(true);
    let i = 0;
    this.emojiTimer = setInterval(() => {
      this.applyMouth(cycle[i % cycle.length]);
      i++;
    }, FRAME_MS);
  }

  private stopAnim(finalKey = 'idle'): void {
    if (this.emojiTimer) { clearInterval(this.emojiTimer); this.emojiTimer = null; }
    this.isSpeaking.set(false);
    this.applyMouth(finalKey);
  }

  // ── TTS ───────────────────────────────────────────────────────────────────

  speakText(text: string): void {
    if (this.playingWord() === text) return;
    this.playingWord.set(text);

    const letterChar = this.letter()?.arabicChar;
    if (letterChar && text === this.referenceText()) {
      // Letter name — play phoneme-matched viseme sequence
      this.playLetterPhonemes(letterChar);
    } else {
      // Example word — generic animation
      this.startGenericAnim();
    }

    const audio = new Audio(`/api/pronunciation/speak?text=${encodeURIComponent(text)}`);
    audio.onended = () => { this.playingWord.set(''); this.stopAnim(); };
    audio.onerror = () => { this.playingWord.set(''); this.stopAnim(); };
    audio.play().catch(() => { this.playingWord.set(''); this.stopAnim(); });
  }

  navigate(id: number | null): void {
    if (id != null) this.router.navigate(['/pronunciation', id]);
  }

  // ── Recording ─────────────────────────────────────────────────────────────

  toggleRecording(): void {
    if (this.recordState() === 'recording') {
      this.stopRecording();
    } else {
      this.result.set(null);
      this.errorMsg.set('');
      this.beginWsSession(() => this.startMediaRecorder());
    }
  }

  private beginWsSession(onReady: () => void): void {
    this.cleanup();
    this.recordState.set('connecting');
    this.resetMouth();

    const proto = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const ref   = encodeURIComponent(this.referenceText());
    this.ws = new WebSocket(`${proto}//${location.host}/ws/letter-pronunciation?ref=${ref}`);
    this.ws.binaryType = 'arraybuffer';

    this.ws.onopen    = () => onReady();
    this.ws.onmessage = (e) => this.handleMessage(e);
    this.ws.onerror   = () => this.showError('WebSocket সংযোগ ব্যর্থ হয়েছে।');
    this.ws.onclose   = () => {
      if (this.recordState() === 'processing')
        this.showError('সার্ভার সংযোগ বিচ্ছিন্ন হয়েছে।');
    };
  }

  private startMediaRecorder(): void {
    navigator.mediaDevices.getUserMedia({ audio: true })
      .then(stream => {
        this.stream = stream;
        const mime = ['audio/webm;codecs=opus', 'audio/webm', 'audio/ogg', '']
          .find(t => !t || MediaRecorder.isTypeSupported(t)) ?? '';
        this.recorder = new MediaRecorder(stream, mime ? { mimeType: mime } : {});

        this.recorder.ondataavailable = async (e) => {
          if (e.data.size > 0 && this.ws?.readyState === WebSocket.OPEN)
            this.ws.send(await e.data.arrayBuffer());
        };

        this.recorder.onstop = () => {
          setTimeout(() => {
            if (this.ws?.readyState === WebSocket.OPEN) this.ws.send('DONE');
          }, 150);
        };

        this.recorder.start(200);
        this.recordState.set('recording');
        // While user speaks, cycle the current letter's phonemes to visualise expected mouth shapes
        this.playLetterPhonemes(this.letter()?.arabicChar ?? '');
      })
      .catch(() => this.showError('মাইক্রোফোনের অ্যাক্সেস অস্বীকার করা হয়েছে।'));
  }

  private stopRecording(): void {
    this.recordState.set('processing');
    this.stopAnim('open'); // hold open while processing
    this.recorder?.stop();
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
  }

  private handleMessage(e: MessageEvent): void {
    try {
      const data = JSON.parse(e.data as string) as Record<string, unknown>;
      if ('error' in data) { this.showError(data['error'] as string); return; }
      const r = data as unknown as AssessmentResult;
      this.result.set(r);
      this.recordState.set('done');
      // Show result viseme: wide smile for pass, bite for retry
      this.applyMouth(r.isAccepted ? 'wide_aa' : 'bite');
      if (r.isAccepted) {
        const id = this.letter()?.id;
        if (id != null) {
          const next = new Set(this.masteredIds());
          next.add(id);
          this.masteredIds.set(next);
        }
      }
    } catch {
      this.showError('সার্ভার থেকে অপঠনযোগ্য প্রতিক্রিয়া।');
    }
  }

  resetAttempt(): void {
    this.cleanup();
    this.result.set(null);
    this.errorMsg.set('');
    this.recordState.set('idle');
    this.stopAnim();
  }

  // ── Canvas tracing ────────────────────────────────────────────────────────

  private initCanvas(): void {
    const canvas = this.canvasRef?.nativeElement;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    canvas.width  = canvas.offsetWidth;
    canvas.height = canvas.offsetHeight;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    ctx.font = `${canvas.height * 0.7}px Amiri, serif`;
    ctx.fillStyle = 'rgba(0, 103, 71, 0.08)';
    ctx.textAlign = 'center';
    ctx.textBaseline = 'middle';
    ctx.direction = 'rtl';
    ctx.fillText(this.letter()?.arabicChar ?? '', canvas.width / 2, canvas.height / 2);
  }

  onCanvasMouseDown(e: MouseEvent): void  { this.drawing = true;  this.updatePos(e); }
  onCanvasMouseUp(): void                 { this.drawing = false; }
  onCanvasMouseMove(e: MouseEvent): void  { if (this.drawing) this.draw(e); }
  onCanvasTouchStart(e: TouchEvent): void { e.preventDefault(); this.drawing = true;  this.updatePosTouch(e); }
  onCanvasTouchEnd(): void                { this.drawing = false; }
  onCanvasTouchMove(e: TouchEvent): void  { e.preventDefault(); if (this.drawing) this.drawTouch(e); }

  private updatePos(e: MouseEvent): void {
    const rect = (e.target as HTMLCanvasElement).getBoundingClientRect();
    this.lastX = e.clientX - rect.left;
    this.lastY = e.clientY - rect.top;
  }

  private updatePosTouch(e: TouchEvent): void {
    const rect = (e.target as HTMLCanvasElement).getBoundingClientRect();
    this.lastX = e.touches[0].clientX - rect.left;
    this.lastY = e.touches[0].clientY - rect.top;
  }

  private draw(e: MouseEvent): void {
    const canvas = this.canvasRef?.nativeElement;
    const ctx    = canvas?.getContext('2d');
    if (!ctx || !canvas) return;
    const rect = canvas.getBoundingClientRect();
    this.strokeLine(ctx, e.clientX - rect.left, e.clientY - rect.top);
  }

  private drawTouch(e: TouchEvent): void {
    const canvas = this.canvasRef?.nativeElement;
    const ctx    = canvas?.getContext('2d');
    if (!ctx || !canvas) return;
    const rect = canvas.getBoundingClientRect();
    this.strokeLine(ctx, e.touches[0].clientX - rect.left, e.touches[0].clientY - rect.top);
  }

  private strokeLine(ctx: CanvasRenderingContext2D, x: number, y: number): void {
    ctx.beginPath();
    ctx.moveTo(this.lastX, this.lastY);
    ctx.lineTo(x, y);
    ctx.strokeStyle = '#006747';
    ctx.lineWidth   = 6;
    ctx.lineCap     = 'round';
    ctx.lineJoin    = 'round';
    ctx.stroke();
    this.lastX = x;
    this.lastY = y;
  }

  clearCanvas(): void {
    const canvas = this.canvasRef?.nativeElement;
    if (!canvas) return;
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    this.initCanvas();
  }

  // ── Helpers ───────────────────────────────────────────────────────────────

  isMastered(id: number): boolean { return this.masteredIds().has(id); }

  private resetAssessment(): void {
    this.cleanup();
    this.result.set(null);
    this.errorMsg.set('');
    this.recordState.set('idle');
    this.playingWord.set('');
    this.stopAnim();
  }

  private showError(msg: string): void {
    this.errorMsg.set(msg);
    this.recordState.set('error');
    this.stopAnim('bite');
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

  ngOnDestroy(): void {
    this.stopAnim();
    this.cleanup();
  }
}
