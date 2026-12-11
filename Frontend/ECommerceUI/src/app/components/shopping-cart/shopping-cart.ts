import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CartService, Cart } from '../../services/cart';

@Component({
  selector: 'app-shopping-cart',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './shopping-cart.html'
})
export class ShoppingCart implements OnInit {
  cart: Cart | null = null;
  error = '';

  constructor(private cartService: CartService) {}

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.cartService.getCart().subscribe({
      next: cart => this.cart = cart,
      error: () => this.error = 'Unable to load cart.'
    });
  }

  updateQuantity(itemId: number, quantity: number): void {
    if (quantity < 1) return;
    this.cartService.updateItem(itemId, quantity).subscribe({
      next: cart => this.cart = cart,
      error: () => this.error = 'Unable to update quantity.'
    });
  }

  removeItem(itemId: number): void {
    this.cartService.removeItem(itemId).subscribe({
      next: () => this.loadCart(),
      error: () => this.error = 'Unable to remove item.'
    });
  }
}
