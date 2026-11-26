import { API_URL, getAuthHeaders, handleResponse } from "../shared/apiHelpers";
import type { leaderboardPageDto } from "../types/leaderboard";

export async function getLeaderboard(page = 1): Promise<leaderboardPageDto>{
    const response = await fetch(`${API_URL}/api/leaderboard?page=${page}`, {
        method: "GET",
        headers: getAuthHeaders(),
    });
    return handleResponse<leaderboardPageDto>(response);
}