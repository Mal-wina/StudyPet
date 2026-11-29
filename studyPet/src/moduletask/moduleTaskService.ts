import type { submitAnswersDto, submitResultDto, moduleTaskAdminDto, difficultyDto } from "../types/moduleTask";
import { API_URL, getAuthHeaders } from "../shared/apiHelpers";


export async function submitAnswer(answer: submitAnswersDto): Promise<submitResultDto> {
    const response = await fetch(`${API_URL}/api/moduletask/submit`,{
        method: 'POST', 
        headers: getAuthHeaders(),
        body: JSON.stringify(answer)
    });
     if (!response.ok) {
     throw new Error(`Submit failed: ${response.status}`);
    }

    return response.json();
}

export async function createModuleTask(dto: moduleTaskAdminDto): Promise<moduleTaskAdminDto> {
    const response = await fetch(`${API_URL}/api/moduletask`,{
        method: 'POST',
        headers: getAuthHeaders(),
        body: JSON.stringify(dto)
    });
    if (!response.ok) {
        const message = await response.text();
        throw new Error( message || `Create failed: ${response.status}`);
    }
    return response.json();
}

export async function getTask(id: number): Promise<moduleTaskAdminDto> {
    const response = await fetch(`${API_URL}/api/moduletask/${id}`,{
        headers: getAuthHeaders()
    });
    if (!response.ok) {
    throw new Error(`getTask failed: ${response.status}`);
    }
    return response.json();
}

export async function updateTask(id: number, dto: moduleTaskAdminDto): Promise<moduleTaskAdminDto> {
    const response = await fetch(`${API_URL}/api/moduletask/${id}`,{
        method: 'PUT',
        headers: getAuthHeaders(),
        body: JSON.stringify(dto)
    });
    if (!response.ok) {
        const message = await response.text();
        throw new Error(message || `updateTask failed: ${response.status}`);
    }
    return response.json();
}

export async function deleteTask(id: number): Promise<void> {
    const response = await fetch(`${API_URL}/api/moduletask/${id}`,{
        method: 'DELETE',
        headers: getAuthHeaders()
    });
    if (!response.ok) {
    throw new Error(`deleteTask failed: ${response.status}`);
    }
}

export async function getDifficulties(): Promise<difficultyDto[]> {
    const response = await fetch(`${API_URL}/api/moduletask/difficulties`,{
        headers: getAuthHeaders()
    });
    if (!response.ok) {
    throw new Error(`getDifficulty failed: ${response.status}`);
    }
    return response.json();
}