import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient);
  private api = 'https://localhost:7225/api/Orders';

  checkout(data: any) {
    return this.http.post<any>(`${this.api}/checkout`, data);
  }

  getOrders() {
    return this.http.get<any[]>(this.api);
  }

  getOrder(id: number) {
    return this.http.get<any>(`${this.api}/${id}`);
  }

  cancelOrder(id: number) {
    return this.http.put(`${this.api}/${id}/cancel`, {});
  }
}
