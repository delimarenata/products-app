import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { API_URL } from '../../../core/api-url';
import { Product, ProductDraft } from './product.model';

@Injectable({ providedIn: 'root' })
export class ProductApi {
  private readonly http = inject(HttpClient);
  readonly url = `${inject(API_URL)}/products`;

  searchUrl = (name: string) => `${this.url}/search?name=${encodeURIComponent(name)}`;
  stockLevelUrl = (min: number, max: number) => `${this.url}/stock-level?min=${min}&max=${max}`;

  get = (id: number) => this.http.get<Product>(`${this.url}/${id}`);
  create = (draft: ProductDraft) => this.http.post<Product>(this.url, draft);
  update = (id: number, { stock, ...changes }: ProductDraft) =>
    this.http.put<void>(`${this.url}/${id}`, changes);
  delete = (id: number) => this.http.delete<void>(`${this.url}/${id}`);
  addStock = (id: number, quantity: number) =>
    this.http.post<Product>(`${this.url}/${id}/add-to-stock/${quantity}`, null);
  decrementStock = (id: number, quantity: number) =>
    this.http.post<Product>(`${this.url}/${id}/decrement-stock/${quantity}`, null);
}
