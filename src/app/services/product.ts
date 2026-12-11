import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';

export interface Product {
  productId: number;
  productName: string;
  description: string;
  price: number;
  stock: number;
  categoryId: number;
}

export interface ProductSearchResult {
  products: Product[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class ProductService {
  private apiUrl = 'https://localhost:7225/api/Products';

  constructor(private http: HttpClient) {}

  search(keyword = '', categoryId?: number, sortBy = 'name',
         descending = false, pageNumber = 1): Observable<ProductSearchResult> {
    let params = new HttpParams()
      .set('keyword', keyword)
      .set('sortBy', sortBy)
      .set('descending', descending)
      .set('pageNumber', pageNumber)
      .set('pageSize', 10);

    if (categoryId) params = params.set('categoryId', categoryId);

    return this.http.get<ProductSearchResult>(`${this.apiUrl}/search`, { params });
  }
}
