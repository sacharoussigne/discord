import { Component } from '@angular/core';
import { Servers } from '../servers/servers';
import { ActivatedRoute, RouterOutlet } from '@angular/router';
import { TitleBar } from '../title-bar/title-bar';
import { Channels } from '../channels/channels';
import { Conversations } from '../conversations/conversations';

@Component({
  selector: 'app-main-page',
  imports: [Servers, TitleBar, Channels, Conversations, RouterOutlet],
  templateUrl: './main-page.html',
  styleUrl: './main-page.scss',
})
export class MainPage {
  hasServerSelected = false;

  constructor(private route: ActivatedRoute) {
    this.route.paramMap.subscribe((params) => {
      this.hasServerSelected = params.has('id');
    });
  }
}
