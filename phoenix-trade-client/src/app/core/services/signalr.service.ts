import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { environment } from '../../../environments/environment';
import { Subject, Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SignalRService {
  private hubConnection?: signalR.HubConnection;
  private connectionEstablished = new Subject<boolean>();
  public connectionEstablished$ = this.connectionEstablished.asObservable();

  constructor() { }

  public startConnection(): void {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(environment.signalRUrl + '/market')
      .withAutomaticReconnect()
      .build();

    this.hubConnection
      .start()
      .then(() => {
        console.log('SignalR connection started');
        this.connectionEstablished.next(true);
      })
      .catch(err => console.error('Error starting SignalR connection: ' + err));
  }

  public stopConnection(): void {
    if (this.hubConnection) {
      this.hubConnection.stop()
        .then(() => console.log('SignalR connection stopped'))
        .catch(err => console.error('Error stopping SignalR connection: ' + err));
    }
  }

  public subscribeToInstrument(symbol: string): void {
    if (this.hubConnection && this.hubConnection.state === signalR.HubConnectionState.Connected) {
      this.hubConnection.invoke('SubscribeInstrument', symbol);
    }
  }

  public onQuoteUpdate(callback: (quote: any) => void): void {
    if (this.hubConnection) {
      this.hubConnection.on('QuoteUpdate', callback);
    }
  }

  public offQuoteUpdate(): void {
    if (this.hubConnection) {
      this.hubConnection.off('QuoteUpdate');
    }
  }
}

