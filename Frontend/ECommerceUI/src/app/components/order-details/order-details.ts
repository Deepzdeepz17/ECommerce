import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router } from '@angular/router';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './order-details.html'
})
export class OrderDetails implements OnInit {
  private route = inject(ActivatedRoute);
  private service = inject(OrderService);
  private router = inject(Router);

  order: any = null;
  error = '';
  message = '';

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.service.getOrder(id).subscribe({
      next: data => this.order = data,
      error: () => this.error = 'Could not load order details.'
    });
  }

  cancelOrder() {
    if (!this.order) return;
    this.service.cancelOrder(this.order.orderId).subscribe({
      next: () => {
        this.message = 'Order cancelled successfully.';
        this.order.orderStatus = 'Cancelled';
      },
      error: err => this.error = err.error?.message || 'Order cancellation failed.'
    });
  }

  goToOrders() {
    this.router.navigate(['/orders']);
  }
}
