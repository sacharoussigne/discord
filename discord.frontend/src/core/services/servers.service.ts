import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Server } from '../classes/server.model';

import { environment } from '../../environments/environment';



@Injectable({
  providedIn: 'root',
})
export class ServersService {
  private readonly baseUrl = environment.apiBaseUrl;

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
}
