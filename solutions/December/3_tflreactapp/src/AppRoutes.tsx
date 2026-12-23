import { Navigate, Route, Routes } from 'react-router-dom';
import Login from './Components/Login';
import Register from './Components/Register';
import Counter from './Components/Counter';
import Products from './Components/Products';


function AppRoutes() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/login" replace />} />
      <Route path="/login" element={<Login/>} />
      <Route path="/register" element={<Register />} />
      <Route path="/counter" element={<Counter />} />
      <Route path="/list" element={<Products />} />
    </Routes>
  );
}

export default AppRoutes;