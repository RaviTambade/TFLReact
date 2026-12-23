import { useState } from 'react';
 import './App.css';
import Login from './Components/Login';
import Register from './Components/Register';
import Counter from './Components/Counter';


function App() {

  return (
    <>
    <div>
      <Login/>
      <Register/>
      <Counter/>
    </div>
    </>
  )
}

export default App