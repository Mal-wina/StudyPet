import { API_URL, getAuthHeaders, handleResponse } from '../shared/apiHelpers';
import type { UserQuestDto } from '../types/dashboard';

export async function getDailyQuests(): Promise<UserQuestDto[]> {
    const response = await fetch(`${API_URL}/api/home`, {
        headers: getAuthHeaders(),
    });
    const dashboard = await handleResponse<{ userQuests: UserQuestDto[] }>(response);
    return dashboard.userQuests;
}

export async function claimQuest(userQuestId: number): Promise<void> {
    const response = await fetch(`${API_URL}/api/home?userQuestId=${userQuestId}`, {
        method: 'POST',
        headers: getAuthHeaders(),
    });
    if (!response.ok) {
        throw new Error(`Failed to claim quest (status ${response.status})`)
    }
}