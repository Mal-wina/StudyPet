import type { Pet } from "../types/pet";

const API_URL = import.meta.env.VITE_API_URL;

const headers = {
    'Content-Type': 'application/json',
    Authorization: `Bearer ${token}`
};

async function handleResponse<T>(response: Response): Promise<T> {
    if (!response.ok) {
        throw new Error(`Request failed (status ${response.status})`);
    }
    return response.json();
}

export async function getCurrentPet(): Promise<Pet> {
    const response = await fetch(`${API_URL}/api/pet/current`);
    return handleResponse<Pet>(response);
}

