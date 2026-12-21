import { createContext } from 'react';

import type {
  CurrentUser,
  AuthResponse,
  LoginRequest,
  RegisterOrganizationRequest,
} from '../types/auth';

export interface AuthContextValue {
  user: CurrentUser | null;

  isAuthenticated: boolean;
  isLoading: boolean;
  restoreError: string | null;

  login: (request: LoginRequest) => Promise<void>;

  register: (
    request: RegisterOrganizationRequest
  ) => Promise<AuthResponse>;

  logout: () => void;
  retryRestore: () => void;
}

export const AuthContext =
  createContext<AuthContextValue | undefined>(
    undefined
  );