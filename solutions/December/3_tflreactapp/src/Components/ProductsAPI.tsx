import { useEffect, useState } from "react";
import type { Product } from "../Entities/Product";
import ProductsServiceAPI from "../Services/ProductsServiceAPI";

type ApiProduct = Product & { id: number };

export default function ProductsAPI() {
  const [products, setProducts] = useState<ApiProduct[]>([]);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchProducts = async () => {
      try {
        setProducts(await ProductsServiceAPI.getAllProducts());
      } catch {
        setError("Failed to fetch products");
      }
    };

    void fetchProducts();
  }, []);

  if (error) return <p>{error}</p>;

  return (
    <>
      <h1>Products</h1>
      <ul>
        {products.map((product) => (
          <li key={product.id}>
            {product.name} {product.price} {product.quantity}
          </li>
        ))}
      </ul>
    </>
  );
}
