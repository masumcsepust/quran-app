import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AyahDto, AyahService, SaveAyahRequest } from '../services/ayah.service';
import { SurahDto, SurahService } from '../services/surah.service';

const EMPTY_FORM = (): SaveAyahRequest => ({
  number: 0,
  arabicText: '',
  arabicHtml: '',
  translation: '',
  translationBn: ''
});

@Component({
  selector: 'app-admin-ayahs',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './admin-ayahs.component.html',
  styleUrl: './admin-ayahs.component.scss'
})
export class AdminAyahsComponent implements OnInit {
  private readonly ayahSvc  = inject(AyahService);
  private readonly surahSvc = inject(SurahService);
  private readonly route    = inject(ActivatedRoute);

  surahId   = signal(0);
  surah     = signal<SurahDto | null>(null);
  ayahs     = signal<AyahDto[]>([]);
  editingId = signal<number | null>(null);
  showCreate = signal(false);
  error     = signal<string | null>(null);
  success   = signal<string | null>(null);

  form: SaveAyahRequest = EMPTY_FORM();

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('surahId'));
    this.surahId.set(id);
    this.surahSvc.getById(id).subscribe({ next: s => this.surah.set(s) });
    this.loadAyahs();
  }

  loadAyahs(): void {
    this.ayahSvc.getBySurah(this.surahId()).subscribe({
      next: data => this.ayahs.set(data),
      error: () => this.showError('Failed to load ayahs.')
    });
  }

  openCreate(): void {
    this.editingId.set(null);
    this.form = EMPTY_FORM();
    this.showCreate.set(true);
  }

  openEdit(a: AyahDto): void {
    this.showCreate.set(false);
    this.form = {
      number: a.number,
      arabicText: a.arabicText,
      arabicHtml: a.arabicHtml,
      translation: a.translation,
      translationBn: a.translationBn
    };
    this.editingId.set(a.id);
  }

  cancelForm(): void {
    this.editingId.set(null);
    this.showCreate.set(false);
  }

  submitCreate(): void {
    this.ayahSvc.create(this.surahId(), this.form).subscribe({
      next: created => {
        this.ayahs.update(list => [...list, created].sort((a, b) => a.number - b.number));
        this.showCreate.set(false);
        this.showSuccess('Ayah created.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to create ayah.')
    });
  }

  submitEdit(id: number): void {
    this.ayahSvc.update(this.surahId(), id, this.form).subscribe({
      next: updated => {
        this.ayahs.update(list =>
          list.map(a => a.id === id ? updated : a).sort((a, b) => a.number - b.number)
        );
        this.editingId.set(null);
        this.showSuccess('Ayah updated.');
      },
      error: err => this.showError(err?.error?.error ?? 'Failed to update ayah.')
    });
  }

  delete(id: number, num: number): void {
    if (!confirm(`Delete Ayah ${num}? This cannot be undone.`)) return;
    this.ayahSvc.delete(this.surahId(), id).subscribe({
      next: () => {
        this.ayahs.update(list => list.filter(a => a.id !== id));
        if (this.editingId() === id) this.editingId.set(null);
        this.showSuccess('Ayah deleted.');
      },
      error: () => this.showError('Failed to delete ayah.')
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
