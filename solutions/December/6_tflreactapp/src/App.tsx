import { useState } from 'react';
import { BrowserRouter, Link } from 'react-router-dom';
import './App.css'
import AppRoutes from './AppRoutes';


function App() {

  return (
    <BrowserRouter>
      <nav aria-label="Main navigation">
        <Link to="/login">Login</Link>{' | '} <Link to="/register">Register</Link>{' | '}<Link to="/counter">Coutner</Link>{' | '}<Link to="/list">Products</Link>{' | '}<Link to="/products">ProductsAPI</Link>
      </nav>

      <AppRoutes />
    </BrowserRouter>
  )
}

export default App