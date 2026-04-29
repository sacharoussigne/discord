import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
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
    this.serversService.getServers().subscribe({
      next: (s) => {
        console.log(s);
        const newServers: Server[] = s.map(server => ({...server, image: '/serverLogo.png'}));
        this.servers.set(newServers);
      },
      error: (err) => {
        console.error('Error while loading servers', err);
      },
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
        const created: Server = {
          ...server,
          image: '/serverLogo.png',
        };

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
}
