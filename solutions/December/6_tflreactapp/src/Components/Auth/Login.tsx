
import { useState } from 'react';

import AuthService from "../../Services/AuthService";

function Login() {


    const [username, setUsername] = useState('ganesh');
    const [password, setPassword] = useState('test');

    const [status, setStatus] = useState(false);

    const handleLogin = (event) => {

    event.preventDefault();


    const credential = {
        username: username,
        password: password
    };


    AuthService.authenticate(credential).then((isAuthenticated: boolean) => {

            //isAuthenticated=true;
            if (isAuthenticated) {
                setStatus(true);
                console.log("Login successful!");
            }
            else {
                setStatus(false);
                alert("Incorrect username or password");
            }

        })
        .catch((error: Error) => {

            setStatus(false);
            console.error("Authentication Error:", error);
            alert("Something went wrong!");

        });
        
    };

    return (
        <div>

            <h1>Login Form</h1>

            <form onSubmit={handleLogin}>

                <div>
                    <label>Username: </label>
                    <input type="text" value={username} onChange={(e) => setUsername(e.target.value)} placeholder="Enter username"/>
                </div>

                <br />

                <div>
                    <label>Password: </label>
                    <input type="password" value={password} onChange={(e) => setPassword(e.target.value)} placeholder="Enter password"/>
                </div>

                <br />

                <button type="submit">Login</button>

            </form>

            {status && <h2>Welcome! Login Successful.</h2>}
        </div>
    );
}

export default Login;