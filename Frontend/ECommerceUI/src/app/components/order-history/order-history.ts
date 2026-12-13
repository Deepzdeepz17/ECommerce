import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-order-history',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-history.html'
})
export class OrderHistory implements OnInit {
  private ordersService = inject(OrderService);
  orders: any[] = [];
  error = '';

  ngOnInit() {
    this.ordersService.getOrders().subscribe({
      next: data => this.orders = data,
      error: () => this.error = 'Could not load order history.'
    });
  }
}
