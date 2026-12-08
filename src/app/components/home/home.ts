
import { Component, OnInit, OnDestroy } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Header } from '../header/header';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [FormsModule, Header],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home implements OnInit, OnDestroy {

  storeName = 'E-Commerce Store';
  welcomeMessage = 'Welcome to online shopping!';
  productName = 'Laptop';
  price = 50000;
  imageUrl = 'https://placehold.co/200x150';

  message = '';
  productSearch = '';
  headerMessage = '';

  ngOnInit() {
    console.log('Home component initialized');
  }

  ngOnDestroy() {
    console.log('Home component destroyed');
  }

  showMessage() {
    this.message = 'Welcome to our E-Commerce Store!';
  }

  receiveMessage(message: string) {
    this.headerMessage = message;
  }
}
