import { Component, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Header } from "./header/header";
import { TransactionQueryService } from './shared/services/transaction-query.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, Header],
  templateUrl: './app.html',
  styleUrl: './app.css',
  providers: [TransactionQueryService]
})
export class App implements OnInit {
  protected readonly title = signal('web-2c2p');

  constructor(private txnService: TransactionQueryService) {}

  ngOnInit(): void {
      this.txnService.loadConfigs();
  }
}
