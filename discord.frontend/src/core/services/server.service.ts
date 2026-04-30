import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, Subject, tap } from 'rxjs';
import { Channel } from '../classes/channel.model';
import { ChannelCategory } from '../classes/server-category.model';
import { Chat } from '../classes/chat.model';
import { User } from '../classes/user.model';

import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root',
})
export class ServerService {
  private readonly baseUrl = `${environment.apiBaseUrl}/api/servers`;

  private readonly channelRenamedSubject = new Subject<{
    serverId: string;
    channelId: number;
    name: string;
  }>();
  readonly channelRenamed$ = this.channelRenamedSubject.asObservable();

  constructor(private http: HttpClient) {}

  getChannels(serverId: string): Observable<Channel[]> {
    return this.http.get<Channel[]>(`${this.baseUrl}/${serverId}/channels`);
  }

  getChannel(serverId: string, channelId: string): Observable<Channel> {
    return this.http.get<Channel>(
      `${this.baseUrl}/${serverId}/channels/${channelId}`,
    );
  }

  getCategories(serverId: string): Observable<ChannelCategory[]> {
    return this.http.get<ChannelCategory[]>(
      `${this.baseUrl}/${serverId}/categories`,
    );
  }

  getCategory(
    serverId: string,
    categoryId: string,
  ): Observable<ChannelCategory> {
    return this.http.get<ChannelCategory>(
      `${this.baseUrl}/${serverId}/categories/${categoryId}`,
    );
  }

  createCategory(serverId: string, name: string): Observable<ChannelCategory> {
    return this.http.post<ChannelCategory>(
      `${this.baseUrl}/${serverId}/categories`,
      { name },
    );
  }

  createChannel(
    serverId: string,
    payload: { name: string; categoryId?: number | null },
  ): Observable<Channel> {
    return this.http.post<Channel>(
      `${this.baseUrl}/${serverId}/channels`,
      payload,
    );
  }

  updateCategory(
    serverId: string,
    categoryId: number,
    payload: { name: string },
  ): Observable<ChannelCategory> {
    return this.http.put<ChannelCategory>(
      `${this.baseUrl}/${serverId}/categories/${categoryId}`,
      payload,
    );
  }

  updateChannel(
    serverId: string,
    channelId: number,
    payload: { name: string; categoryId: number | null },
  ): Observable<Channel> {
    return this.http
      .put<Channel>(`${this.baseUrl}/${serverId}/channels/${channelId}`, payload)
      .pipe(
        tap({
          next: (updated) => {
            this.channelRenamedSubject.next({
              serverId,
              channelId: updated.id,
              name: updated.name,
            });
          },
        }),
      );
  }

  deleteCategory(serverId: string, categoryId: number): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${serverId}/categories/${categoryId}`,
    );
  }

  deleteChannel(serverId: string, channelId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${serverId}/channels/${channelId}`);
  }

  getChats(serverId: string, channelId: string): Observable<Chat[]> {
    return this.http.get<Chat[]>(
      `${this.baseUrl}/${serverId}/channels/${channelId}/chats`,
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
    );
  }

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(
      `${environment.apiBaseUrl}/api/users`,
    );
  }

  getServerUsers(serverId: string): Observable<User[]> {
    return this.http.get<User[]>(
      `${this.baseUrl}/${serverId}/users`,
    );
  }

  addUserToServer(serverId: string, targetUserId: number): Observable<void> {
    return this.http.post<void>(
      `${this.baseUrl}/${serverId}/users/${targetUserId}`,
      {},
    );
  }
}

