import { Navigate, Route, Routes } from 'react-router-dom';
import Login from './Components/Login';
import Register from './Components/Register';
import Counter from './Components/Counter';
import Products from './Components/Products';
import ProductsAPI from './Components/ProductsAPI';


function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="/login" element={<Login/>} />
      <Route path="/register" element={<Register />} />
      <Route path="/counter" element={<Counter />} />
      <Route path="/list" element={<Products />} />
      <Route path="/products" element={<ProductsAPI/>}/>
    </Routes>
  );
}

export default AppRoutes;