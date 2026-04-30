import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Subject, tap } from 'rxjs';
import { Server } from '../classes/server.model';

import { environment } from '../../environments/environment';



@Injectable({
  providedIn: 'root',
})
export class ServersService {
  private readonly baseUrl = environment.apiBaseUrl;

  private readonly serverUpdatedSubject = new Subject<Server>();
  readonly serverUpdated$ = this.serverUpdatedSubject.asObservable();

  private readonly serverDeletedSubject = new Subject<number>();
  readonly serverDeleted$ = this.serverDeletedSubject.asObservable();

  constructor(private http: HttpClient) {}

  getServers() {
    return this.http.get<Server[]>(`${this.baseUrl}/api/servers`);
  }

  createServer(name: string) {
    return this.http.post<Server>(`${this.baseUrl}/api/servers`, { name });
  }

  getServer(id: string) {
    return this.http.get<Server>(`${this.baseUrl}/api/servers/${id}`);
  }

  updateServer(id: string, payload: { name: string }) {
    return this.http
      .put<Server>(`${this.baseUrl}/api/servers/${id}`, payload)
      .pipe(
        tap({
          next: (updated) => {
            this.serverUpdatedSubject.next(updated);
          },
        }),
      );
  }

  deleteServer(id: string) {
    const numericId = Number(id);
    return this.http.delete<void>(`${this.baseUrl}/api/servers/${id}`).pipe(
      tap({
        next: () => {
          if (!Number.isNaN(numericId)) {
            this.serverDeletedSubject.next(numericId);
          }
        },
      }),
    );
  }

  uploadServerImage(id: string, file: File) {
    const formData = new FormData();
    formData.append('file', file);

    return this.http
      .post<Server>(`${this.baseUrl}/api/servers/${id}/image`, formData)
      .pipe(
        tap({
          next: (updated) => {
            this.serverUpdatedSubject.next(updated);
          },
        }),
      );
  }
}
