import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ArabicLetterDto, ArabicLetterService, SaveArabicLetterRequest } from '../services/arabic-letter.service';

const EMPTY_FORM = (): SaveArabicLetterRequest => ({
  letterName: '',
  arabicChar: '',
  audioUrl: '',
  visemeTimelineJson: '[]'
});

@Component({
  selector: 'app-admin-letters',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-letters.component.html',
  styleUrl: './admin-letters.component.scss'
})
export class AdminLettersComponent implements OnInit {
  private readonly svc = inject(ArabicLetterService);

  letters = signal<ArabicLetterDto[]>([]);
  editingId = signal<number | null>(null);
  showCreateForm = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);
  jsonError = signal<string | null>(null);

  form: SaveArabicLetterRequest = EMPTY_FORM();

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.svc.getAll().subscribe({
      next: data => this.letters.set(data),
      error: () => this.showError('Failed to load letters.')
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = EMPTY_FORM();
    this.jsonError.set(null);
    this.showCreateForm.set(true);
  }

  openEdit(letter: ArabicLetterDto): void {
    this.showCreateForm.set(false);
    this.form = {
      letterName: letter.letterName,
      arabicChar: letter.arabicChar,
      audioUrl: letter.audioUrl,
      visemeTimelineJson: this.prettyJson(letter.visemeTimelineJson)
    };
    this.jsonError.set(null);
    this.editingId.set(letter.id);
  }

  cancelForm(): void {
    this.editingId.set(null);
    this.showCreateForm.set(false);
    this.jsonError.set(null);
  }

  submitCreate(): void {
    if (!this.validateJson()) return;
    this.svc.create(this.form).subscribe({
      next: created => {
        this.letters.update(l => [...l, created]);
        this.showCreateForm.set(false);
        this.showSuccess('Letter created.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to create letter.')
    });
  }

  submitEdit(id: number): void {
    if (!this.validateJson()) return;
    this.svc.update(id, this.form).subscribe({
      next: updated => {
        this.letters.update(l => l.map(x => x.id === id ? updated : x));
        this.editingId.set(null);
        this.showSuccess('Letter updated.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to update letter.')
    });
  }

  delete(id: number, name: string): void {
    if (!confirm(`Delete "${name}"? This cannot be undone.`)) return;
    this.svc.delete(id).subscribe({
      next: () => {
        this.letters.update(l => l.filter(x => x.id !== id));
        if (this.editingId() === id) this.editingId.set(null);
        this.showSuccess('Letter deleted.');
      },
      error: () => this.showError('Failed to delete letter.')
    });
  }

  private validateJson(): boolean {
    try {
      JSON.parse(this.form.visemeTimelineJson);
      this.jsonError.set(null);
      return true;
    } catch {
      this.jsonError.set('Viseme timeline must be valid JSON array.');
      return false;
    }
  }

  countVisemes(json: string): number {
    try { const arr = JSON.parse(json); return Array.isArray(arr) ? arr.length : 0; }
    catch { return 0; }
  }

  private prettyJson(json: string): string {
    try { return JSON.stringify(JSON.parse(json), null, 2); }
    catch { return json; }
  }

  private showError(msg: string): void {
    this.error.set(msg);
    setTimeout(() => this.error.set(null), 4000);
  }

  private showSuccess(msg: string): void {
    this.success.set(msg);
    setTimeout(() => this.success.set(null), 3000);
  }
}
