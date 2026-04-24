import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
    plugins: [react()],
    server: {
        proxy: {
            '^/api': {
                target: 'https://localhost:5054', // Your C# API Port
                secure: false
            }
        },
        port: 5173
    }
})