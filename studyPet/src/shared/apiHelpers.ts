export const API_URL = import.meta.env.VITE_API_URL;

export const getAuthHeaders = () => {
    const token = localStorage.getItem('token');
    const headers: HeadersInit = {
        'Content-Type': 'application/json',
    };
    if (token){
        headers['Authorization'] = `Bearer ${token}`;
    }
    return headers;
};

export async function handleResponse<T>(response: Response): Promise<T> {
    if (!response.ok) {
        throw new Error(`Request failed (status ${response.status})`);
    }
    return response.json();
}