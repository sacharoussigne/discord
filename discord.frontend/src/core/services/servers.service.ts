import { Injectable, signal } from '@angular/core';
import { User } from '../classes/user.model';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { tap } from 'rxjs';
import { Server } from '../classes/server.model';
import { AuthService } from './auth.service';



@Injectable({
  providedIn: 'root',
})
export class ServersService {
  constructor(private http: HttpClient, private authService: AuthService) { }

  getServers() {
    return this.http.get<Server[]>('http://localhost:5000/api/servers', {
      headers: {
        'Authorization': `Bearer ${this.authService.getAccessToken()}`
      }
    })
  }

  createServer(name: string) {
    return this.http.post<Server>('http://localhost:5000/api/servers', { name }, {
      headers: {
        'Authorization': `Bearer ${this.authService.getAccessToken()}`
      }
    })
  }

  getServer(id: string) {
    return this.http.get<Server>(`http://localhost:5000/api/servers/${id}`, {
      headers: {
        'Authorization': `Bearer ${this.authService.getAccessToken()}`
      }
    });
  }
}
