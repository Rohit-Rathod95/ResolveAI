import { apiClient } from './client';
import type { Organization } from '../types/organization';

export const organizationsApi = {
  async get(id: string): Promise<Organization> {
    const response = await apiClient.get<Organization>(`/organizations/${id}`);
    return response.data;
  },
};
