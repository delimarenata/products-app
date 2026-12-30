export interface Product {
  id: number;
  name: string;
  description: string | null;
  category: string;
  price: number;
  stock: number;
}

export type ProductDraft = Omit<Product, 'id'>;
