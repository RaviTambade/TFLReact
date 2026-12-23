import type { Product } from "../Entities/Product";

type ApiProduct = Product & { id: number };

const API_BASE_URL = "http://localhost:5124/products";

class ProductsServiceAPI {

  async getAllProducts(): Promise<ApiProduct[]> {

    const response = await fetch(API_BASE_URL);
    if (!response.ok) {
      throw new Error(`Failed to fetch products: ${response.status}`);
    }
    return response.json() as Promise<ApiProduct[]>;
  }

  async getProductById(id: number): Promise<ApiProduct> {
    const response = await fetch(`${API_BASE_URL}/${id}`);
    if (!response.ok) {
      throw new Error(`Failed to fetch product ${id}: ${response.status}`);
    }
    return response.json() as Promise<ApiProduct>;
  }

  async createProduct(product: Product): Promise<ApiProduct> {

    const response = await fetch(API_BASE_URL, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(product),
    });
    if (!response.ok) {
      throw new Error(`Failed to create product: ${response.status}`);
    }
    return response.json() as Promise<ApiProduct>;
  }

  async updateProduct(id: number, product: Product): Promise<ApiProduct> {

    const response = await fetch(`${API_BASE_URL}/${id}`, {
      method: "PUT",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(product),
    });
    if (!response.ok) {
      throw new Error(`Failed to update product ${id}: ${response.status}`);
    }
    
    return response.json() as Promise<ApiProduct>;
  }

  async deleteProduct(id: number): Promise<void> {
    const response = await fetch(`${API_BASE_URL}/${id}`, {
      method: "DELETE",
    });
    if (!response.ok) {
      throw new Error(`Failed to delete product ${id}: ${response.status}`);
    }
  }
}

export default new ProductsServiceAPI();