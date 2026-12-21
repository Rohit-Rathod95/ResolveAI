import axios from 'axios';
import { env } from '../config/env';
import { tokenStorage } from '../lib/token-storage';

export const apiClient = axios.create({
  baseURL: env.apiBaseUrl,
  timeout: 15000,

  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json',
  },
});

apiClient.interceptors.request.use((config) => {
  const isPublicEndpoint =
    config.url?.endsWith('/auth/login') ||
    config.url?.endsWith('/auth/register');

  const token = tokenStorage.get();

  if (token && !isPublicEndpoint) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

apiClient.interceptors.response.use(
  (response) => response,

  (error) => {
    if (
      axios.isAxiosError(error) &&
      error.response?.status === 401
    ) {

      const currentToken = tokenStorage.get();

      const requestToken =
        error.config?.headers.Authorization;

      if (
        currentToken &&
        requestToken === `Bearer ${currentToken}`
      ) {

        tokenStorage.clear();

        window.dispatchEvent(
          new Event('resolveai:unauthorized')
        );
      }
    }

    return Promise.reject(error);
  }
);