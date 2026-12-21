import { apiClient } from './client';
import type { ChangeMemberRoleRequest, CreateMemberRequest, Member } from '../types/member';

export const membersApi = {
  async list(): Promise<Member[]> {
    const response = await apiClient.get<Member[]>('/members');
    return response.data;
  },

  async create(request: CreateMemberRequest): Promise<Member> {
    const response = await apiClient.post<Member>('/members', request);
    return response.data;
  },

  async changeRole(id: string, request: ChangeMemberRoleRequest): Promise<Member> {
    const response = await apiClient.patch<Member>(`/members/${id}/role`, request);
    return response.data;
  },

  async activate(id: string): Promise<void> {
    await apiClient.patch(`/members/${id}/activate`);
  },

  async deactivate(id: string): Promise<void> {
    await apiClient.patch(`/members/${id}/deactivate`);
  },
};
