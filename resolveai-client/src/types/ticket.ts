export type TicketStatus =
  | 'Open'
  | 'InProgress'
  | 'Pending'
  | 'Resolved'
  | 'Closed'
  | 'Reopened';

export type TicketPriority =
  | 'Low'
  | 'Medium'
  | 'High'
  | 'Critical';

export interface Ticket {
  id: string;
  organizationId: string;
  customerId: string;
  assignedAgentId: string | null;
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdAt: string;
  updatedAt: string | null;
  resolvedAt: string | null;
  closedAt: string | null;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
}

export interface TicketQuery {
  search?: string;
  status?: TicketStatus;
  priority?: TicketPriority;
  assignedAgentId?: string;
  page?: number;
  pageSize?: number;
  sortOrder?: 'asc' | 'desc';
}

export interface AssignTicketRequest {
  agentId: string;
}

export interface ChangeTicketStatusRequest {
  status: number;
}

export interface ChangeTicketPriorityRequest {
  priority: number;
}

export const TicketStatusValue = {
  Open: 1,
  InProgress: 2,
  Pending: 3,
  Resolved: 4,
  Closed: 5,
  Reopened: 6,
} as const;

export const TicketPriorityValue = {
  Low: 1,
  Medium: 2,
  High: 3,
  Critical: 4,
} as const;