import { apiClient } from './client';

import type {
  LoginRequest,
  RegisterOrganizationRequest,
  AuthResponse,
  CurrentUser,
} from '../types/auth';

export const authApi = {
  async login(request: LoginRequest): Promise<AuthResponse> {
    const response = await apiClient.post<AuthResponse>(
      '/auth/login',
      request
    );

    return response.data;
  },

  async register(
    request: RegisterOrganizationRequest
  ): Promise<AuthResponse> {
    const response = await apiClient.post<AuthResponse>(
      '/auth/register',
      request
    );

    return response.data;
  },

  async me(): Promise<CurrentUser> {
    const response = await apiClient.get<CurrentUser>(
      '/auth/me'
    );

    return response.data;
  },
};