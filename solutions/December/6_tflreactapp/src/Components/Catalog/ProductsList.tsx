
import { useEffect, useState } from 'react';
import ProductsService from "../../Services/ProductService";

//Directly calling rest api from component

/*function ProductList() {
  const [products, setProducts]=useState([]);
  //fetch rest api data
  useEffect(()=>{
    fetch("http://localhost:5124/products")
    .then(response=>{
        return response.json();
    }).then(data=>{
      setProducts(data);
    })
  },[]);

  return (
    <>
    <div>
        <h2>App Products from REST API</h2>
         <p> count= {products.length}</p>
        {products.map(product => (<p>{product.name}</p>))}
    </div>
    </>
  )
}
*/



//calling rest api outside of component with the help of  ProductService

function ProductList() {
  
  //State
  const [products, setProducts]=useState([]);
  
  
  //fetch rest api data
  useEffect(()=>{
      ProductsService.getAllProducts().then(data=>{
      setProducts(data);
    })
  },[]);

  return (
    <>
    <div>
        <h2>App Products from REST API</h2>
         <p> count= {products.length}</p>
        {products.map(product => (<p>{product.name}</p>))}
    </div>
    </>
  )
}

export default ProductList;