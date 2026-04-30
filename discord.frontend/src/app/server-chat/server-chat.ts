import { CommonModule } from '@angular/common';
import { Component, DestroyRef, OnInit, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { Icon } from '../components/icon/icon';
import { Channel } from '../../core/classes/channel.model';
import { ServerService } from '../../core/services/server.service';
import { Chat } from '../../core/classes/chat.model';
import { User } from '../../core/classes/user.model';

interface Message {
  id: number;
  author: {
    id: string;
    username: string;
    avatar: string;
    bot?: boolean;
  };
  content: string;
  timestamp: Date;
  edited?: boolean;
}

@Component({
  selector: 'app-server-chat',
  standalone: true,
  imports: [CommonModule, FormsModule, Icon],
  templateUrl: './server-chat.html',
  styleUrl: './server-chat.scss',
})
export class ServerChat implements OnInit {
  private readonly destroyRef = inject(DestroyRef);

  channelId = signal<string | null>(null);
  serverId = signal<string | null>(null);
  channel = signal<Channel | null>(null);
  channelName = signal<string>('général');
  messages = signal<Message[]>([]);
  messageInput = '';
  isLoading = signal<boolean>(true);

  showMembers = signal<boolean>(false);
  members = signal<User[]>([]);
  isLoadingMembers = signal<boolean>(false);

  constructor(
    private route: ActivatedRoute,
    private serverService: ServerService,
  ) {}

  ngOnInit() {
    this.route.parent?.paramMap.subscribe((parentParams) => {
      const serverId = parentParams.get('id');
      
      if (serverId) {
        this.serverId.set(serverId);
        
        this.route.paramMap.subscribe((params) => {
          const channelId = params.get('channelId');
          this.channelId.set(channelId);

          if (channelId) {
            this.loadChannel(serverId, channelId);
            this.loadMessages(serverId, channelId);
          }
        });
      }
    });

    this.serverService.channelRenamed$
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe(({ serverId, channelId, name }) => {
        if (this.serverId() !== serverId) return;
        if (this.channelId() !== String(channelId)) return;
        this.channelName.set(name);
      });
  }

  toggleMembers(): void {
    const newValue = !this.showMembers();
    this.showMembers.set(newValue);

    if (newValue) {
      const serverId = this.serverId();
      if (!serverId) return;

      this.isLoadingMembers.set(true);
      this.serverService.getServerUsers(serverId).subscribe({
        next: (users) => {
          this.members.set(users);
        },
        error: (error) => {
          console.error('Error loading server members:', error);
        },
        complete: () => {
          this.isLoadingMembers.set(false);
        },
      });
    }
  }

  private loadChannel(serverId: string, channelId: string): void {
    this.isLoading.set(true);
    this.serverService.getChannel(serverId, channelId).subscribe({
      next: (channel: Channel) => {
        this.channel.set(channel);
        this.channelName.set(channel.name);
      },
      error: (error) => {
        console.error('Error loading channel:', error);
      },
      complete: () => {
        this.isLoading.set(false);
      },
    });
  }

  private loadMessages(serverId: string, channelId: string): void {
    this.isLoading.set(true);
    this.serverService.getChats(serverId, channelId).subscribe({
      next: (chats: Chat[]) => {
        const mappedMessages = chats.map((chat) => this.mapChatToMessage(chat));
        this.messages.set(mappedMessages);
      },
      error: (error) => {
        console.error('Error loading messages:', error);
      },
      complete: () => {
        this.isLoading.set(false);
      },
    });
  }

  sendMessage(): void {
    const content = this.messageInput.trim();
    if (!content) return;

    const serverId = this.serverId();
    const channelId = this.channelId();
    if (!serverId || !channelId) return;

    this.serverService
      .createChat(serverId, channelId, { content })
      .subscribe({
        next: (chat: Chat) => {
          const newMessage = this.mapChatToMessage(chat);
          this.messages.set([...this.messages(), newMessage]);
          this.messageInput = '';
        },
        error: (error) => {
          console.error('Error sending message:', error);
        },
      });
  }

  private mapChatToMessage(chat: Chat): Message {
    const username = chat.senderUsername ?? 'Unknown';
    const authorId = chat.senderUsername ?? 'unknown';

    return {
      id: chat.id,
      author: {
        id: authorId,
        username,
        avatar: `https://api.dicebear.com/7.x/avataaars/svg?seed=${encodeURIComponent(username)}`,
      },
      content: chat.content,
      timestamp: new Date(chat.createdAt),
      edited: chat.edited,
    };
  }

  formatTime(date: Date): string {
    const hours = date.getHours().toString().padStart(2, '0');
    const minutes = date.getMinutes().toString().padStart(2, '0');
    return `${hours}:${minutes}`;
  }

  formatDate(date: Date): string {
    const today = new Date();
    const yesterday = new Date(today);
    yesterday.setDate(yesterday.getDate() - 1);

    if (date.toDateString() === today.toDateString()) {
      return "Aujourd'hui";
    } else if (date.toDateString() === yesterday.toDateString()) {
      return 'Hier';
    } else {
      return date.toLocaleDateString('fr-FR', {
        day: 'numeric',
        month: 'long',
        year: 'numeric',
      });
    }
  }

  shouldShowDateSeparator(index: number): boolean {
    if (index === 0) return true;
    const currentMessage = this.messages()[index];
    const previousMessage = this.messages()[index - 1];
    return (
      currentMessage.timestamp.toDateString() !==
      previousMessage.timestamp.toDateString()
    );
  }

  shouldShowAuthorHeader(index: number): boolean {
    if (index === 0) return true;
    const currentMessage = this.messages()[index];
    const previousMessage = this.messages()[index - 1];
    const timeDiff =
      currentMessage.timestamp.getTime() -
      previousMessage.timestamp.getTime();
    return (
      currentMessage.author.id !== previousMessage.author.id ||
      timeDiff > 600000
    );
  }
}
