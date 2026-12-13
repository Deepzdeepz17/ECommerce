import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CartService } from '../../services/cart';
import { OrderService } from '../../services/order';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  templateUrl: './checkout.html'
})
export class Checkout implements OnInit {
  private fb = inject(FormBuilder);
  private cartService = inject(CartService);
  private orderService = inject(OrderService);
  private router = inject(Router);

  cart: any = null;
  loading = false;
  error = '';

  form = this.fb.group({
    deliveryAddress: ['', [Validators.required, Validators.minLength(10), Validators.maxLength(500)]],
    paymentMethod: ['UPI', Validators.required]
  });

  ngOnInit() {
    this.cartService.getCart().subscribe({
      next: data => this.cart = data,
      error: () => this.error = 'Could not load your cart.'
    });
  }

  get items(): any[] {
    return this.cart?.items ?? this.cart?.Items ?? [];
  }

  get total(): number {
    return this.items.reduce((sum, item) =>
      sum + (item.product?.price ?? item.product?.Price ?? item.unitPrice ?? item.UnitPrice ?? 0)
      * (item.quantity ?? item.Quantity ?? 0), 0);
  }

  placeOrder() {
    this.error = '';
    this.form.markAllAsTouched();

    if (this.form.invalid) return;
    if (!this.items.length) {
      this.error = 'Your cart is empty.';
      return;
    }

    this.loading = true;
    this.orderService.checkout(this.form.getRawValue()).subscribe({
      next: (order: any) => {
        const id = order.orderId ?? order.OrderId;
        this.router.navigate(['/orders', id]);
      },
      error: err => {
        this.error = err.error?.message || 'Checkout failed. Please check stock and try again.';
        this.loading = false;
      }
    });
  }
}
