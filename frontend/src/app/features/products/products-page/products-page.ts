import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { ProductApi } from '../data/product-api';
import { Product, ProductDraft } from '../data/product.model';
import { ProductForm } from '../product-form/product-form';
import { ProductTable } from '../product-table/product-table';

@Component({
  selector: 'app-products-page',
  imports: [ProductTable, ProductForm],
  templateUrl: './products-page.html',
  styleUrl: './products-page.scss',
})
export class ProductsPage {
  private readonly api = inject(ProductApi);
  private readonly listUrl = signal(this.api.url);

  readonly products = httpResource<Product[]>(() => this.listUrl());
  readonly formOpen = signal(false);
  readonly editing = signal<Product | null>(null);
  readonly error = signal('');

  search(name: string): void {
    this.error.set('');
    this.listUrl.set(name.trim() ? this.api.searchUrl(name.trim()) : this.api.url);
  }

  filterByStock(min: number, max: number): void {
    if (!(Number.isInteger(min) && Number.isInteger(max) && min >= 0 && min <= max)) {
      this.error.set('Enter a minimum and a maximum, with 0 ≤ minimum ≤ maximum.');
      return;
    }
    this.error.set('');
    this.listUrl.set(this.api.stockLevelUrl(min, max));
  }

  openNew(): void {
    this.editing.set(null);
    this.formOpen.set(true);
  }

  // Loads the latest version before editing.
  openEdit(id: number): void {
    this.run(this.api.get(id), (product) => {
      this.editing.set(product);
      this.formOpen.set(true);
    }, false);
  }

  save(draft: ProductDraft): void {
    const current = this.editing();
    const request: Observable<unknown> = current
      ? this.api.update(current.id, draft)
      : this.api.create(draft);
    this.run(request, () => this.formOpen.set(false));
  }

  remove(product: Product): void {
    if (confirm(`Delete ${product.name}?`)) this.run(this.api.delete(product.id));
  }

  changeStock(id: number, delta: number): void {
    this.run(delta > 0 ? this.api.addStock(id, delta) : this.api.decrementStock(id, -delta));
  }

  private run<T>(request: Observable<T>, done?: (value: T) => void, reload = true): void {
    this.error.set('');
    request.subscribe({
      next: (value) => {
        done?.(value);
        if (reload) this.products.reload();
      },
      error: (response: HttpErrorResponse) => {
        this.error.set(response.error?.title ?? 'The request failed. Check that the API is running.');
        this.products.reload();
      },
    });
  }
}
