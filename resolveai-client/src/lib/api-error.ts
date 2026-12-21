import axios from 'axios';
import type { ProblemDetails } from '../types/common';

export function getApiError(error: unknown): string {
  if (axios.isAxiosError<ProblemDetails>(error)) {
    const problem = error.response?.data;

    if (problem?.errors) {
      return Object.values(problem.errors)
        .flat()
        .join(' ');
    }

    return (
      problem?.detail ||
      problem?.title ||
      error.message ||
      'Request failed.'
    );
  }

  if (error instanceof Error) {
    return error.message;
  }

  return 'An unexpected error occurred.';
}