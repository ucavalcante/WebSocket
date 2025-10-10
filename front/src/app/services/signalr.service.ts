import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({ providedIn: 'root' })
export class SignalrService {
  private hubConnection?: signalR.HubConnection;
  private _messages: Array<{ from: string; text: string; timestamp: string }> = [];
  private listeners: Array<(m: Array<{ from: string; text: string; timestamp: string }>) => void> = [];

  start(url: string) {
    if (this.hubConnection) return this.hubConnection.start();

    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(url)
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveMessage', (from: string, text: string, timestamp: string) => {
      this._messages.push({ from, text, timestamp });
      this.listeners.forEach(l => l(this._messages));
    });

    return this.hubConnection.start();
  }

  sendMessage(user: string, text: string) {
    return this.hubConnection?.invoke('SendMessage', user, text);
  }

  stop() {
    return this.hubConnection?.stop();
  }

  getMessages() {
    return this._messages;
  }

  subscribe(listener: (m: Array<{ from: string; text: string; timestamp: string }>) => void) {
    this.listeners.push(listener);
    // send current
    listener(this._messages);
    return () => {
      this.listeners = this.listeners.filter(l => l !== listener);
    };
  }
}
