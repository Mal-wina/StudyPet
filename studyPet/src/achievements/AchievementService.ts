import { API_URL, getAuthHeaders, handleResponse } from "../shared/apiHelpers";
import type { AchievementDto } from "../types/achievement";

export async function getAchievements(): Promise<AchievementDto[]> {
    const response = await fetch(`${API_URL}/api/achievements`, {
        method: 'GET',
        headers: getAuthHeaders(),
    });
    return handleResponse<AchievementDto[]>(response);
}