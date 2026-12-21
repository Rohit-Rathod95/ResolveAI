export interface TicketMessage {
  id: string;
  ticketId: string;
  senderId: string;
  senderName: string;
  content: string;
  isInternal: boolean;
  createdAt: string;
}

export interface CreateTicketMessageRequest {
  content: string;
  isInternal: boolean;
}

export interface TicketMessageQuery {
  page?: number;
  pageSize?: number;
}