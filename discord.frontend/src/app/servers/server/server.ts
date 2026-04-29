import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-server',
  imports: [],
  templateUrl: './server.html',
  styleUrl: './server.scss',
})
export class Server {
  @Input() serverName: string;
  @Input() imgSource: string;
}
