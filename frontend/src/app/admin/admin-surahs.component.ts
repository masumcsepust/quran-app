import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { SurahDto, SurahService, SaveSurahRequest } from '../services/surah.service';

const EMPTY_FORM = (): SaveSurahRequest => ({
  number: 0,
  arabicName: '',
  nameTransliterated: '',
  nameTranslation: '',
  nameTranslationBn: '',
  totalAyahs: 0,
  revelationType: 'Meccan',
  juzNumber: 1
});

@Component({
  selector: 'app-admin-surahs',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './admin-surahs.component.html',
  styleUrl: './admin-surahs.component.scss'
})
export class AdminSurahsComponent implements OnInit {
  private readonly svc = inject(SurahService);

  surahs      = signal<SurahDto[]>([]);
  editingId   = signal<number | null>(null);
  showCreate  = signal(false);
  error       = signal<string | null>(null);
  success     = signal<string | null>(null);

  form: SaveSurahRequest = EMPTY_FORM();
  readonly revelationTypes = ['Meccan', 'Medinan'];

  ngOnInit(): void { this.load(); }

  load(): void {
    this.svc.getAll().subscribe({
      next: data => this.surahs.set(data),
      error: () => this.showError('Failed to load surahs.')
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = EMPTY_FORM();
    this.showCreate.set(true);
  }

  openEdit(s: SurahDto): void {
    this.showCreate.set(false);
    this.form = {
      number: s.number,
      arabicName: s.arabicName,
      nameTransliterated: s.nameTransliterated,
      nameTranslation: s.nameTranslation,
      nameTranslationBn: s.nameTranslationBn,
      totalAyahs: s.totalAyahs,
      revelationType: s.revelationType,
      juzNumber: s.juzNumber
    };
    this.editingId.set(s.id);
  }

  cancelForm(): void {
    this.editingId.set(null);
    this.showCreate.set(false);
  }

  submitCreate(): void {
    this.svc.create(this.form).subscribe({
      next: created => {
        this.surahs.update(list => [...list, created].sort((a, b) => a.number - b.number));
        this.showCreate.set(false);
        this.showSuccess('Surah created.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to create surah.')
    });
  }

  submitEdit(id: number): void {
    this.svc.update(id, this.form).subscribe({
      next: updated => {
        this.surahs.update(list =>
          list.map(s => s.id === id ? updated : s).sort((a, b) => a.number - b.number)
        );
        this.editingId.set(null);
        this.showSuccess('Surah updated.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to update surah.')
    });
  }

  delete(id: number, name: string): void {
    if (!confirm(`Delete "${name}" and ALL its ayahs? This cannot be undone.`)) return;
    this.svc.delete(id).subscribe({
      next: () => {
        this.surahs.update(list => list.filter(s => s.id !== id));
        if (this.editingId() === id) this.editingId.set(null);
        this.showSuccess('Surah deleted.');
      },
      error: () => this.showError('Failed to delete surah.')
    });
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
