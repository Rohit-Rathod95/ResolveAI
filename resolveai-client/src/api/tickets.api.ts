import { apiClient } from './client';
import type { PagedResult } from '../types/common';
import type {
  AssignTicketRequest,
  ChangeTicketPriorityRequest,
  ChangeTicketStatusRequest,
  CreateTicketRequest,
  Ticket,
  TicketQuery,
} from '../types/ticket';

export const ticketsApi = {
  async list(query: TicketQuery = {}): Promise<PagedResult<Ticket>> {
    const response = await apiClient.get<PagedResult<Ticket>>('/tickets', {
      params: query,
    });
    return response.data;
  },

  async get(id: string): Promise<Ticket> {
    const response = await apiClient.get<Ticket>(`/tickets/${id}`);
    return response.data;
  },

  async create(request: CreateTicketRequest): Promise<Ticket> {
    const response = await apiClient.post<Ticket>('/tickets', request);
    return response.data;
  },

  async assign(id: string, request: AssignTicketRequest): Promise<Ticket> {
    const response = await apiClient.patch<Ticket>(`/tickets/${id}/assign`, request);
    return response.data;
  },

  async changeStatus(id: string, request: ChangeTicketStatusRequest): Promise<Ticket> {
    const response = await apiClient.patch<Ticket>(`/tickets/${id}/status`, request);
    return response.data;
  },

  async changePriority(id: string, request: ChangeTicketPriorityRequest): Promise<Ticket> {
    const response = await apiClient.patch<Ticket>(`/tickets/${id}/priority`, request);
    return response.data;
  },
};
