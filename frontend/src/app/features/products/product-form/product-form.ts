import { Component, effect, inject, input, output } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Product, ProductDraft } from '../data/product.model';

@Component({
  selector: 'app-product-form',
  imports: [ReactiveFormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.scss',
})
export class ProductForm {
  readonly product = input<Product | null>(null);
  readonly saved = output<ProductDraft>();
  readonly cancelled = output<void>();

  private readonly fb = inject(NonNullableFormBuilder);
  private readonly notBlank = Validators.pattern(/.*\S.*/);
  readonly form = this.fb.group({
    name: ['', [Validators.required, this.notBlank, Validators.maxLength(100)]],
    category: ['', [Validators.required, this.notBlank, Validators.maxLength(50)]],
    description: ['', Validators.maxLength(500)],
    price: [1, [Validators.required, Validators.min(0.01), Validators.max(1_000_000)]],
    stock: [0, [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]],
  });

  constructor() {
    effect(() => {
      const product = this.product();
      this.form.reset(product ? { ...product, description: product.description ?? '' } : {});
    });
  }

  submit(): void {
    if (this.form.valid) this.saved.emit(this.form.getRawValue());
    else this.form.markAllAsTouched();
  }
}
