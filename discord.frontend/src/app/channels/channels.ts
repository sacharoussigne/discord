import { CommonModule } from '@angular/common';
import { Component, HostListener, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Modal } from '../components/modal/modal';
import { ContextMenu } from '../components/context-menu/context-menu';
import { ActivatedRoute, Router } from '@angular/router';
import { ChannelCategory as ChannelCategoryModel } from '../../core/classes/server-category.model';
import { Channel } from '../../core/classes/channel.model';
import { ServerService } from '../../core/services/server.service';
import { ServersService } from '../../core/services/servers.service';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../core/classes/user.model';

type ChannelCategory = ChannelCategoryModel & {
  channels: Channel[];
};

@Component({
  selector: 'app-channels',
  standalone: true,
  imports: [CommonModule, FormsModule, Modal, ContextMenu],
  templateUrl: './channels.html',
  styleUrl: './channels.scss',
})
export class Channels implements OnInit {
  categories = signal<ChannelCategory[]>([]);

  currentChannelId = signal<number | null>(null);
  private serverId = signal<string | null>(null);
  rootChannels = signal<Channel[]>([]);
  serverName = signal<string>('');
  isOwner = signal<boolean>(false);

  isCreateChannelModalOpen = signal<boolean>(false);
  isCreateCategoryModalOpen = signal<boolean>(false);
  createChannelName = '';
  createCategoryName = '';
  createCategoryId: number | null = null;

  isServerMenuOpen = signal<boolean>(false);

  isAddMemberModalOpen = signal<boolean>(false);
  availableUsers = signal<User[]>([]);
  serverMembers = signal<User[]>([]);
  selectedUserId: number | null = null;
  isAddingMember = false;
  addMemberError = signal<string | null>(null);

  contextMenuOpen = false;
  contextMenuX = 0;
  contextMenuY = 0;

  constructor(
    private serverService: ServerService,
    private route: ActivatedRoute,
    private router: Router,
    private serversService: ServersService,
    private authService: AuthService,
  ) { }

  ngOnInit() {
    this.route.paramMap.subscribe((params) => {
      const serverId = params.get('id');
      const channelId = Number(params.get('channelId'));
      this.serverId.set(serverId);

      if (channelId) {
        this.currentChannelId.set(channelId);
      }

      if (!serverId) {
        this.categories.set([]);
        this.rootChannels.set([]);
        return;
      }

      this.loadCategoriesAndChannels();
      this.loadServerDetails(serverId);
    });
  }

  private loadServerDetails(serverId: string) {
    this.serversService.getServer(serverId).subscribe({
      next: (server) => {
        this.serverName.set(server.name);
        const currentUser = this.authService.user();
        if (currentUser && server.ownerId != null) {
          this.isOwner.set(currentUser.id === server.ownerId);
        } else {
          this.isOwner.set(false);
        }
      },
      error: (error) => {
        console.error('Error while loading server details', error);
      },
    });
  }

  navigateToChannel(channelId: number): void {
    const serverId = this.serverId();
    if (!serverId) return;
    this.router.navigate(['/servers', serverId, 'channels', channelId]);
  }

  private loadCategoriesAndChannels() {
    const serverId = this.serverId();
    if (!serverId) {
      return;
    }

    this.serverService
      .getCategories(serverId)
      .subscribe((categories: ChannelCategory[]) => {
        const mappedCategories: ChannelCategory[] = categories.map(
          (category) => ({
            ...category,
            channels: [],
          }),
        );

        this.serverService
          .getChannels(serverId)
          .subscribe((channels: Channel[]) => {
            const categoryMap = new Map<number, ChannelCategory>();
            const rootChannels: Channel[] = [];

            for (const category of mappedCategories) {
              categoryMap.set(category.id, category);
            }

            for (const channel of channels) {
              if (!channel.categoryId) {
                rootChannels.push(channel);
                continue;
              }

              const category = categoryMap.get(channel.categoryId);
              if (!category) continue;
              category.channels.push(channel);
            }

            this.categories.set(Array.from(categoryMap.values()));
            this.rootChannels.set(rootChannels);
          });
      });
  }

  onServerNameClick(event: MouseEvent): void {
    event.stopPropagation();
    this.isServerMenuOpen.set(!this.isServerMenuOpen());
  }

  openCreateChannelModal(categoryId: number | null = null): void {
    this.createChannelName = '';
    this.createCategoryId = categoryId;
    this.isCreateChannelModalOpen.set(true);
  }

  closeCreateChannelModal(): void {
    this.isCreateChannelModalOpen.set(false);
    this.createCategoryId = null;
  }

  confirmCreateChannel(): void {
    const trimmedName = this.createChannelName.trim();

    if (!trimmedName) {
      return;
    }

    const serverId = this.serverId();
    if (!serverId) {
      return;
    }

    this.serverService
      .createChannel(serverId, {
        name: trimmedName,
        categoryId: this.createCategoryId,
      })
      .subscribe((created: Channel) => {
        if (this.createCategoryId) {
          const category = this.categories().find(
            (cat) => cat.id === this.createCategoryId,
          );
          if (category) {
            category.channels.push(created);
            this.categories.set([...this.categories()]);
          }
        } else {
          this.rootChannels.set([...this.rootChannels(), created]);
        }
        this.closeCreateChannelModal();
      });
  }

  openCreateCategoryModal(): void {
    this.createCategoryName = '';
    this.isCreateCategoryModalOpen.set(true);
  }

  closeCreateCategoryModal(): void {
    this.isCreateCategoryModalOpen.set(false);
  }

  confirmCreateCategory(): void {
    const trimmedName = this.createCategoryName.trim();

    if (!trimmedName) {
      return;
    }

    const serverId = this.serverId();
    if (!serverId) {
      return;
    }

    this.serverService
      .createCategory(serverId, trimmedName)
      .subscribe((created: ChannelCategory) => {
        const newCategory: ChannelCategory = {
          ...created,
          channels: [],
        };

        this.categories.set([...this.categories(), newCategory]);
        this.closeCreateCategoryModal();
      });
  }

  openAddMemberModal(): void {
    if (!this.isOwner()) {
      return;
    }

    const serverId = this.serverId();
    if (!serverId) {
      return;
    }

    this.isServerMenuOpen.set(false);
    this.isAddMemberModalOpen.set(true);
    this.selectedUserId = null;
    this.addMemberError.set(null);

    this.serverService.getAllUsers().subscribe({
      next: (users) => {
        this.availableUsers.set(users);
      },
      error: (error) => {
        console.error('Error while loading users', error);
      },
    });

    this.serverService.getServerUsers(serverId).subscribe({
      next: (members) => {
        this.serverMembers.set(members);
        const memberIds = new Set(members.map((m) => m.id));
        this.availableUsers.set(
          this.availableUsers().filter((u) => !memberIds.has(u.id)),
        );
      },
      error: (error) => {
        console.error('Error while loading server members', error);
      },
    });
  }

  closeAddMemberModal(): void {
    this.isAddMemberModalOpen.set(false);
    this.addMemberError.set(null);
    this.selectedUserId = null;
  }

  confirmAddMember(): void {
    const serverId = this.serverId();
    if (!serverId || this.selectedUserId == null) {
      return;
    }

    this.isAddingMember = true;
    this.addMemberError.set(null);

    this.serverService.addUserToServer(serverId, this.selectedUserId).subscribe({
      next: () => {
        this.isAddingMember = false;
        this.closeAddMemberModal();
      },
      error: (error) => {
        console.error('Error while adding member to server', error);
        this.isAddingMember = false;
        this.addMemberError.set('Une erreur est survenue lors de l\'ajout du membre.');
      },
    });
  }

  onChannelsListContextMenu(event: MouseEvent): void {
    const target = event.target as HTMLElement;
    if (
      target.closest('.channels__category') ||
      target.closest('.channels__item')
    ) {
      return;
    }

    event.preventDefault();
    event.stopPropagation();

    this.contextMenuX = event.clientX;
    this.contextMenuY = event.clientY;
    this.contextMenuOpen = true;
  }

  closeContextMenu(): void {
    this.contextMenuOpen = false;
  }

  getContextMenuItems() {
    return [
      {
        label: 'Créer un salon',
        action: () => {
          this.openCreateChannelModal(null);
        },
      },
      {
        label: 'Créer une catégorie',
        action: () => {
          this.openCreateCategoryModal();
        },
      },
    ];
  }

  @HostListener('document:click')
  onDocumentClick() {
    if (this.isServerMenuOpen()) {
      this.isServerMenuOpen.set(false);
    }
  }
}
