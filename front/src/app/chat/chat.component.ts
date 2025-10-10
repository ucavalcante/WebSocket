import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { SignalrService } from '../services/signalr.service';
import { environment } from '../../environments/environment';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat.component.html',
})
export class ChatComponent {
  private signalr = inject(SignalrService);
  messages = this.signalr.getMessages();
  newMsg = '';
  user = 'me';

  constructor() {
    this.signalr.subscribe(m => (this.messages = m));
    // start using environment configuration
    this.signalr.start(environment.hubUrl).catch(() => {
      // ignore for now
    });
  }

  send() {
    if (!this.newMsg) return;
    this.signalr.sendMessage(this.user, this.newMsg);
    this.newMsg = '';
  }
}
