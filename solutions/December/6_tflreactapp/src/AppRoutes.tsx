import { Navigate, Route, Routes } from 'react-router-dom';
import Login from './Components/Auth/Login';
import Register from './Components/Auth/Register';
import Counter from './Components/Catalog/Counter';
 
import ProductList from './Components/Catalog/ProductsList';

function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="/login" element={<Login/>} />
      <Route path="/register" element={<Register />} />
      <Route path="/counter" element={<Counter />} />
      <Route path="/products" element={<ProductList/>}/>
    </Routes>
  );
}

export default AppRoutes;