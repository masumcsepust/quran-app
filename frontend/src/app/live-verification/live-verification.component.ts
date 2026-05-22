import {
  Component, computed, signal, OnDestroy, inject, NgZone
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import {
  LucideAngularModule,
  Mic, MicOff, Check, CircleCheck, CircleAlert, TriangleAlert,
  X, Volume2, VolumeX, ChevronLeft, ChevronRight,
  Eye, EyeOff, BookOpen, Globe, RotateCcw, MessageSquare,
  Pencil, Wifi, WifiLow, WifiHigh,
  Clock, Settings, User, Play, Pause, Info, Star,
  Highlighter, Menu, Search, Bookmark, Share2
} from 'lucide-angular';

// ── Types ──────────────────────────────────────────────────────────────────────

type VerificationStatus =
  | 'idle' | 'listening' | 'correct'
  | 'mistake' | 'tajweed' | 'reviewing' | 'paused';

type LineState = 'idle' | 'correct' | 'wrong';
type State     = 'idle' | 'connecting' | 'recording' | 'processing' | 'done' | 'error';

interface Ayah {
  number: number;
  arabic: string;
  transliteration: string;
  translation: string;
  words: string[];
}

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

interface StatusCfg {
  label: string;
  color: string;
  dot: string;
  bg: string;
  border: string;
}

// ── Mock data ──────────────────────────────────────────────────────────────────

const STUDENT = { name: 'Ibrahim Hassan', initials: 'I', level: 'Hifz · Juz 1' };
const SURAH   = { id: 1, name: 'Al-Fātiḥah', nameAr: 'الفاتحة', page: 1, juz: 1, hizb: 1 };

const FATIHA: Ayah[] = [
  { number: 1, arabic: 'بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ',
    transliteration: 'Bismillaahir Rahmaanir Raheem',
    translation: 'In the name of Allah, the Entirely Merciful, the Especially Merciful.',
    words: ['بِسۡمِ','ٱللَّهِ','ٱلرَّحۡمَٰنِ','ٱلرَّحِيمِ'] },
  { number: 2, arabic: 'ٱلۡحَمۡدُ لِلَّهِ رَبِّ ٱلۡعَٰلَمِينَ',
    transliteration: "Alhamdu lillaahi Rabbil 'Aalameen",
    translation: 'All praise is due to Allah, Lord of the worlds.',
    words: ['ٱلۡحَمۡدُ','لِلَّهِ','رَبِّ','ٱلۡعَٰلَمِينَ'] },
  { number: 3, arabic: 'ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ',
    transliteration: 'Ar-Rahmaanir-Raheem',
    translation: 'The Entirely Merciful, the Especially Merciful.',
    words: ['ٱلرَّحۡمَٰنِ','ٱلرَّحِيمِ'] },
  { number: 4, arabic: 'مَٰلِكِ يَوۡمِ ٱلدِّينِ',
    transliteration: 'Maaliki Yawmid-Deen',
    translation: 'Sovereign of the Day of Recompense.',
    words: ['مَٰلِكِ','يَوۡمِ','ٱلدِّينِ'] },
  { number: 5, arabic: 'إِيَّاكَ نَعۡبُدُ وَإِيَّاكَ نَسۡتَعِينُ',
    transliteration: "Iyyaaka na'budu wa iyyaaka nasta'een",
    translation: 'It is You we worship and You we ask for help.',
    words: ['إِيَّاكَ','نَعۡبُدُ','وَإِيَّاكَ','نَسۡتَعِينُ'] },
  { number: 6, arabic: 'ٱهۡدِنَا ٱلصِّرَٰطَ ٱلۡمُسۡتَقِيمَ',
    transliteration: 'Ihdinas-Siraatal-Mustaqeem',
    translation: 'Guide us to the straight path.',
    words: ['ٱهۡدِنَا','ٱلصِّرَٰطَ','ٱلۡمُسۡتَقِيمَ'] },
  { number: 7,
    arabic: 'صِرَٰطَ ٱلَّذِينَ أَنۡعَمۡتَ عَلَيۡهِمۡ غَيۡرِ ٱلۡمَغۡضُوبِ عَلَيۡهِمۡ وَلَا ٱلضَّآلِّينَ',
    transliteration: "Siraatal-lazeena an'amta 'alayhim ghayril-maghdoobi 'alayhim wa lad-daalleen",
    translation: 'The path of those upon whom You have bestowed favor, not of those who have earned anger or of those who are astray.',
    words: ['صِرَٰطَ','ٱلَّذِينَ','أَنۡعَمۡتَ','عَلَيۡهِمۡ','غَيۡرِ','ٱلۡمَغۡضُوبِ','عَلَيۡهِمۡ','وَلَا','ٱلضَّآلِّينَ'] },
];

const STATUS_CYCLE: VerificationStatus[] = [
  'idle','listening','correct','mistake','tajweed','reviewing','paused',
];

const STATUS: Record<VerificationStatus, StatusCfg> = {
  idle:      { label: 'Ready to listen',           color:'#9CA3AF', dot:'#D1D5DB', bg:'transparent', border:'transparent' },
  listening: { label: 'Listening…',                color:'#059669', dot:'#059669', bg:'rgba(5,150,105,0.06)', border:'rgba(5,150,105,0.18)' },
  correct:   { label: 'Correct recitation',        color:'#047857', dot:'#059669', bg:'rgba(5,150,105,0.08)', border:'rgba(5,150,105,0.22)' },
  mistake:   { label: 'Mispronunciation detected', color:'#DC2626', dot:'#EF4444', bg:'rgba(220,38,38,0.05)', border:'rgba(220,38,38,0.18)' },
  tajweed:   { label: 'Tajweed correction needed', color:'#B45309', dot:'#D97706', bg:'rgba(217,119,6,0.05)', border:'rgba(217,119,6,0.18)' },
  reviewing: { label: 'Reviewing recitation…',     color:'#4F46E5', dot:'#6366F1', bg:'rgba(99,102,241,0.05)', border:'rgba(99,102,241,0.18)' },
  paused:    { label: 'Session paused',            color:'#9CA3AF', dot:'#D1D5DB', bg:'transparent', border:'transparent' },
};

// Arabic-Indic numeral helper
const AR_NUM = ['٠','١','٢','٣','٤','٥','٦','٧','٨','٩'];
function toAr(n: number): string {
  return String(n).split('').map(d => AR_NUM[+d]).join('');
}

// ── Component ──────────────────────────────────────────────────────────────────

@Component({
  selector: 'app-live-verification',
  standalone: true,
  imports: [FormsModule, LucideAngularModule],
  template: `
<div class="lv-root" style="background:#F0EDE6; min-height:100svh; font-family:'DM Sans',system-ui,sans-serif; color:#1C1917;">

  <!-- ▓▓ HEADER ▓▓ -->
  <header class="lv-header">

    <button class="lv-hdr-icon-btn">
      <lucide-angular [img]="MenuIcon" [size]="20" color="#57534E" strokeWidth="1.8"></lucide-angular>
    </button>

    <div class="lv-hdr-student">
      <div class="lv-avatar">{{ student.initials }}</div>
    </div>

    <div class="lv-hdr-surah" (click)="cycleStatus()">
      <span class="lv-hdr-surah-name">{{ surah.name }}</span>
      <span class="lv-hdr-surah-meta">PAGE {{ surah.page }} · JUZ {{ surah.juz }} · HIZB {{ surah.hizb }}</span>
    </div>

    <div class="flex items-center gap-1">
      <button class="lv-hdr-icon-btn">
        <lucide-angular [img]="SearchIcon" [size]="18" color="#57534E" strokeWidth="1.8"></lucide-angular>
      </button>
      <button class="lv-hdr-icon-btn" (click)="toggleSession()">
        <lucide-angular [img]="verificationStatus()==='paused' ? PlayIcon : PauseIcon"
          [size]="18" [color]="verificationStatus()==='paused' ? '#059669' : '#57534E'" strokeWidth="1.8">
        </lucide-angular>
      </button>
      <button class="lv-hdr-icon-btn lv-hdr-icon-btn--emerald">
        <lucide-angular [img]="BookmarkIcon" [size]="18" color="#fff" strokeWidth="1.8"></lucide-angular>
      </button>
    </div>
  </header>

  <!-- ▓▓ MUSHAF PAGE ▓▓ -->
  <div class="lv-page-wrap">
    <div class="lv-page">

      <!-- Bismillah centered (special styling for verse 1) -->
      <div class="lv-bismillah" dir="rtl" lang="ar" (click)="selectAyah(0)">
        <div [class.lv-active-row]="currentAyahIndex() === 0">
          <div class="lv-ayah-content">
            @if (currentAyahIndex() === 0) {
              @for (word of ayahs[0].words; track word; let j = $index) {
                <span class="lv-w" [style]="wordStyle(j)">{{ word }}</span>
              }
            } @else {
              <span>{{ ayahs[0].arabic }}</span>
            }
          </div>
        </div>
        <span class="lv-ayah-num" title="Verse 1">{{ toAr(1) }}</span>
      </div>

      <!-- Verses 2–7 -->
      @for (ayah of ayahs; track ayah.number; let i = $index) {
        @if (i > 0) {
          <div
            class="lv-ayah-row"
            [class.lv-active-row]="i === currentAyahIndex()"
            (click)="selectAyah(i)"
            dir="rtl" lang="ar">
            <div class="lv-ayah-content">
              @if (i === currentAyahIndex()) {
                @for (word of ayah.words; track word; let j = $index) {
                  <span class="lv-w" [style]="wordStyle(j)">{{ word }}</span>
                }
              } @else {
                {{ ayah.arabic }}
              }
            </div>
            <span class="lv-ayah-num" [title]="'Verse ' + ayah.number">{{ toAr(ayah.number) }}</span>
          </div>
        }
      }

      <!-- Page footer -->
      <div class="lv-page-footer">
        <span style="letter-spacing:0.12em; font-size:10px; color:#A8A090;">AL-FĀTIḤAH</span>
        <span style="color:#C4A870; font-size:11px;">·  {{ toAr(10) }}  ·</span>
        <span style="letter-spacing:0.1em; font-size:10px; color:#A8A090;">JUZ 1</span>
      </div>
    </div>
  </div>

  <!-- ▓▓ TRANSLATION CARD ▓▓ -->
  @if (showTranslation()) {
    <div class="lv-translation-card">
      <p class="text-sm leading-relaxed" style="color:#57534E;">{{ currentAyah().translation }}</p>
      @if (showTransliteration()) {
        <p class="text-xs italic mt-2" style="color:#A8A29E;">{{ currentAyah().transliteration }}</p>
      }
    </div>
  }

  <!-- ▓▓ TEACHER NOTE ▓▓ -->
  @if (currentNote()) {
    <div class="lv-note-card">
      <lucide-angular [img]="PencilIcon" [size]="11" color="#6366F1" strokeWidth="2" class="flex-shrink-0 mt-0.5"></lucide-angular>
      <p class="text-xs leading-relaxed" style="color:#4F46E5;">{{ currentNote() }}</p>
    </div>
  }

  <!-- ▓▓ WRONG WORD BREAKDOWN ▓▓ -->
  @if (wsResult() && !wsResult()!.allCorrect) {
    <div class="lv-breakdown">
      <p class="text-[10px] font-semibold tracking-widest mb-3" style="color:#A8A29E; text-transform:uppercase;">Words to practice</p>
      <div class="flex flex-wrap gap-2" dir="rtl">
        @for (w of wsResult()!.results; track w.index) {
          @if (!w.isCorrect) {
            <span class="lv-wrong-chip">{{ w.expected }}</span>
          }
        }
      </div>
    </div>
  }

  <!-- Spacer -->
  <div style="height:164px;"></div>

  <!-- ▓▓ LIVE SESSION BAR ▓▓ -->
  <div class="lv-live-bar">

    <!-- LIVE badge -->
    <div class="lv-live-badge">
      <span class="lv-live-dot"></span>
      <span>LIVE</span>
    </div>

    <!-- Waveform -->
    <div class="lv-waveform">
      @for (bar of waveformBars; track bar; let i = $index) {
        <div class="lv-wbar" [style]="wbarStyle(i)"></div>
      }
    </div>

    <!-- Right: word + score -->
    <div class="lv-live-score">
      @if (partialText()) {
        <span class="lv-live-word" dir="rtl" lang="ar">{{ lastSpokenWord() }}</span>
      }
      <span>{{ currentAyahIndex()+1 }}:{{ ayahs.length }} · {{ matchPct() }}%</span>
    </div>
  </div>

  <!-- ▓▓ BOTTOM TOOLBAR ▓▓ -->
  <div class="lv-toolbar">
    <button class="lv-tool" (click)="toggleTafsir()">
      <lucide-angular [img]="BookOpenIcon" [size]="20" [color]="showTafsir() ? '#059669' : '#78716C'" strokeWidth="1.6"></lucide-angular>
      <span [style]="showTafsir() ? 'color:#059669' : ''">TAFSIR</span>
    </button>
    <button class="lv-tool" (click)="toggleTranslation()">
      <lucide-angular [img]="EyeIcon" [size]="20" [color]="showTranslation() ? '#059669' : '#78716C'" strokeWidth="1.6"></lucide-angular>
      <span [style]="showTranslation() ? 'color:#059669' : ''">TRANSLATION</span>
    </button>
    <button class="lv-tool" (click)="openNoteModal()">
      <lucide-angular [img]="PencilIcon" [size]="20" color="#78716C" strokeWidth="1.6"></lucide-angular>
      <span>NOTE</span>
    </button>
    <button class="lv-tool" (click)="toggleMute()">
      <lucide-angular [img]="isMuted() ? VolumeXIcon : Volume2Icon" [size]="20" [color]="isMuted() ? '#DC2626' : '#78716C'" strokeWidth="1.6"></lucide-angular>
      <span [style]="isMuted() ? 'color:#DC2626' : ''">{{ isMuted() ? 'UNMUTE' : 'AUDIO' }}</span>
    </button>
  </div>

  <!-- ▓▓ MIC FAB ▓▓ -->
  <div class="lv-fab-wrap">
    @if (isRecording()) {
      <div class="lv-fab-ring lv-fab-ring--a"></div>
      <div class="lv-fab-ring lv-fab-ring--b"></div>
    }
    <button class="lv-fab" [style]="fabStyle()" (click)="toggleRecording()">
      <lucide-angular [img]="isRecording() ? MicOffIcon : MicIcon" [size]="26" color="white" strokeWidth="2"></lucide-angular>
    </button>
  </div>

  <!-- ▓▓ NOTE MODAL ▓▓ -->
  @if (showNoteModal()) {
    <div class="lv-modal-backdrop" (click)="onModalBackdropClick($event)">
      <div class="lv-modal lv-modal-rise">
        <div class="flex items-start justify-between mb-4">
          <div>
            <h3 class="text-sm font-semibold" style="color:#1C1917;">Teacher note</h3>
            <p class="text-xs mt-1" dir="rtl" lang="ar" style="font-family:'Noto Naskh Arabic',serif; color:#A8A29E;">
              {{ currentAyah().arabic }}
            </p>
          </div>
          <button class="lv-modal-close" (click)="closeNoteModal()">
            <lucide-angular [img]="XIcon" [size]="14" color="#78716C" strokeWidth="2.5"></lucide-angular>
          </button>
        </div>
        <textarea
          class="lv-modal-ta"
          placeholder="Observation or feedback for this verse…"
          [ngModel]="noteText()"
          (ngModelChange)="noteText.set($event)"
          rows="3">
        </textarea>
        <div class="flex gap-2.5 mt-3">
          <button class="lv-modal-cancel" (click)="closeNoteModal()">Cancel</button>
          <button class="lv-modal-save"   (click)="saveNote()">Save note</button>
        </div>
      </div>
    </div>
  }

</div>
  `,
  styles: [`
    :host { display: block; }

    /* ── Keyframes ─────────────────────────────────────────── */
    @keyframes liveDot  { 0%,100%{opacity:1;transform:scale(1)} 50%{opacity:0.3;transform:scale(0.75)} }
    @keyframes dotPulse { 0%,100%{opacity:1} 50%{opacity:0.35} }
    @keyframes barWave  { 0%,100%{transform:scaleY(0.2)} 50%{transform:scaleY(1)} }
    @keyframes ringOut  { 0%{transform:scale(1);opacity:0.5} 100%{transform:scale(2.6);opacity:0} }
    @keyframes modalRise{ from{transform:translateY(28px);opacity:0} to{transform:translateY(0);opacity:1} }
    @keyframes rowLight { from{background:rgba(5,150,105,0.18)} to{background:rgba(5,150,105,0.07)} }

    /* ── Header ────────────────────────────────────────────── */
    .lv-header {
      position: sticky; top: 0; z-index: 50;
      display: flex; align-items: center; gap: 8px;
      height: 60px; padding: 0 12px;
      background: #fff;
      border-bottom: 1px solid #E7E2D9;
      box-shadow: 0 1px 0 rgba(0,0,0,0.03);
    }
    .lv-hdr-icon-btn {
      width: 36px; height: 36px; border-radius: 10px;
      display: flex; align-items: center; justify-content: center;
      transition: background 0.15s;
    }
    .lv-hdr-icon-btn:active { background: rgba(0,0,0,0.05); }
    .lv-hdr-icon-btn--emerald { background: #059669; }
    .lv-hdr-icon-btn--emerald:active { background: #047857; }
    .lv-hdr-student { display: flex; align-items: center; }
    .lv-avatar {
      width: 32px; height: 32px; border-radius: 8px;
      background: linear-gradient(135deg,#059669,#047857);
      display: flex; align-items: center; justify-content: center;
      font-size: 13px; font-weight: 700; color: #fff;
    }
    .lv-hdr-surah {
      flex: 1; display: flex; flex-direction: column; align-items: center;
      cursor: pointer; user-select: none;
    }
    .lv-hdr-surah-name {
      font-size: 15px; font-weight: 700; color: #1C1917; line-height: 1.2;
    }
    .lv-hdr-surah-meta {
      font-size: 9px; letter-spacing: 0.12em; color: #A8A29E;
      text-transform: uppercase; margin-top: 1px;
    }

    /* ── Mushaf page ───────────────────────────────────────── */
    .lv-page-wrap {
      padding: 16px 16px 0;
    }
    .lv-page {
      background: #fff;
      border-radius: 16px;
      padding: 36px 20px 20px;
      box-shadow: 0 2px 24px rgba(0,0,0,0.07), 0 1px 4px rgba(0,0,0,0.04);
      border: 1px solid rgba(0,0,0,0.04);
    }

    /* Bismillah (verse 1) special */
    .lv-bismillah {
      text-align: center;
      margin-bottom: 10px;
      cursor: pointer;
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 10px;
      flex-direction: row-reverse;
      position: relative;
    }

    /* Generic ayah row */
    .lv-ayah-row {
      display: flex;
      align-items: baseline;
      justify-content: flex-start;
      flex-direction: row-reverse;
      gap: 8px;
      padding: 10px 8px;
      border-radius: 10px;
      margin-bottom: 2px;
      cursor: pointer;
      transition: background 0.2s;
      line-height: 2;
    }
    .lv-ayah-row:hover { background: rgba(0,0,0,0.02); }

    /* Active row highlight */
    .lv-active-row {
      background: rgba(5,150,105,0.07) !important;
      border-radius: 10px;
      animation: rowLight 0.5s ease-out;
    }
    .lv-bismillah .lv-active-row,
    .lv-ayah-row.lv-active-row { outline: 1px solid rgba(5,150,105,0.18); }

    /* Ayah content (the arabic words area) */
    .lv-ayah-content {
      font-family: 'Noto Naskh Arabic','Amiri Quran',serif;
      font-size: clamp(1.35rem,4.5vw,1.75rem);
      direction: rtl;
      text-align: right;
      line-height: 2.2;
      flex: 1;
      color: #1C1917;
    }

    /* Individual word span */
    .lv-w {
      display: inline;
      margin: 0 2px;
      padding: 1px 3px;
      border-radius: 4px;
      transition: color 0.3s, text-shadow 0.3s;
      cursor: default;
    }

    /* Ayah number ornament */
    .lv-ayah-num {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      flex-shrink: 0;
      width: 30px;
      height: 30px;
      border-radius: 50%;
      border: 1.5px solid #C4A860;
      color: #9A7830;
      font-size: 11px;
      font-family: 'Noto Naskh Arabic', serif;
      background: rgba(196,168,96,0.06);
      margin-top: 4px;
      align-self: flex-start;
    }

    /* Page footer */
    .lv-page-footer {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-top: 24px;
      padding-top: 14px;
      border-top: 1px solid #F0EDE6;
    }

    /* ── Translation card ──────────────────────────────────── */
    .lv-translation-card {
      margin: 12px 16px 0;
      padding: 14px 16px;
      background: #fff;
      border-radius: 12px;
      border: 1px solid #E7E2D9;
    }

    /* ── Teacher note ──────────────────────────────────────── */
    .lv-note-card {
      display: flex;
      align-items: flex-start;
      gap: 8px;
      margin: 10px 16px 0;
      padding: 12px 14px;
      background: rgba(99,102,241,0.05);
      border: 1px solid rgba(99,102,241,0.12);
      border-radius: 12px;
    }
    .lv-note-card p { font-size: 12px; line-height: 1.6; color: #4F46E5; }

    /* ── Breakdown ─────────────────────────────────────────── */
    .lv-breakdown {
      margin: 10px 16px 0;
      padding: 14px 16px;
      background: rgba(220,38,38,0.04);
      border: 1px solid rgba(220,38,38,0.1);
      border-radius: 12px;
    }
    .lv-wrong-chip {
      padding: 5px 12px;
      border-radius: 10px;
      font-family: 'Noto Naskh Arabic', serif;
      font-size: 1.1rem;
      background: rgba(220,38,38,0.06);
      border: 1px solid rgba(220,38,38,0.14);
      color: #B91C1C;
    }

    /* ── Live session bar ──────────────────────────────────── */
    .lv-live-bar {
      position: fixed;
      bottom: 56px;
      left: 0; right: 0;
      z-index: 40;
      height: 52px;
      display: flex;
      align-items: center;
      gap: 10px;
      padding: 0 16px 0 14px;
      background: #0F172A;
    }
    .lv-live-badge {
      display: flex;
      align-items: center;
      gap: 5px;
      flex-shrink: 0;
      font-size: 10px;
      font-weight: 800;
      letter-spacing: 0.1em;
      color: #F87171;
      padding: 3px 8px;
      background: rgba(239,68,68,0.12);
      border: 1px solid rgba(239,68,68,0.2);
      border-radius: 999px;
    }
    .lv-live-dot {
      width: 6px; height: 6px; border-radius: 9999px;
      background: #EF4444;
      animation: liveDot 1.6s ease-in-out infinite;
    }

    /* Waveform */
    .lv-waveform {
      flex: 1;
      display: flex;
      align-items: center;
      gap: 2px;
      height: 32px;
      overflow: hidden;
    }
    .lv-wbar {
      width: 3px;
      border-radius: 2px;
      background: #10B981;
      transform-origin: center;
      animation: barWave 1.2s ease-in-out infinite;
      flex-shrink: 0;
    }

    /* Score */
    .lv-live-score {
      display: flex;
      align-items: center;
      gap: 6px;
      flex-shrink: 0;
      font-size: 11px;
      font-weight: 600;
      color: #64748B;
      white-space: nowrap;
    }
    .lv-live-word {
      font-family: 'Noto Naskh Arabic', serif;
      font-size: 15px;
      color: #CBD5E1;
    }

    /* ── Bottom toolbar ────────────────────────────────────── */
    .lv-toolbar {
      position: fixed;
      bottom: 0; left: 0; right: 0;
      z-index: 40;
      height: 56px;
      display: flex;
      align-items: center;
      justify-content: space-around;
      background: #fff;
      border-top: 1px solid #E7E2D9;
    }
    .lv-tool {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 2px;
      padding: 6px 8px;
      border-radius: 10px;
      transition: opacity 0.15s;
    }
    .lv-tool:active { opacity: 0.6; }
    .lv-tool span {
      font-size: 8px;
      font-weight: 700;
      letter-spacing: 0.1em;
      color: #78716C;
      text-transform: uppercase;
    }

    /* ── Mic FAB ───────────────────────────────────────────── */
    .lv-fab-wrap {
      position: fixed;
      bottom: 36px;
      right: 16px;
      z-index: 50;
      display: flex;
      align-items: center;
      justify-content: center;
      width: 64px;
      height: 64px;
    }
    .lv-fab-ring {
      position: absolute;
      inset: 0;
      border-radius: 9999px;
      animation: ringOut 2s ease-out infinite;
    }
    .lv-fab-ring--a { background: rgba(5,150,105,0.2); }
    .lv-fab-ring--b { inset: -10px; background: rgba(5,150,105,0.1); animation-delay: 0.75s; }
    .lv-fab {
      position: relative;
      width: 60px;
      height: 60px;
      border-radius: 9999px;
      display: flex;
      align-items: center;
      justify-content: center;
      transition: all 0.25s;
      box-shadow: 0 4px 20px rgba(5,150,105,0.4);
    }
    .lv-fab:active { transform: scale(0.92); }

    /* ── Modal ─────────────────────────────────────────────── */
    .lv-modal-backdrop {
      position: fixed;
      inset: 0;
      z-index: 70;
      display: flex;
      align-items: flex-end;
      justify-content: center;
      background: rgba(0,0,0,0.4);
      backdrop-filter: blur(6px);
    }
    .lv-modal {
      width: 100%;
      max-width: 520px;
      margin: 0 12px 12px;
      padding: 20px;
      background: #fff;
      border-radius: 20px;
      box-shadow: 0 -4px 40px rgba(0,0,0,0.12);
    }
    .lv-modal-rise { animation: modalRise 0.24s ease-out; }
    .lv-modal-close {
      width: 30px; height: 30px; border-radius: 9999px;
      display: flex; align-items: center; justify-content: center;
      background: #F5F5F4;
      flex-shrink: 0; margin-left: 12px;
    }
    .lv-modal-ta {
      width: 100%;
      border-radius: 12px;
      padding: 12px 14px;
      font-size: 14px;
      resize: none;
      outline: none;
      background: #FAFAF8;
      border: 1px solid #E7E2D9;
      color: #1C1917;
      font-family: 'DM Sans', sans-serif;
      min-height: 80px;
    }
    .lv-modal-ta:focus { border-color: rgba(5,150,105,0.4); }
    .lv-modal-cancel {
      flex: 1; padding: 11px;
      border-radius: 12px;
      font-size: 13px; font-weight: 600;
      background: #F5F5F4;
      color: #78716C;
    }
    .lv-modal-save {
      flex: 1; padding: 11px;
      border-radius: 12px;
      font-size: 13px; font-weight: 600;
      background: linear-gradient(135deg,#059669,#047857);
      color: #fff;
      box-shadow: 0 4px 16px rgba(5,150,105,0.25);
    }

    /* ── Scrollbar ─────────────────────────────────────────── */
    * { scrollbar-width: none; }
    *::-webkit-scrollbar { display: none; }
  `],
})
export class LiveVerificationComponent implements OnDestroy {
  private readonly zone = inject(NgZone);

  // ── Icons ──────────────────────────────────────────────────────────────────
  readonly MenuIcon          = Menu;
  readonly SearchIcon        = Search;
  readonly BookmarkIcon      = Bookmark;
  readonly Share2Icon        = Share2;
  readonly MicIcon           = Mic;
  readonly MicOffIcon        = MicOff;
  readonly CheckIcon         = Check;
  readonly CircleCheckIcon   = CircleCheck;
  readonly CircleAlertIcon   = CircleAlert;
  readonly TriangleAlertIcon = TriangleAlert;
  readonly XIcon             = X;
  readonly Volume2Icon       = Volume2;
  readonly VolumeXIcon       = VolumeX;
  readonly ChevronLeftIcon   = ChevronLeft;
  readonly ChevronRightIcon  = ChevronRight;
  readonly EyeIcon           = Eye;
  readonly EyeOffIcon        = EyeOff;
  readonly BookOpenIcon      = BookOpen;
  readonly GlobeIcon         = Globe;
  readonly RotateCcwIcon     = RotateCcw;
  readonly MessageSquareIcon = MessageSquare;
  readonly PencilIcon        = Pencil;
  readonly WifiIcon          = Wifi;
  readonly WifiLowIcon       = WifiLow;
  readonly WifiHighIcon      = WifiHigh;
  readonly ClockIcon         = Clock;
  readonly SettingsIcon      = Settings;
  readonly UserIcon          = User;
  readonly PlayIcon          = Play;
  readonly PauseIcon         = Pause;
  readonly InfoIcon          = Info;
  readonly StarIcon          = Star;
  readonly HighlighterIcon   = Highlighter;

  // ── Helpers ────────────────────────────────────────────────────────────────
  readonly toAr = toAr;

  // ── Static data ────────────────────────────────────────────────────────────
  readonly student      = STUDENT;
  readonly surah        = SURAH;
  readonly ayahs        = FATIHA;
  readonly waveformBars = Array.from({ length: 24 }, (_, i) => i);

  // ── UI signals ─────────────────────────────────────────────────────────────
  readonly verificationStatus  = signal<VerificationStatus>('idle');
  readonly currentAyahIndex    = signal(4); // start on verse 5 (matches screenshot)
  readonly lineStates          = signal<LineState[]>(FATIHA.map(() => 'idle'));
  readonly highlightedWords    = signal<Set<number>>(new Set());
  readonly isMuted             = signal(false);
  readonly showTranslation     = signal(true);
  readonly showTransliteration = signal(false);
  readonly showTafsir          = signal(false);
  readonly showNoteModal       = signal(false);
  readonly noteText            = signal('');
  readonly notesByAyah         = signal<Record<number, string>>({});
  readonly sessionSeconds      = signal(0);

  // ── WS / recording state ───────────────────────────────────────────────────
  readonly wsState     = signal<State>('idle');
  readonly wsResult    = signal<VerificationResult | null>(null);
  readonly partialText = signal('');
  readonly isRecording = signal(false);

  private ws: WebSocket | null        = null;
  private recorder: MediaRecorder | null = null;
  private stream: MediaStream | null  = null;
  private timerRef?: ReturnType<typeof setInterval>;
  private statusCycleIdx              = 4; // start at 'listening'

  constructor() {
    this.startTimer();
    // Demo: start in listening state to match screenshot
    this.verificationStatus.set('listening');
  }

  // ── Computed ───────────────────────────────────────────────────────────────

  readonly formattedTime = computed(() => {
    const s = this.sessionSeconds();
    return `${String(Math.floor(s/60)).padStart(2,'0')}:${String(s%60).padStart(2,'0')}`;
  });

  readonly currentAyah = computed(() => this.ayahs[this.currentAyahIndex()]);

  readonly currentStatus = computed<StatusCfg>(() => STATUS[this.verificationStatus()]);

  readonly completedCount = computed(() => this.lineStates().filter(s => s !== 'idle').length);

  readonly sessionProgress = computed(() =>
    Math.round((this.completedCount() / this.ayahs.length) * 100)
  );

  readonly currentNote = computed(() => this.notesByAyah()[this.currentAyahIndex()] ?? '');

  readonly liveWordStates = computed((): ('idle'|'correct'|'wrong')[] => {
    const result = this.wsResult();
    if (result) return result.results.map(w => w.isCorrect ? 'correct' : 'wrong');
    const partial = this.partialText();
    const words   = this.currentAyah().words;
    if (!partial) return words.map(() => 'idle');
    const spoken = partial.trim().split(/\s+/).filter(Boolean);
    return words.map((t, i) => {
      if (i >= spoken.length) return 'idle';
      return this.normalize(t) === this.normalize(spoken[i]) ? 'correct' : 'wrong';
    });
  });

  readonly lastSpokenWord = computed(() => {
    const p = this.partialText();
    if (!p) return '';
    const parts = p.trim().split(/\s+/).filter(Boolean);
    return parts[parts.length - 1] ?? '';
  });

  // ── Style helpers ──────────────────────────────────────────────────────────

  wordStyle(j: number): string {
    const ws  = this.liveWordStates()[j];
    const hl  = this.highlightedWords().has(j);
    const cur = this.verificationStatus() === 'listening' && j === this.liveMatchedCount();
    if (hl)              return 'color:#4F46E5; background:rgba(99,102,241,0.1); border-radius:4px;';
    if (ws === 'correct') return 'color:#047857; text-shadow:0 0 8px rgba(5,150,105,0.3);';
    if (ws === 'wrong')   return 'color:#B91C1C; text-shadow:0 0 8px rgba(220,38,38,0.3);';
    if (cur)             return 'color:#B45309; text-shadow:0 0 8px rgba(217,119,6,0.3);';
    return 'color:#1C1917;';
  }

  fabStyle(): string {
    if (this.isRecording())
      return 'background:linear-gradient(135deg,#DC2626,#B91C1C); box-shadow:0 4px 20px rgba(220,38,38,0.45);';
    if (this.verificationStatus() === 'paused')
      return 'background:#E7E2D9; box-shadow:none;';
    return 'background:linear-gradient(135deg,#059669,#047857); box-shadow:0 4px 20px rgba(5,150,105,0.4);';
  }

  wbarStyle(i: number): string {
    // realistic waveform heights pattern
    const h = [8,14,22,18,30,12,28,20,34,16,26,32,24,38,20,28,14,32,18,26,12,20,16,10];
    const d = Array.from({length:24},(_,k) => +(k*0.05).toFixed(2));
    const isActive = this.isRecording() || this.verificationStatus() === 'listening';
    const color = isActive ? '#10B981' : '#1E3A5F';
    return `height:${h[i]??16}px; background:${color}; animation-delay:${d[i]??0}s; ${isActive ? '' : 'animation:none;'}`;
  }

  matchPct(): number {
    const r = this.wsResult();
    if (!r) return this.isRecording() ? 98 : 0;
    return Math.round((r.results.filter(w => w.isCorrect).length / r.results.length) * 100);
  }

  // ── Live word count ────────────────────────────────────────────────────────

  private liveMatchedCount(): number {
    const p = this.partialText();
    if (!p) return -1;
    return p.trim().split(/\s+/).filter(Boolean).length;
  }

  // ── Teacher actions ────────────────────────────────────────────────────────

  approveAyah(): void {
    this.verificationStatus.set('correct');
    const s = [...this.lineStates()]; s[this.currentAyahIndex()] = 'correct'; this.lineStates.set(s);
  }

  requestRepeat(): void {
    this.verificationStatus.set('listening');
    this.wsResult.set(null); this.partialText.set(''); this.highlightedWords.set(new Set());
  }

  flagTajweed(): void {
    this.verificationStatus.set('tajweed');
    const s = [...this.lineStates()]; s[this.currentAyahIndex()] = 'wrong'; this.lineStates.set(s);
  }

  flagMistake(): void {
    this.verificationStatus.set('mistake');
    const s = [...this.lineStates()]; s[this.currentAyahIndex()] = 'wrong'; this.lineStates.set(s);
  }

  highlightWord(j: number): void {
    const set = new Set(this.highlightedWords());
    set.has(j) ? set.delete(j) : set.add(j);
    this.highlightedWords.set(set);
  }

  openNoteModal():  void { this.showNoteModal.set(true); }
  closeNoteModal(): void { this.showNoteModal.set(false); }

  onModalBackdropClick(e: MouseEvent): void {
    if ((e.target as HTMLElement) === e.currentTarget) this.closeNoteModal();
  }

  saveNote(): void {
    const text = this.noteText().trim();
    if (text) {
      const notes = { ...this.notesByAyah() };
      notes[this.currentAyahIndex()] = text;
      this.notesByAyah.set(notes);
    }
    this.noteText.set('');
    this.closeNoteModal();
  }

  // ── Toggles ────────────────────────────────────────────────────────────────

  toggleMute():            void { this.isMuted.update(v => !v); }
  toggleTranslation():     void { this.showTranslation.update(v => !v); }
  toggleTransliteration(): void { this.showTransliteration.update(v => !v); }
  toggleTafsir():          void { this.showTafsir.update(v => !v); }

  toggleSession(): void {
    if (this.verificationStatus() === 'paused') {
      this.verificationStatus.set('idle'); this.startTimer();
    } else {
      this.verificationStatus.set('paused'); this.stopTimer();
    }
  }

  cycleStatus(): void {
    this.statusCycleIdx = (this.statusCycleIdx + 1) % STATUS_CYCLE.length;
    this.verificationStatus.set(STATUS_CYCLE[this.statusCycleIdx]);
  }

  // ── Navigation ─────────────────────────────────────────────────────────────

  selectAyah(i: number): void {
    if (this.wsState() === 'recording' || this.wsState() === 'connecting') return;
    this.cleanup();
    this.currentAyahIndex.set(i);
    this.wsResult.set(null); this.partialText.set('');
    this.highlightedWords.set(new Set());
    this.wsState.set('idle'); this.verificationStatus.set('idle');
  }

  nextAyah(): void { const n = this.currentAyahIndex()+1; if (n < this.ayahs.length) this.selectAyah(n); }
  prevAyah(): void { const p = this.currentAyahIndex()-1; if (p >= 0) this.selectAyah(p); }

  // ── Recording ──────────────────────────────────────────────────────────────

  toggleRecording(): void {
    if (this.verificationStatus() === 'paused') return;
    if (this.isRecording()) {
      this.stopRecording();
    } else {
      this.wsResult.set(null); this.partialText.set('');
      this.beginWsSession(() => this.startMediaRecorder());
    }
  }

  private beginWsSession(onReady: () => void): void {
    this.cleanup();
    this.wsState.set('connecting');
    const proto  = location.protocol === 'https:' ? 'wss:' : 'ws:';
    const target = encodeURIComponent(this.currentAyah().arabic);
    this.ws = new WebSocket(`${proto}//${location.host}/ws/pronunciation?target=${target}`);
    this.ws.binaryType = 'arraybuffer';
    this.ws.onopen    = () => onReady();
    this.ws.onmessage = (e) => this.zone.run(() => this.handleWsMsg(e));
    this.ws.onerror   = () => this.zone.run(() => this.wsState.set('error'));
    this.ws.onclose   = () => { if (this.wsState() === 'processing') this.wsState.set('error'); };
  }

  private startMediaRecorder(): void {
    navigator.mediaDevices.getUserMedia({ audio: true })
      .then(stream => {
        this.stream = stream;
        const mime = ['audio/webm;codecs=opus','audio/webm','']
          .find(t => !t || MediaRecorder.isTypeSupported(t)) ?? '';
        this.recorder = new MediaRecorder(stream, mime ? { mimeType: mime } : {});
        this.recorder.ondataavailable = async (e) => {
          if (e.data.size > 0 && this.ws?.readyState === WebSocket.OPEN)
            this.ws.send(await e.data.arrayBuffer());
        };
        this.recorder.onstop = () => {
          setTimeout(() => { if (this.ws?.readyState === WebSocket.OPEN) this.ws.send('DONE'); }, 150);
        };
        this.recorder.start(200);
        this.zone.run(() => {
          this.isRecording.set(true);
          this.wsState.set('recording');
          this.verificationStatus.set('listening');
        });
      })
      .catch(() => this.zone.run(() => this.wsState.set('error')));
  }

  private stopRecording(): void {
    this.wsState.set('processing');
    this.verificationStatus.set('reviewing');
    this.isRecording.set(false);
    this.recorder?.stop();
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
  }

  private handleWsMsg(e: MessageEvent): void {
    try {
      const data = JSON.parse(e.data as string) as Record<string, unknown>;
      if ('partial' in data) { this.partialText.set(data['partial'] as string); return; }
      if ('error'   in data) { this.wsState.set('error'); return; }
      const result = data as unknown as VerificationResult;
      this.partialText.set(''); this.wsResult.set(result); this.wsState.set('done');
      this.verificationStatus.set(result.allCorrect ? 'correct' : 'mistake');
      const states = [...this.lineStates()];
      states[this.currentAyahIndex()] = result.allCorrect ? 'correct' : 'wrong';
      this.lineStates.set(states);
    } catch { /* ignore */ }
  }

  // ── Timer ──────────────────────────────────────────────────────────────────

  private startTimer(): void {
    this.stopTimer();
    this.timerRef = setInterval(() =>
      this.zone.run(() => this.sessionSeconds.update(s => s + 1)), 1000);
  }

  private stopTimer(): void {
    if (this.timerRef) { clearInterval(this.timerRef); this.timerRef = undefined; }
  }

  // ── Arabic normalisation ───────────────────────────────────────────────────

  private normalize(text: string): string {
    return text
      .replace(/[ً-ٰٟۖ-ۜـ]/g,'')
      .replace(/[آأإٱ]/g,'ا')
      .replace(/ى/g,'ي')
      .replace(/ة/g,'ه')
      .trim();
  }

  // ── Cleanup ────────────────────────────────────────────────────────────────

  private cleanup(): void {
    try { this.recorder?.stop(); } catch { /* ignore */ }
    this.recorder = null;
    this.stream?.getTracks().forEach(t => t.stop());
    this.stream = null;
    this.isRecording.set(false);
    if (this.ws && this.ws.readyState < WebSocket.CLOSING) this.ws.close();
    this.ws = null;
  }

  ngOnDestroy(): void { this.stopTimer(); this.cleanup(); }
}
