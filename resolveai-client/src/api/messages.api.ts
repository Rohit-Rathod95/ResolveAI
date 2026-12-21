import { apiClient } from './client';
import type { PagedResult } from '../types/common';
import type {
  CreateTicketMessageRequest,
  TicketMessage,
  TicketMessageQuery,
} from '../types/message';

export const messagesApi = {
  async list(ticketId: string, query: TicketMessageQuery = {}): Promise<PagedResult<TicketMessage>> {
    const response = await apiClient.get<PagedResult<TicketMessage>>(
      `/tickets/${ticketId}/messages`,
      { params: query },
    );
    return response.data;
  },

  async create(ticketId: string, request: CreateTicketMessageRequest): Promise<TicketMessage> {
    const response = await apiClient.post<TicketMessage>(
      `/tickets/${ticketId}/messages`,
      request,
    );
    return response.data;
  },
};
