import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { WordDto, WordService, SaveWordRequest } from '../services/word.service';
import { AyahDto, AyahService } from '../services/ayah.service';
import { SurahDto, SurahService } from '../services/surah.service';

const EMPTY_FORM = (): SaveWordRequest => ({
  wordOrdered: 0,
  textAr: '',
  textBn: '',
  textEn: ''
});

@Component({
  selector: 'app-admin-words',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-words.component.html',
  styleUrl: './admin-words.component.scss'
})
export class AdminWordsComponent implements OnInit {
  private readonly wordSvc  = inject(WordService);
  private readonly ayahSvc  = inject(AyahService);
  private readonly surahSvc = inject(SurahService);

  surahs      = signal<SurahDto[]>([]);
  ayahs       = signal<AyahDto[]>([]);
  words       = signal<WordDto[]>([]);

  selectedSurahId = signal<number | null>(null);
  selectedAyahId  = signal<number | null>(null);

  editingId   = signal<number | null>(null);
  showCreate  = signal(false);
  processing  = signal(false);
  uploading   = signal(false);
  error       = signal<string | null>(null);
  success     = signal<string | null>(null);

  form: SaveWordRequest = EMPTY_FORM();
  selectedFile: File | null = null;

  ngOnInit(): void {
    this.surahSvc.getAll().subscribe({
      next: data => this.surahs.set(data),
      error: () => this.showError('Failed to load surahs.')
    });
  }

  onSurahChange(surahId: number): void {
    this.selectedSurahId.set(surahId);
    this.selectedAyahId.set(null);
    this.ayahs.set([]);
    this.words.set([]);
    this.cancelForm();

    if (!surahId) return;

    this.ayahSvc.getBySurah(surahId).subscribe({
      next: data => this.ayahs.set(data),
      error: () => this.showError('Failed to load ayahs.')
    });
  }

  onAyahChange(ayahId: number): void {
    this.selectedAyahId.set(ayahId);
    this.words.set([]);
    this.cancelForm();

    if (!ayahId) return;
    this.loadWords();
  }

  loadWords(): void {
    const aid = this.selectedAyahId();
    if (!aid) return;
    this.wordSvc.getByAyah(aid).subscribe({
      next: data => this.words.set(data),
      error: () => this.showError('Failed to load words.')
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = EMPTY_FORM();
    this.showCreate.set(true);
  }

  openEdit(w: WordDto): void {
    this.showCreate.set(false);
    this.form = { wordOrdered: w.wordOrdered, textAr: w.textAr, textBn: w.textBn, textEn: w.textEn };
    this.editingId.set(w.id);
  }

  cancelForm(): void {
    this.editingId.set(null);
    this.showCreate.set(false);
  }

  submitCreate(): void {
    const aid = this.selectedAyahId();
    if (!aid) return;
    this.wordSvc.create(aid, this.form).subscribe({
      next: created => {
        this.words.update(list => [...list, created].sort((a, b) => a.wordOrdered - b.wordOrdered));
        this.showCreate.set(false);
        this.showSuccess('Word created.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to create word.')
    });
  }

  submitEdit(id: number): void {
    const aid = this.selectedAyahId();
    if (!aid) return;
    this.wordSvc.update(aid, id, this.form).subscribe({
      next: updated => {
        this.words.update(list =>
          list.map(w => w.id === id ? updated : w).sort((a, b) => a.wordOrdered - b.wordOrdered)
        );
        this.editingId.set(null);
        this.showSuccess('Word updated.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to update word.')
    });
  }

  delete(id: number, order: number): void {
    if (!confirm(`Delete word #${order}? This cannot be undone.`)) return;
    const aid = this.selectedAyahId();
    if (!aid) return;
    this.wordSvc.delete(aid, id).subscribe({
      next: () => {
        this.words.update(list => list.filter(w => w.id !== id));
        if (this.editingId() === id) this.editingId.set(null);
        this.showSuccess('Word deleted.');
      },
      error: () => this.showError('Failed to delete word.')
    });
  }

  processWords(): void {
    const sid = this.selectedSurahId();
    if (!sid) return;
    if (!confirm('Split every ayah\'s ArabicText into words and upsert into the word table for this entire surah?')) return;
    this.processing.set(true);
    this.wordSvc.processSurahWords(sid).subscribe({
      next: res => {
        this.processing.set(false);
        this.showSuccess(`Done — ${res.inserted} inserted, ${res.updated} updated across ${res.ayahsProcessed} ayahs.`);
        this.loadWords();
      },
      error: () => {
        this.processing.set(false);
        this.showError('Failed to process words.');
      }
    });
  }

  onFileChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  uploadExcel(): void {
    const aid = this.selectedAyahId();
    if (!aid || !this.selectedFile) return;
    this.uploading.set(true);
    this.wordSvc.bulkUpload(aid, this.selectedFile).subscribe({
      next: res => {
        this.uploading.set(false);
        this.selectedFile = null;
        this.showSuccess(`Upload done — ${res.inserted} inserted, ${res.updated} updated.`);
        this.loadWords();
      },
      error: err => {
        this.uploading.set(false);
        const msgs: string[] = err?.error?.errors;
        this.showError(msgs ? msgs.join(' | ') : (err?.error?.error ?? 'Upload failed.'));
      }
    });
  }

  private showError(msg: string): void {
    this.error.set(msg);
    setTimeout(() => this.error.set(null), 5000);
  }

  private showSuccess(msg: string): void {
    this.success.set(msg);
    setTimeout(() => this.success.set(null), 3500);
  }
}
