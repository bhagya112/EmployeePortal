import axios from 'axios';

const api = axios.create({
    baseURL: 'https://localhost:7268/api', // Update to your C# API URL
    withCredentials: true, // This allows cookies to be sent/received
    headers: {
        'Content-Type': 'application/json'
    }
});

export default api;