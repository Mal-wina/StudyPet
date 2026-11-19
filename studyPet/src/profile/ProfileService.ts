import { API_URL, getAuthHeaders, handleResponse } from "../shared/apiHelpers";
import type { PlayerDto } from "../types/player";

export async function getPlayer(): Promise<PlayerDto>{
    const response = await fetch(`${API_URL}/api/player`,{
            method: 'GET', //Get by default, putting it here to get used to the syntax
            headers: getAuthHeaders(),
        });
        return handleResponse<PlayerDto>(response);
}