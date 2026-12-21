import type { CurrentUser } from '../types/auth';
import type { TicketQuery } from '../types/ticket';

export const queryKeys = {
  tickets: (user: CurrentUser, query?: TicketQuery) =>
    ['tickets', user.organizationId, user.userId, query ?? {}] as const,
  ticket: (user: CurrentUser, id: string) =>
    ['ticket', user.organizationId, user.userId, id] as const,
  messages: (user: CurrentUser, id: string, page: number) =>
    ['ticket-messages', user.organizationId, user.userId, id, page] as const,
  members: (user: CurrentUser) =>
    ['members', user.organizationId, user.userId] as const,
  organization: (user: CurrentUser) =>
    ['organization', user.organizationId] as const,
};
