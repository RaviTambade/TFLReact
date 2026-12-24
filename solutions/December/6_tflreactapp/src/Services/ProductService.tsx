class ProductsService {

    getAllProducts(): Promise<[]>{
        return fetch("http://localhost:5124/products")
            .then(response => {
                return response.json();
            });
    }

    insertProduct():boolean{
        
        const product = {
        name: "Laptop",
        price: 55000
    };

    let payload= {
        method: "POST",
        headers: {"Content-Type": "application/json"},
        body: JSON.stringify(product)
    };

    fetch("http://localhost:5124/products",payload)
    .then(response => response.json())
    .then(data => console.log("Product Added:", data))
    .catch(error => console.error(error));
        return false;
    }

    updateProduct():boolean{
        return false;
    }

    deleteProduct():any{
        return false;
    }
}

export default new ProductsService();