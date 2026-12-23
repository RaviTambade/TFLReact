import type { Product } from "../Entities/Product";

const STORAGE_KEY = "products";

type StoredProduct = Product & { id: number };

class ProductServiceLocalStorage {

  //CRUD Operations

  init(): void {
    
    if (this.getProducts().length > 0) return;

    const products: StoredProduct[] = [
      { id: 1, name: "Jasmine", quantity: 10, price: 2.5 },
      { id: 2, name: "Orchid", quantity: 15, price: 1.75 },
      { id: 3, name: "Lotus", quantity: 8, price: 3 },
      { id: 4, name: "Lily", quantity: 20, price: 1.25 },
    ];

    this.saveProducts(products);
  }

  private getProducts(): StoredProduct[] {
    const products = localStorage.getItem(STORAGE_KEY);
    return products ? JSON.parse(products) as StoredProduct[] : [];
  }

  private saveProducts(products: StoredProduct[]): void {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(products));
  }

  insertProduct(product: Product): StoredProduct {
    const products = this.getProducts();
    
    const id = products.reduce((maxId, item) => Math.max(maxId, item.id), 0) + 1;
    const newProduct = { ...product, id };

    this.saveProducts([...products, newProduct]);
    return newProduct;
  }

  updateProduct(id: number, product: Product): StoredProduct | undefined {
    const products = this.getProducts();
    const index = products.findIndex((item) => item.id === id);

    if (index === -1) return undefined;

    const updatedProduct = { ...product, id };
    products[index] = updatedProduct;
    this.saveProducts(products);
    return updatedProduct;
  }

  removeProduct(id: number): boolean {
    const products = this.getProducts();
    const remainingProducts = products.filter((item) => item.id !== id);

    if (remainingProducts.length === products.length) return false;

    this.saveProducts(remainingProducts);
    return true;
  }

  getAllProducts(): StoredProduct[] {
    return this.getProducts();
  }

  getProductById(id: number): StoredProduct | undefined {
    return this.getProducts().find((item) => item.id === id);
  }
}

export default new ProductServiceLocalStorage();