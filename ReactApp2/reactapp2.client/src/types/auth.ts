// src/types/auth.ts

export interface LoginResponse {
    message: string;
    userName: string;
    userId: string;
}

export interface User {
    userId: string;
    userName: string;
}

export interface UserStatus {
    isAuthenticated: boolean;
    name?: string;
}
