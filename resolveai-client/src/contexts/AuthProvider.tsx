import { useCallback, useEffect, useState } from 'react';
import type { ReactNode } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import { authApi } from '../api/auth.api';
import { getApiError } from '../lib/api-error';
import { tokenStorage } from '../lib/token-storage';
import { AuthContext } from './auth-context';
import type {
  AuthResponse,
  CurrentUser,
  LoginRequest,
  RegisterOrganizationRequest,
} from '../types/auth';

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const queryClient = useQueryClient();
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [isLoading, setIsLoading] = useState(() => tokenStorage.get() !== null);
  const [restoreError, setRestoreError] = useState<string | null>(null);
  const [restoreAttempt, setRestoreAttempt] = useState(0);
  const isAuthenticated = user !== null;

  const logout = useCallback(() => {
    tokenStorage.clear();
    setUser(null);
    setRestoreError(null);
    queryClient.clear();
  }, [queryClient]);

  const establishSession = (response: AuthResponse) => {
    queryClient.clear();
    setRestoreError(null);
    tokenStorage.set(response.accessToken);
    setUser({
      userId: response.userId,
      organizationId: response.organizationId,
      role: response.role,
      isAuthenticated: true,
      fullName: response.fullName,
      email: response.email,
    });
  };

  const login = async (request: LoginRequest): Promise<void> => {
    const response = await authApi.login(request);
    establishSession(response);
  };

  const register = async (request: RegisterOrganizationRequest): Promise<AuthResponse> => {
    const response = await authApi.register(request);
    establishSession(response);
    return response;
  };

  const retryRestore = useCallback(() => {
    if (!tokenStorage.get()) {
      setUser(null);
      setRestoreError(null);
      return;
    }
    setIsLoading(true);
    setRestoreError(null);
    setRestoreAttempt((attempt) => attempt + 1);
  }, []);

  useEffect(() => {
    const token = tokenStorage.get();
    let cancelled = false;

    const restoreSession = async () => {
      if (!token) return;
      try {
        const currentUser = await authApi.me();
        if (!cancelled && tokenStorage.get() === token) setUser(currentUser);
      } catch (error) {
        if (!cancelled && tokenStorage.get() === token) {
          setRestoreError(getApiError(error));
        }
      } finally {
        if (!cancelled) setIsLoading(false);
      }
    };

    void restoreSession();
    return () => {
      cancelled = true;
    };
  }, [restoreAttempt]);

  useEffect(() => {
    window.addEventListener('resolveai:unauthorized', logout);
    return () => window.removeEventListener('resolveai:unauthorized', logout);
  }, [logout]);

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated,
        isLoading,
        restoreError,
        login,
        register,
        logout,
        retryRestore,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
