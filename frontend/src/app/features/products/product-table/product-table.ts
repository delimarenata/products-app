import { CurrencyPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { Product } from '../data/product.model';

@Component({
  selector: 'app-product-table',
  imports: [CurrencyPipe],
  templateUrl: './product-table.html',
  styleUrl: './product-table.scss',
})
export class ProductTable {
  readonly products = input.required<Product[]>();
  readonly edit = output<Product>();
  readonly remove = output<Product>();
  readonly stockChange = output<{ id: number; delta: number }>();

  move(id: number, field: HTMLInputElement, sign: 1 | -1): void {
    const quantity = field.valueAsNumber;
    if (Number.isInteger(quantity) && quantity > 0) {
      this.stockChange.emit({ id, delta: sign * quantity });
    }
  }
}
