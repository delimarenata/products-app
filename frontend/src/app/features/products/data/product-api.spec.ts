import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { ProductApi } from './product-api';

describe('ProductApi', () => {
  beforeEach(() =>
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    }),
  );

  it('does not send stock when updating', () => {
    const api = TestBed.inject(ProductApi);
    api.update(100001, { name: 'A', description: null, category: 'B', price: 1, stock: 9 }).subscribe();

    const request = TestBed.inject(HttpTestingController).expectOne(`${api.url}/100001`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).not.toHaveProperty('stock');
  });
});
