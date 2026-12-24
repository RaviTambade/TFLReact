
import  { useState } from 'react';

function Counter() {
  //state
   const [count, setCount] = useState(45);

  //event handling logic
  const decrement=()=>{
    setCount(count - 1);
  }
  
  const increment=()=>{
    setCount(count + 1);
  }
  //rendering logic
  return (
    <>
    <div>
        <button onClick={decrement}>-</button>
        <p>{count}</p>
        <input  type="text" value={count} />
         <br/>
         <button onClick={increment}>+</button>
    </div>
    </>
  )
}

export default Counter;
