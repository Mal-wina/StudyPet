import { API_URL, getAuthHeaders, handleResponse } from '../shared/apiHelpers';
import type { UserQuestDto } from '../types/dashboard';

export async function getDailyQuests(): Promise<UserQuestDto[]> {
    const response = await fetch(`${API_URL}/api/quest`, {
        headers: getAuthHeaders(),
    });
    return await handleResponse<UserQuestDto[]>(response);
}

export async function claimQuest(userQuestId: number): Promise<void> {
    const response = await fetch(`${API_URL}/api/quest?userQuestId=${userQuestId}`, {
        method: 'POST',
        headers: getAuthHeaders(),
    });
    if (!response.ok) {
        throw new Error(`Failed to claim quest (status ${response.status})`)
    }
}