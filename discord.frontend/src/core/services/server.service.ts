import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AuthService } from './auth.service';
import { Channel } from '../classes/channel.model';
import { ChannelCategory } from '../classes/server-category.model';
import { Chat } from '../classes/chat.model';
import { User } from '../classes/user.model';

@Injectable({
  providedIn: 'root',
})
export class ServerService {
  private readonly baseUrl = 'http://localhost:5000/api/servers';

  constructor(private http: HttpClient, private authService: AuthService) {}

  getChannels(serverId: string): Observable<Channel[]> {
    return this.http.get<Channel[]>(
      `${this.baseUrl}/${serverId}/channels`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getChannel(serverId: string, channelId: string): Observable<Channel> {
    return this.http.get<Channel>(
      `${this.baseUrl}/${serverId}/channels/${channelId}`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getCategories(serverId: string): Observable<ChannelCategory[]> {
    return this.http.get<ChannelCategory[]>(
      `${this.baseUrl}/${serverId}/categories`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getCategory(
    serverId: string,
    categoryId: string,
  ): Observable<ChannelCategory> {
    return this.http.get<ChannelCategory>(
      `${this.baseUrl}/${serverId}/categories/${categoryId}`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  createCategory(serverId: string, name: string): Observable<ChannelCategory> {
    return this.http.post<ChannelCategory>(
      `${this.baseUrl}/${serverId}/categories`,
      { name },
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  createChannel(
    serverId: string,
    payload: { name: string; categoryId?: number | null },
  ): Observable<Channel> {
    return this.http.post<Channel>(
      `${this.baseUrl}/${serverId}/channels`,
      payload,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getChats(serverId: string, channelId: string): Observable<Chat[]> {
    return this.http.get<Chat[]>(
      `${this.baseUrl}/${serverId}/channels/${channelId}/chats`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  createChat(
    serverId: string,
    channelId: string,
    payload: { content: string },
  ): Observable<Chat> {
    return this.http.post<Chat>(
      `${this.baseUrl}/${serverId}/channels/${channelId}/chats`,
      payload,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(
      'http://localhost:5000/api/users',
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  getServerUsers(serverId: string): Observable<User[]> {
    return this.http.get<User[]>(
      `${this.baseUrl}/${serverId}/users`,
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }

  addUserToServer(serverId: string, targetUserId: number): Observable<void> {
    return this.http.post<void>(
      `${this.baseUrl}/${serverId}/users/${targetUserId}`,
      {},
      {
        headers: {
          Authorization: `Bearer ${this.authService.getAccessToken()}`,
        },
      },
    );
  }
}

