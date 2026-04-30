import { CommonModule } from '@angular/common';
import { Component, DestroyRef, HostListener, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { Modal } from '../components/modal/modal';
import { ContextMenu } from '../components/context-menu/context-menu';
import { Icon } from '../components/icon/icon';
import { ServerSettings } from '../server-settings/server-settings';
import { ActivatedRoute, Router } from '@angular/router';
import { ChannelCategory as ChannelCategoryModel } from '../../core/classes/server-category.model';
import { Channel } from '../../core/classes/channel.model';
import { ServerService } from '../../core/services/server.service';
import { ServersService } from '../../core/services/servers.service';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../core/classes/user.model';
import { filter, forkJoin, map, switchMap, tap } from 'rxjs';

type ChannelCategory = ChannelCategoryModel & {
  channels: Channel[];
};

type ContextMenuTarget =
  | { kind: 'list' }
  | { kind: 'category'; categoryId: number; categoryName: string }
  | { kind: 'channel'; channelId: number; channelName: string; categoryId: number | null };

type DeleteTarget =
  | { kind: 'category'; categoryId: number; categoryName: string }
  | { kind: 'channel'; channelId: number; channelName: string };

type RenameTarget =
  | { kind: 'category'; categoryId: number; categoryName: string }
  | { kind: 'channel'; channelId: number; channelName: string; categoryId: number | null };

@Component({
  selector: 'app-channels',
  standalone: true,
  imports: [CommonModule, FormsModule, Modal, ContextMenu, Icon, ServerSettings],
  templateUrl: './channels.html',
  styleUrl: './channels.scss',
})
export class Channels implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  categories = signal<ChannelCategory[]>([]);
  collapsedCategoryIds = signal<Set<number>>(new Set());

  currentChannelId = signal<number | null>(null);
  serverId = signal<string | null>(null);
  rootChannels = signal<Channel[]>([]);
  serverName = signal<string>('');
  serverImage = signal<string>('');
  isOwner = signal<boolean>(false);

  isCreateChannelModalOpen = signal<boolean>(false);
  isCreateCategoryModalOpen = signal<boolean>(false);
  createChannelName = '';
  createCategoryName = '';
  createCategoryId: number | null = null;

  isServerMenuOpen = signal<boolean>(false);
  isServerSettingsOpen = signal<boolean>(false);

  isAddMemberModalOpen = signal<boolean>(false);
  availableUsers = signal<User[]>([]);
  serverMembers = signal<User[]>([]);
  selectedUserId: number | null = null;
  isAddingMember = false;
  addMemberError = signal<string | null>(null);

  contextMenuOpen = false;
  contextMenuX = 0;
  contextMenuY = 0;
  contextMenuTarget = signal<ContextMenuTarget>({ kind: 'list' });

  isDeleteModalOpen = signal<boolean>(false);
  deleteTarget = signal<DeleteTarget | null>(null);

  isRenameModalOpen = signal<boolean>(false);
  renameTarget = signal<RenameTarget | null>(null);
  renameName = '';

  constructor(
    private serverService: ServerService,
    private route: ActivatedRoute,
    private router: Router,
    private serversService: ServersService,
    private authService: AuthService,
  ) { }

  ngOnInit() {
    this.route.paramMap
      .pipe(
        map((params) => ({
          serverId: params.get('id'),
          channelId: Number(params.get('channelId')),
        })),
        tap(({ serverId, channelId }) => {
          this.serverId.set(serverId);
          this.currentChannelId.set(channelId || null);

          if (!serverId) {
            this.categories.set([]);
            this.rootChannels.set([]);
            this.serverName.set('');
            this.serverImage.set('');
            this.isOwner.set(false);
          }
        }),
        filter(({ serverId }) => !!serverId),
        switchMap(({ serverId }) =>
          forkJoin({
            server: this.serversService.getServer(serverId!),
            categories: this.serverService.getCategories(serverId!),
            channels: this.serverService.getChannels(serverId!),
          }),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: ({ server, categories, channels }) => {
          this.serverName.set(server.name);
          this.serverImage.set(server.image ?? '');

          const currentUser = this.authService.user();
          this.isOwner.set(!!currentUser && currentUser.id === server.ownerId);

          const mappedCategories: ChannelCategory[] = categories.map((category) => ({
            ...category,
            channels: [],
          }));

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
        },
        error: (error) => {
          console.error('Error while loading server data', error);
        },
      });
  }


  navigateToChannel(channelId: number): void {
    const serverId = this.serverId();
    if (!serverId) return;
    this.router.navigate(['/servers', serverId, 'channels', channelId]);
  }


  onServerNameClick(event: MouseEvent): void {
    event.stopPropagation();
    this.isServerMenuOpen.set(!this.isServerMenuOpen());
  }

  openServerSettings(): void {
    if (!this.isOwner()) return;
    this.isServerMenuOpen.set(false);
    this.isServerSettingsOpen.set(true);
  }

  closeServerSettings(): void {
    this.isServerSettingsOpen.set(false);
  }

  onServerUpdated(server: { name: string; image?: string }): void {
    if (server.name) {
      this.serverName.set(server.name);
    }
    if (server.image != null) {
      this.serverImage.set(server.image);
    }
    this.closeServerSettings();
  }

  onServerDeleted(): void {
    const serverId = this.serverId();
    this.closeServerSettings();
    if (serverId) {
      this.router.navigate(['/servers']);
    }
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

    forkJoin({
      users: this.serverService.getAllUsers(),
      members: this.serverService.getServerUsers(serverId),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: ({ users, members }) => {
          this.serverMembers.set(members);
          const memberIds = new Set(members.map((m) => m.id));
          this.availableUsers.set(users.filter((u) => !memberIds.has(u.id)));
        },
        error: (error) => {
          console.error('Error while loading server members/users', error);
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
    this.contextMenuTarget.set({ kind: 'list' });
    this.contextMenuOpen = true;
  }

  onCategoryContextMenu(event: MouseEvent, category: ChannelCategory): void {
    event.preventDefault();
    event.stopPropagation();

    this.contextMenuX = event.clientX;
    this.contextMenuY = event.clientY;
    this.contextMenuTarget.set({
      kind: 'category',
      categoryId: category.id,
      categoryName: category.name,
    });
    this.contextMenuOpen = true;
  }

  toggleCategory(categoryId: number): void {
    const next = new Set(this.collapsedCategoryIds());
    if (next.has(categoryId)) {
      next.delete(categoryId);
    } else {
      next.add(categoryId);
    }
    this.collapsedCategoryIds.set(next);
  }

  isCategoryCollapsed(categoryId: number): boolean {
    return this.collapsedCategoryIds().has(categoryId);
  }

  onChannelContextMenu(event: MouseEvent, channel: Channel): void {
    event.preventDefault();
    event.stopPropagation();

    this.contextMenuX = event.clientX;
    this.contextMenuY = event.clientY;
    this.contextMenuTarget.set({
      kind: 'channel',
      channelId: channel.id,
      channelName: channel.name,
      categoryId: channel.categoryId ?? null,
    });
    this.contextMenuOpen = true;
  }

  closeContextMenu(): void {
    this.contextMenuOpen = false;
  }

  getContextMenuItems() {
    const target = this.contextMenuTarget();

    if (target.kind === 'category') {
      return [
        {
          label: 'Créer un salon',
          action: () => {
            this.openCreateChannelModal(target.categoryId);
          },
        },
        {
          label: this.isOwner()
            ? 'Renommer la catégorie'
            : 'Renommer la catégorie (propriétaire uniquement)',
          disabled: !this.isOwner(),
          action: () => {
            this.openRenameCategoryModal(target.categoryId, target.categoryName);
          },
        },
        {
          label: this.isOwner()
            ? 'Supprimer la catégorie'
            : 'Supprimer la catégorie (propriétaire uniquement)',
          disabled: !this.isOwner(),
          variant: 'danger' as const,
          action: () => {
            this.openDeleteCategoryModal(target.categoryId, target.categoryName);
          },
        },
      ];
    }

    if (target.kind === 'channel') {
      return [
        {
          label: this.isOwner()
            ? 'Renommer le salon'
            : 'Renommer le salon (propriétaire uniquement)',
          disabled: !this.isOwner(),
          action: () => {
            this.openRenameChannelModal(target.channelId, target.channelName, target.categoryId);
          },
        },
        {
          label: this.isOwner()
            ? 'Supprimer le salon'
            : 'Supprimer le salon (propriétaire uniquement)',
          disabled: !this.isOwner(),
          variant: 'danger' as const,
          action: () => {
            this.openDeleteChannelModal(target.channelId, target.channelName);
          },
        },
      ];
    }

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

  openRenameCategoryModal(categoryId: number, categoryName: string): void {
    this.renameTarget.set({ kind: 'category', categoryId, categoryName });
    this.renameName = categoryName;
    this.isRenameModalOpen.set(true);
  }

  openRenameChannelModal(
    channelId: number,
    channelName: string,
    categoryId: number | null,
  ): void {
    this.renameTarget.set({ kind: 'channel', channelId, channelName, categoryId });
    this.renameName = channelName;
    this.isRenameModalOpen.set(true);
  }

  closeRenameModal(): void {
    this.isRenameModalOpen.set(false);
    this.renameTarget.set(null);
    this.renameName = '';
  }

  confirmRename(): void {
    const trimmed = this.renameName.trim();
    if (!trimmed) return;

    const target = this.renameTarget();
    const serverId = this.serverId();
    if (!target || !serverId) return;

    if (target.kind === 'category') {
      this.serverService
        .updateCategory(serverId, target.categoryId, { name: trimmed })
        .subscribe({
          next: () => {
            const categories = this.categories();
            const category = categories.find((c) => c.id === target.categoryId);
            if (category) {
              category.name = trimmed;
              this.categories.set([...categories]);
            }
            this.closeRenameModal();
          },
          error: (error) => {
            console.error('Error while renaming category', error);
          },
        });
      return;
    }

    this.serverService
      .updateChannel(serverId, target.channelId, {
        name: trimmed,
        categoryId: target.categoryId,
      })
      .subscribe({
        next: () => {
          const rootChannels = this.rootChannels();
          const rootChannel = rootChannels.find((c) => c.id === target.channelId);
          if (rootChannel) {
            rootChannel.name = trimmed;
            this.rootChannels.set([...rootChannels]);
          } else {
            const categories = this.categories();
            for (const category of categories) {
              const channel = category.channels.find((c) => c.id === target.channelId);
              if (channel) {
                channel.name = trimmed;
                this.categories.set([...categories]);
                break;
              }
            }
          }

          this.closeRenameModal();
        },
        error: (error) => {
          console.error('Error while renaming channel', error);
        },
      });
  }

  openDeleteCategoryModal(categoryId: number, categoryName: string): void {
    this.deleteTarget.set({ kind: 'category', categoryId, categoryName });
    this.isDeleteModalOpen.set(true);
  }

  openDeleteChannelModal(channelId: number, channelName: string): void {
    this.deleteTarget.set({ kind: 'channel', channelId, channelName });
    this.isDeleteModalOpen.set(true);
  }

  closeDeleteModal(): void {
    this.isDeleteModalOpen.set(false);
    this.deleteTarget.set(null);
  }

  confirmDelete(): void {
    const target = this.deleteTarget();
    if (!target) return;

    if (target.kind === 'category') {
      this.deleteCategory(target.categoryId);
      return;
    }

    this.deleteChannel(target.channelId);
  }

  private deleteCategory(categoryId: number): void {
    const serverId = this.serverId();
    if (!serverId) return;

    this.serverService.deleteCategory(serverId, categoryId).subscribe({
      next: () => {
        const categories = this.categories();
        const toDelete = categories.find((c) => c.id === categoryId);
        if (!toDelete) {
          this.categories.set(categories);
          this.closeDeleteModal();
          return;
        }

        const movedChannels = toDelete.channels.map((ch) => ({
          ...ch,
          categoryId: null,
        }));

        this.rootChannels.set([...this.rootChannels(), ...movedChannels]);
        this.categories.set(categories.filter((c) => c.id !== categoryId));
        this.closeDeleteModal();
      },
      error: (error) => {
        console.error('Error while deleting category', error);
      },
    });
  }

  private deleteChannel(channelId: number): void {
    const serverId = this.serverId();
    if (!serverId) return;

    this.serverService.deleteChannel(serverId, channelId).subscribe({
      next: () => {
        const rootChannels = this.rootChannels();
        const rootIndex = rootChannels.findIndex((c) => c.id === channelId);
        if (rootIndex >= 0) {
          this.rootChannels.set(rootChannels.filter((c) => c.id !== channelId));
        } else {
          const categories = this.categories();
          for (const category of categories) {
            const idx = category.channels.findIndex((c) => c.id === channelId);
            if (idx >= 0) {
              category.channels = category.channels.filter((c) => c.id !== channelId);
              this.categories.set([...categories]);
              break;
            }
          }
        }

        const current = this.currentChannelId();
        if (current === channelId) {
          const nextChannelId = this.getFirstAvailableChannelId();
          if (nextChannelId != null) {
            this.navigateToChannel(nextChannelId);
          } else {
            this.router.navigate(['/servers', serverId]);
          }
        }

        this.closeDeleteModal();
      },
      error: (error) => {
        console.error('Error while deleting channel', error);
      },
    });
  }

  private getFirstAvailableChannelId(): number | null {
    const root = this.rootChannels();
    if (root.length > 0) {
      return root[0].id;
    }

    for (const category of this.categories()) {
      if (category.channels.length > 0) {
        return category.channels[0].id;
      }
    }

    return null;
  }

  @HostListener('document:click')
  onDocumentClick() {
    if (this.isServerMenuOpen()) {
      this.isServerMenuOpen.set(false);
    }
  }
}
