import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [],
  templateUrl: './header.html',
  styleUrl: './header.css'
})
export class Header {

  @Input() storeName = '';

  @Output() headerClicked = new EventEmitter<string>();

  sendMessage() {
    this.headerClicked.emit('Message received from Header!');
  }
}