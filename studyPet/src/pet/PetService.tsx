import type { CreatePetDto, PetDto, UpdatePetDto } from "../types/pet";
import { API_URL, getAuthHeaders, handleResponse } from "../shared/apiHelpers";
import { PetType } from '../types/pet';


export function petTypeName(value: PetType): string{
    return Object.keys(PetType).find(
        (key) => PetType[key as keyof typeof PetType] === value
    ) ?? 'Unknown';
}

export async function getCurrentPet(): Promise<PetDto | null> {
    const response = await fetch(`${API_URL}/api/pet/current`,{
        method: 'GET', //Get by default, putting it here to get used to the syntax
        headers: getAuthHeaders(),
    });
    if (response.status === 404) return null;
    return handleResponse<PetDto>(response);
}

export async function getPetById(id: number): Promise<PetDto> {
    const response = await fetch(`${API_URL}/api/pet/${id}`, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
    return handleResponse<PetDto>(response);
}

export async function createPet(pet: CreatePetDto): Promise<PetDto> {
    const response = await fetch(`${API_URL}/api/pet/create`, {
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify(pet),
    });
    return handleResponse<PetDto>(response);
}

export async function updatePet(id: number, pet: UpdatePetDto): Promise<PetDto> {
    const response = await fetch(`${API_URL}/api/pet/update/${id}`, {
        method: 'PUT',
        headers: getAuthHeaders(),
        body: JSON.stringify(pet),
    });
    return handleResponse<PetDto>(response);
}

export async function deletePet(id: number): Promise<void> {
    const response = await fetch(`${API_URL}/api/pet/delete/${id}`, {
        method: 'DELETE',
        headers: getAuthHeaders(),
    });
    if (!response.ok){
        throw new Error(`Failed to delete pet (status ${response.status})`)
    }
}

export async function feedPet(id: number): Promise<void> {
    const response = await fetch(`${API_URL}/api/pet/feed/${id}`, {
        method: 'POST',
        headers: getAuthHeaders(),
    });
    if (!response.ok){
        const errorData = await response.json().catch(() => null); //Most likely out of coins
        throw new Error(errorData?.message ?? `Failed to feed pet (status ${response.status})`); //"Not enough coins or other error"
    }
}
