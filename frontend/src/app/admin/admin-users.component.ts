import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UserDto, UserManagementService, ROLE_NAMES, ROLE_VALUES } from '../services/user-management.service';

@Component({
  selector: 'app-admin-users',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-users.component.html',
  styleUrl: './admin-users.component.scss'
})
export class AdminUsersComponent implements OnInit {
  private readonly svc = inject(UserManagementService);

  users = signal<UserDto[]>([]);
  filterRole = signal<string>('All');
  editingId = signal<number | null>(null);
  editUsername = '';
  editRole = 0;
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  readonly roleNames = ROLE_NAMES;
  readonly roleValues = ROLE_VALUES;
  readonly filterOptions = ['All', ...ROLE_NAMES];

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    const role = this.filterRole();
    const obs = role === 'All'
      ? this.svc.getAll()
      : this.svc.getByRole(ROLE_VALUES[role]);

    obs.subscribe({
      next: users => this.users.set(users),
      error: () => this.showError('Failed to load users.')
    });
  }

  startEdit(user: UserDto): void {
    this.editingId.set(user.id);
    this.editUsername = user.username;
    this.editRole = ROLE_VALUES[user.role] ?? 0;
  }

  cancelEdit(): void {
    this.editingId.set(null);
  }

  saveEdit(userId: number): void {
    this.svc.update(userId, { username: this.editUsername, role: this.editRole }).subscribe({
      next: updated => {
        this.users.update(list => list.map(u => u.id === userId ? updated : u));
        this.editingId.set(null);
        this.showSuccess('User updated.');
      },
      error: () => this.showError('Failed to update user.')
    });
  }

  delete(userId: number, username: string): void {
    if (!confirm(`Delete user "${username}"? This cannot be undone.`)) return;
    this.svc.delete(userId).subscribe({
      next: () => {
        this.users.update(list => list.filter(u => u.id !== userId));
        this.showSuccess('User deleted.');
      },
      error: () => this.showError('Failed to delete user.')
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
