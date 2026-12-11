import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ProductService, Product } from '../../services/product';
import { CartService } from '../../services/cart';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-product-catalogue',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './product-catalogue.html'
})
export class ProductCatalogue implements OnInit {
  products: Product[] = [];
  keyword = '';
  sortBy = 'name';
  descending = false;
  pageNumber = 1;
  totalCount = 0;
  message = '';

  constructor(
    private productService: ProductService,
    private cartService: CartService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.productService.search(
      this.keyword, undefined, this.sortBy,
      this.descending, this.pageNumber
    ).subscribe({
      next: result => {
        this.products = result.products;
        this.totalCount = result.totalCount;
      },
      error: () => this.message = 'Unable to load products.'
    });
  }

  addToCart(product: Product): void {
    this.cartService.addItem(product.productId, 1).subscribe({
      next: () => this.message = `${product.productName} added to cart.`,
      error: () => this.message = 'Unable to add product. Check stock and login.'
    });
  }

  nextPage(): void {
    if (this.pageNumber * 10 < this.totalCount) {
      this.pageNumber++;
      this.loadProducts();
    }
  }

  previousPage(): void {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.loadProducts();
    }
  }
}

