import { createContext, useState, useContext, useEffect, useCallback, type ReactNode } from 'react';
import { jwtDecode } from 'jwt-decode';
import type { User } from '../types/user';
import type { LoginDto } from '../types/auth';
import * as authService from './AuthService';

interface AuthContextType {
    user: User | null;
    token: string | null;
    login: (credentials: LoginDto) => Promise<void>;
    logout: () => void;
    isLoading: boolean;
}

interface AuthProviderProps {
    children: ReactNode;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: AuthProviderProps) {
    const [user, setUser] = useState<User | null>(null);
    const [token, setToken] = useState<string | null>(() => localStorage.getItem('token'));
    const [isLoading, setIsLoading] = useState<boolean>(true);

    useEffect(() => { // Check token validity on change
        if (!token) {
            setIsLoading(false);
            return;
        }
        try {
            const decodedUser: User = jwtDecode(token);
            if (decodedUser.exp * 1000 > Date.now()) { //check if expired
            setUser(decodedUser);
            } else { // Token is expired, clear
            console.warn("Token expired");
            localStorage.removeItem('token');
            setUser(null);
            setToken(null);
            }
        } catch (error) {
            localStorage.removeItem('token');
            setUser(null);
            setToken(null);
        } finally{
            setIsLoading(false);
        }
    }, [token]);

    const login = async (credentials: LoginDto) => {
        const { token } = await authService.login(credentials);
        localStorage.setItem('token', token);
        const decodedUser: User = jwtDecode(token);
        console.log(token); //use only for debugging
        setUser(decodedUser);
        setToken(token);
    };

    const logout = () => { //Clear data
        localStorage.removeItem('token');
        setUser(null);
        setToken(null);
    };

    return (
        <AuthContext.Provider value={{ user, token, login, logout, isLoading }}>
            {children}
        </AuthContext.Provider>
    );
}

export function useAuth(): AuthContextType {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error('useAuth must be used within an AuthProvider');
    }
    return context;
}