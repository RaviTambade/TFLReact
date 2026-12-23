import { useEffect, useState } from "react";
import ProductServiceFetch  from "../Services/ProductServiceLST";

const List=()=>{

    const [products, setProducts] = useState([]);
    const [error, setError] = useState(null);

    //React Hook function

    useEffect(()=>{

        const fetchProducts = async () => {
            try {
                ProductServiceFetch.init();
                const data = await ProductServiceFetch.getAllProducts();
                setProducts(data);
            } 
            catch (err) {
                setError('Failed to fetch products');
            }
        };
        fetchProducts();
    },[]);

    if (error) return <p>{error}</p>;

    return(
        <>
             <h1>Todays Fresh Flowers</h1>
        <ul>
            {
                products.map(product => (
                <li key={product.id}>{product.name} {product.price} {product.quantity}</li>
            ))}
        </ul>
        </>
    );
}

export default List;