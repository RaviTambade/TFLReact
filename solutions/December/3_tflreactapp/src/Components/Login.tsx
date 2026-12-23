import { useState } from 'react';

function Login() {
    const [username, setUsername] = useState('');
    const [password, setPassword] = useState('');

    const handleLogin = (event) => {
        event.preventDefault();
        
            if (username==="admin" &&  password==="password") {
                alert("Login Successful!");
                return;
            }
            else{
                alert("Incorrect username or password");
            }
        
    };

    return (
        <div>
            <h1>Login Form</h1>
            <form onSubmit={handleLogin}>
                <div>
                    <label>Username: </label>
                    <input type="text" value={username} onChange={(e) => setUsername(e.target.value)} placeholder="Enter username" />
                </div>
                <br />
                <div>
                    <label>Password: </label>
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Enter password" />
                </div>
                <br />
                <button type="submit">  Login </button>
            </form>
        </div>
    );
}

export default Login;