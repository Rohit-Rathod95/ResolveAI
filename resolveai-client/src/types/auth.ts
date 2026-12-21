export type UserRole = 'Admin' | 'Agent' | 'Customer';

export interface LoginRequest {
  email: string;
  password: string;
  organizationId: string;
}

export interface RegisterOrganizationRequest {
  organizationName: string;
  fullName: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  userId: string;
  organizationId: string;
  organizationName: string;
  fullName: string;
  email: string;
  role: UserRole;
  accessToken: string;
  tokenType: string;
}

export interface CurrentUser {
  userId: string;
  organizationId: string;
  role: UserRole;
  isAuthenticated: boolean;
  fullName?: string;
  email?: string;
}