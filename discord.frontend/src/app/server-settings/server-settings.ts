import { CommonModule } from '@angular/common';
import {
  Component,
  DestroyRef,
  EventEmitter,
  Input,
  OnChanges,
  Output,
  SimpleChanges,
  inject,
  signal,
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { concat, last, Observable } from 'rxjs';
import { Modal } from '../components/modal/modal';
import { ServersService } from '../../core/services/servers.service';
import { Server } from '../../core/classes/server.model';

type ServerSettingsTab = 'overview' | 'delete';

@Component({
  selector: 'app-server-settings',
  standalone: true,
  imports: [CommonModule, FormsModule, Modal],
  templateUrl: './server-settings.html',
  styleUrl: './server-settings.scss',
})
export class ServerSettings implements OnChanges {
  private readonly destroyRef = inject(DestroyRef);

  @Input() open = false;
  @Input() serverId: string | null = null;
  @Input() serverName = '';
  @Input() serverImage = '';

  @Output() closed = new EventEmitter<void>();
  @Output() updated = new EventEmitter<Server>();
  @Output() deleted = new EventEmitter<{ id: number }>();

  activeTab = signal<ServerSettingsTab>('overview');

  editedName = signal<string>('');
  selectedFile = signal<File | null>(null);
  previewUrl = signal<string | null>(null);

  generalError = signal<string | null>(null);
  nameError = signal<string | null>(null);
  imageError = signal<string | null>(null);
  deleteConfirmName = signal<string>('');

  isSaving = signal<boolean>(false);

  private readonly maxBytes = 1_048_576;
  private readonly allowedTypes = new Set([
    'image/png',
    'image/jpeg',
    'image/webp',
    'image/gif',
  ]);

  constructor(private serversService: ServersService) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['open']) {
      if (this.open) {
        this.resetState();
      } else {
        this.disposePreviewUrl();
      }
    }

    if (changes['serverName'] && this.open) {
      this.editedName.set(this.serverName ?? '');
    }
  }

  onTabClick(tab: ServerSettingsTab): void {
    this.activeTab.set(tab);
    this.generalError.set(null);
    this.nameError.set(null);
    this.imageError.set(null);
  }

  getDisplayedImage(): string {
    return (
      this.previewUrl() ||
      (this.serverImage?.trim() ? this.serverImage : '/serverLogo.png')
    );
  }

  onPickFileClick(fileInput: HTMLInputElement): void {
    fileInput.click();
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    input.value = '';

    this.imageError.set(null);

    if (!file) {
      return;
    }

    if (file.size <= 0) {
      this.imageError.set("Le fichier est invalide.");
      return;
    }

    if (file.size > this.maxBytes) {
      this.imageError.set("L'image doit faire au maximum 1 MB.");
      return;
    }

    if (!this.allowedTypes.has(file.type)) {
      this.imageError.set("Format d'image non supporté. Utilise PNG, JPG, WEBP ou GIF.");
      return;
    }

    this.disposePreviewUrl();
    this.selectedFile.set(file);
    this.previewUrl.set(URL.createObjectURL(file));
  }

  clearSelectedFile(): void {
    this.disposePreviewUrl();
    this.selectedFile.set(null);
    this.imageError.set(null);
  }

  close(): void {
    this.disposePreviewUrl();
    this.closed.emit();
  }

  saveOverview(): void {
    if (this.isSaving()) return;

    const serverId = this.serverId;
    if (!serverId) return;

    this.generalError.set(null);
    this.nameError.set(null);
    this.imageError.set(null);

    const trimmedName = (this.editedName() ?? '').trim();
    const nameChanged = trimmedName !== this.serverName;

    if (nameChanged) {
      if (!trimmedName) {
        this.nameError.set('Le nom du serveur est requis.');
        return;
      }
      if (trimmedName.length < 3) {
        this.nameError.set('Le nom du serveur doit contenir au moins 3 caractères.');
        return;
      }
    }

    const file = this.selectedFile();
    if (!file && !nameChanged) {
      this.close();
      return;
    }

    this.isSaving.set(true);

    const ops: Array<Observable<Server>> = [];
    if (file) ops.push(this.serversService.uploadServerImage(serverId, file));
    if (nameChanged) ops.push(this.serversService.updateServer(serverId, { name: trimmedName }));

    concat(...ops)
      .pipe(last(), takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (server) => {
          this.isSaving.set(false);
          this.updated.emit(server);
          this.close();
        },
        error: (errorResponse) => {
          this.isSaving.set(false);
          const err = errorResponse?.error ?? {};

          if (err.title || err.detail) {
            this.generalError.set(err.detail || err.title);
            return;
          }

          if (err.message) {
            this.generalError.set(err.message);
            return;
          }

          this.generalError.set("Une erreur est survenue.");
        },
      });
  }

  confirmDelete(): void {
    if (this.isSaving()) return;

    const serverId = this.serverId;
    if (!serverId) return;

    this.generalError.set(null);
    this.isSaving.set(true);

    this.serversService
      .deleteServer(serverId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => {
          this.isSaving.set(false);
          const numericId = Number(serverId);
          if (!Number.isNaN(numericId)) {
            this.deleted.emit({ id: numericId });
          }
          this.close();
        },
        error: (errorResponse) => {
          this.isSaving.set(false);
          const err = errorResponse?.error ?? {};
          this.generalError.set(err.detail || err.title || "Une erreur est survenue.");
        },
      });
  }

  canDelete(): boolean {
    return (this.deleteConfirmName() ?? '').trim() === (this.serverName ?? '').trim();
  }

  private resetState(): void {
    this.activeTab.set('overview');
    this.editedName.set(this.serverName ?? '');
    this.clearSelectedFile();
    this.generalError.set(null);
    this.nameError.set(null);
    this.imageError.set(null);
    this.deleteConfirmName.set('');
    this.isSaving.set(false);
  }

  private disposePreviewUrl(): void {
    const url = this.previewUrl();
    if (url) {
      URL.revokeObjectURL(url);
    }
    this.previewUrl.set(null);
  }
}

