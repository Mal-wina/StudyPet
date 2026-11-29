import { API_URL, getAuthHeaders, handleResponse } from "../shared/apiHelpers";
import type {
  CreateModuleDto,
  ModuleDetailDto,
  ModuleDto,
} from "../types/module";

export async function getAllModules(): Promise<ModuleDto[]> {
  const response = await fetch(`${API_URL}/api/module`, {
    method: "GET", //Get by default, putting it here to get used to the syntax
    headers: getAuthHeaders(),
  });
  return handleResponse<ModuleDto[]>(response);
}

export async function getModuleById(id: number): Promise<ModuleDetailDto> {
  const response = await fetch(`${API_URL}/api/module/${id}`, {
    method: "GET", //Get by default, putting it here to get used to the syntax
    headers: getAuthHeaders(),
  });
  return handleResponse<ModuleDetailDto>(response);
}

export async function createModule(
  moduleDto: CreateModuleDto,
): Promise<ModuleDto> {
  const response = await fetch(`${API_URL}/api/module`, {
    method: "POST",
    headers: getAuthHeaders(),
    body: JSON.stringify(moduleDto),
  });
  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Request failed (status ${response.status})`);
  }
  return response.json();
}

export async function updateModule(
  id: number,
  moduleDto: CreateModuleDto,
): Promise<ModuleDto> {
  const response = await fetch(`${API_URL}/api/module/${id}`, {
    method: "PUT",
    headers: getAuthHeaders(),
    body: JSON.stringify(moduleDto),
  });
  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Request failed (status ${response.status})`);
  }
  return response.json();
}

export async function deleteModule(id: number): Promise<void> {
  const response = await fetch(`${API_URL}/api/module/${id}`, {
    method: "DELETE",
    headers: getAuthHeaders(),
  });
  if (!response.ok) {
    throw new Error(`Failed to delete module (status ${response.status})`);
  }
}
