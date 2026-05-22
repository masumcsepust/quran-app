import {
  Component, ElementRef, OnDestroy, QueryList, ViewChildren, computed, inject, signal
} from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { ProgressService } from '../services/progress.service';

type RecordState = 'idle' | 'connecting' | 'recording' | 'processing' | 'done' | 'error';
type LetterProgress = 'idle' | 'mastered' | 'needs-work';
type Tab = 'lesson' | 'forms' | 'practice' | 'write';

interface PhonemeScore  { phoneme: string; accuracyScore: number; }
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

interface ArabicLetter {
  letter:         string;
  name:           string;
  nameBn:         string;
  nameRoman:      string;
  example:        string;
  exampleMeaning: string;
}

const ARABIC_LETTERS: ArabicLetter[] = [
  { letter:'ا', name:'أَلِف',  nameBn:'আলিফ',   nameRoman:'Alif',   example:'أَسَد',      exampleMeaning:'সিংহ'       },
  { letter:'ب', name:'بَاء',   nameBn:'বা',      nameRoman:'Baa',    example:'بَيت',       exampleMeaning:'ঘর'         },
  { letter:'ت', name:'تَاء',   nameBn:'তা',      nameRoman:'Taa',    example:'تُفَّاح',    exampleMeaning:'আপেল'       },
  { letter:'ث', name:'ثَاء',   nameBn:'ছা',      nameRoman:'Thaa',   example:'ثَعلَب',     exampleMeaning:'শিয়াল'     },
  { letter:'ج', name:'جِيم',   nameBn:'জিম',     nameRoman:'Jiim',   example:'جَبَل',      exampleMeaning:'পর্বত'      },
  { letter:'ح', name:'حَاء',   nameBn:'হা',      nameRoman:'Haa',    example:'حَمَل',      exampleMeaning:'ভেড়া'       },
  { letter:'خ', name:'خَاء',   nameBn:'খা',      nameRoman:'Khaa',   example:'خُبز',       exampleMeaning:'রুটি'       },
  { letter:'د', name:'دَال',   nameBn:'দাল',     nameRoman:'Daal',   example:'دَجَاج',     exampleMeaning:'মুরগি'      },
  { letter:'ذ', name:'ذَال',   nameBn:'জাল',     nameRoman:'Dhaal',  example:'ذِئب',       exampleMeaning:'নেকড়ে'     },
  { letter:'ر', name:'رَاء',   nameBn:'রা',      nameRoman:'Raa',    example:'رَجُل',      exampleMeaning:'পুরুষ'      },
  { letter:'ز', name:'زَاي',   nameBn:'জাই',     nameRoman:'Zaay',   example:'زَهرَة',     exampleMeaning:'ফুল'        },
  { letter:'س', name:'سِين',   nameBn:'সিন',     nameRoman:'Siin',   example:'سَمَكَة',    exampleMeaning:'মাছ'        },
  { letter:'ش', name:'شِين',   nameBn:'শিন',     nameRoman:'Shiin',  example:'شَمس',       exampleMeaning:'সূর্য'      },
  { letter:'ص', name:'صَاد',   nameBn:'সাদ',     nameRoman:'Saad',   example:'صَقر',       exampleMeaning:'বাজপাখি'    },
  { letter:'ض', name:'ضَاد',   nameBn:'দোয়াদ',  nameRoman:'Daad',   example:'ضَفدَع',     exampleMeaning:'ব্যাঙ'       },
  { letter:'ط', name:'طَاء',   nameBn:'তোয়া',   nameRoman:"Taa'",   example:'طَاوُوس',    exampleMeaning:'ময়ূর'       },
  { letter:'ظ', name:'ظَاء',   nameBn:'জোয়া',   nameRoman:'Zhaa',   example:'ظَبي',       exampleMeaning:'হরিণ'       },
  { letter:'ع', name:'عَين',   nameBn:'আইন',     nameRoman:'Ayn',    example:'عَسَل',      exampleMeaning:'মধু'        },
  { letter:'غ', name:'غَين',   nameBn:'গাইন',    nameRoman:'Ghayn',  example:'غَزَال',     exampleMeaning:'গজেল'       },
  { letter:'ف', name:'فَاء',   nameBn:'ফা',      nameRoman:'Faa',    example:'فِيل',       exampleMeaning:'হাতি'       },
  { letter:'ق', name:'قَاف',   nameBn:'কাফ',     nameRoman:'Qaaf',   example:'قِطَّة',     exampleMeaning:'বিড়াল'     },
  { letter:'ك', name:'كَاف',   nameBn:'কাফ',     nameRoman:'Kaaf',   example:'كَلب',       exampleMeaning:'কুকুর'      },
  { letter:'ل', name:'لَام',   nameBn:'লাম',     nameRoman:'Laam',   example:'لَيمُون',    exampleMeaning:'লেবু'       },
  { letter:'م', name:'مِيم',   nameBn:'মিম',     nameRoman:'Miim',   example:'مَاء',       exampleMeaning:'পানি'       },
  { letter:'ن', name:'نُون',   nameBn:'নুন',     nameRoman:'Nuun',   example:'نَمر',       exampleMeaning:'বাঘ'        },
  { letter:'ه', name:'هَاء',   nameBn:'হা',      nameRoman:"Haa'",   example:'هِلَال',     exampleMeaning:'অর্ধচন্দ্র' },
  { letter:'و', name:'وَاو',   nameBn:'ওয়াও',   nameRoman:'Waaw',   example:'وَردَة',     exampleMeaning:'গোলাপ'      },
  { letter:'ي', name:'يَاء',   nameBn:'ইয়া',    nameRoman:'Yaa',    example:'يَد',        exampleMeaning:'হাত'        },
];

// Letters that do not connect to the following character (right-side only)
const NON_CONNECTING = new Set(['ا', 'و', 'د', 'ذ', 'ر', 'ز']);

@Component({
  selector: 'app-letter-learning',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './letter-learning.component.html',
  styleUrl: './letter-learning.component.scss'
})
export class LetterLearningComponent implements OnDestroy {

  @ViewChildren('railBtn') railBtns?: QueryList<ElementRef<HTMLButtonElement>>;

  private readonly progressSvc = inject(ProgressService);

  readonly letters      = ARABIC_LETTERS;
  readonly activeIndex  = signal(0);
  readonly progress     = signal<LetterProgress[]>(ARABIC_LETTERS.map(() => 'idle'));
  readonly activeTab    = signal<Tab>('lesson');

  readonly recordState  = signal<RecordState>('idle');
  readonly errorMsg     = signal('');
  readonly result       = signal<AssessmentResult | null>(null);
  readonly playingWord  = signal('');
  readonly waveformBars = Array.from({ length: 20 }, (_, i) => i);

  readonly activeLetter = computed(() => this.letters[this.activeIndex()]);

  readonly isBusy = computed(() =>
    this.recordState() === 'connecting' || this.recordState() === 'processing'
  );

  readonly masteredCount = computed(() =>
    this.progress().filter(p => p === 'mastered').length
  );

  readonly xpScore = computed(() => this.masteredCount() * 50);
  readonly level   = computed(() => Math.floor(this.masteredCount() / 7) + 1);
  readonly streak  = computed(() => this.progressSvc.currentStreak());

  readonly letterForms = computed(() => {
    const l = this.activeLetter();
    const nc = NON_CONNECTING.has(l.letter);
    return {
      isolated: l.letter,
      initial:  nc ? l.letter            : l.letter + 'ـ',
      medial:   nc ? 'ـ' + l.letter : 'ـ' + l.letter + 'ـ',
      final:    'ـ' + l.letter,
    };
  });

  private ws:       WebSocket | null = null;
  private recorder: MediaRecorder | null = null;
  private stream:   MediaStream | null = null;

  // ── Navigation ────────────────────────────────────────────────────────────

  selectLetter(index: number): void {
    if (this.isBusy() || this.recordState() === 'recording') return;
    this.cleanup();
    this.activeIndex.set(index);
    this.result.set(null);
    this.errorMsg.set('');
    this.recordState.set('idle');
    if (this.ws?.readyState === WebSocket.OPEN)
      this.ws.send(`REF:${this.letters[index].name}`);
    setTimeout(() => this.scrollRailToActive(), 50);
  }

  nextLetter(): void {
    const next = this.activeIndex() + 1;
    if (next < this.letters.length) this.selectLetter(next);
  }

  prevLetter(): void {
    const prev = this.activeIndex() - 1;
    if (prev >= 0) this.selectLetter(prev);
  }

  setTab(tab: Tab): void { this.activeTab.set(tab); }

  private scrollRailToActive(): void {
    this.railBtns?.toArray()[this.activeIndex()]
      ?.nativeElement.scrollIntoView({ behavior: 'smooth', block: 'nearest', inline: 'center' });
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
    const proto = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const ref   = encodeURIComponent(this.activeLetter().name);
    this.ws = new WebSocket(`${proto}//${location.host}/ws/letter-pronunciation?ref=${ref}`);
    this.ws.binaryType = 'arraybuffer';
    this.ws.onopen    = () => onReady();
    this.ws.onmessage = (e) => this.handleMessage(e);
    this.ws.onerror   = () => this.showError('WebSocket connection failed.');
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
      })
      .catch(() => this.showError('মাইক্রোফোনের অ্যাক্সেস অস্বীকার করা হয়েছে।'));
  }

  private stopRecording(): void {
    this.recordState.set('processing');
    this.recorder?.stop();
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
  }

  // ── Message handling ──────────────────────────────────────────────────────

  private handleMessage(e: MessageEvent): void {
    try {
      const data = JSON.parse(e.data as string) as Record<string, unknown>;
      if ('error' in data) { this.showError(data['error'] as string); return; }
      const assessment = data as unknown as AssessmentResult;
      this.result.set(assessment);
      this.recordState.set('done');
      const states = [...this.progress()];
      states[this.activeIndex()] = assessment.isAccepted ? 'mastered' : 'needs-work';
      this.progress.set(states);
    } catch {
      this.showError('সার্ভার থেকে অপঠনযোগ্য প্রতিক্রিয়া।');
    }
  }

  // ── TTS ───────────────────────────────────────────────────────────────────

  speakLetter(text: string): void {
    if (this.playingWord() === text) return;
    this.playingWord.set(text);
    const audio = new Audio(`/api/pronunciation/speak?text=${encodeURIComponent(text)}`);
    audio.onended = () => this.playingWord.set('');
    audio.onerror = () => this.playingWord.set('');
    audio.play().catch(() => this.playingWord.set(''));
  }

  // ── Reset ─────────────────────────────────────────────────────────────────

  resetAttempt(): void {
    this.cleanup();
    this.result.set(null);
    this.errorMsg.set('');
    this.recordState.set('idle');
  }

  private showError(msg: string): void {
    this.errorMsg.set(msg);
    this.recordState.set('error');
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

  ngOnDestroy(): void { this.cleanup(); }
}
