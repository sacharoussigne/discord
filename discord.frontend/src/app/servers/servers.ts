import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Server } from '../../core/classes/server.model';
import { Server as ServerComponent } from './server/server';
import { Icon } from '../components/icon/icon';

import { Modal } from '../components/modal/modal';
import { ServersService } from '../../core/services/servers.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-servers',
  standalone: true,
  imports: [CommonModule, FormsModule, ServerComponent, Modal, Icon],
  templateUrl: './servers.html',
  styleUrl: './servers.scss',
})
export class Servers implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  servers = signal<Server[]>([]);

  isCreateModalOpen = false;
  newServerName = '';
  createGeneralError = signal<string | null>(null);
  createFieldErrors = signal<{ [key: string]: string[] }>({});

  constructor(
    private serversService: ServersService,
    private router: Router,
  ) { }

  ngOnInit(): void {
    this.serversService
      .getServers()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
      next: (s) => {
        this.servers.set(s.map((server) => this.normalizeServer(server)));
      },
      error: (err) => {
        console.error('Error while loading servers', err);
      },
    });

    this.serversService.serverUpdated$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((updated) => {
        const normalized = this.normalizeServer(updated);
        this.servers.update((servers) =>
          servers.map((s) => (s.id === normalized.id ? { ...s, ...normalized } : s)),
        );
      });

    this.serversService.serverDeleted$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((deletedId) => {
        this.servers.update((servers) => servers.filter((s) => s.id !== deletedId));
      });
  }

  openCreateModal() {
    this.isCreateModalOpen = true;
    this.newServerName = '';
  }

  closeCreateModal() {
    this.isCreateModalOpen = false;
    this.createGeneralError.set(null);
    this.createFieldErrors.set({});
  }

  confirmCreateServer() {
    const name = this.newServerName.trim();
    if (!name) {
      return;
    }

    this.createGeneralError.set(null);
    this.createFieldErrors.set({});

    this.serversService.createServer(name).subscribe({
      next: (server) => {
        const created = this.normalizeServer(server);
        this.servers.update((servers) => [...servers, created]);
        this.closeCreateModal();
      },
      error: (errorResponse) => {
        const err = errorResponse?.error ?? {};
        if (err.message) {
          this.createGeneralError.set(err.message);
        }

        const rawFieldErrors = err.errors || {};
        const normalizedFieldErrors: { [key: string]: string[] } = {};
        Object.keys(rawFieldErrors).forEach((key) => {
          const lowerKey = key.toLowerCase();
          normalizedFieldErrors[lowerKey] = rawFieldErrors[key];
        });

        this.createFieldErrors.set(normalizedFieldErrors);
      },
    });
  }

  navigateToServer(serverId: string) {
    this.router.navigate(['/servers', serverId]);
  }

  private normalizeServer(server: Server): Server {
    const image = server.image?.trim() ? server.image : '/serverLogo.png';
    return { ...server, image };
  }
}
