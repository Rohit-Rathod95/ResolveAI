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
  const token = tokenStorage.get();

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

apiClient.interceptors.response.use(
  (response) => response,

  (error) => {
    if (
      axios.isAxiosError(error) &&
      error.response?.status === 401 &&
      error.config?.headers.Authorization
    ) {
      tokenStorage.clear();

      window.dispatchEvent(
        new Event('resolveai:unauthorized')
      );
    }

    return Promise.reject(error);
  }
);