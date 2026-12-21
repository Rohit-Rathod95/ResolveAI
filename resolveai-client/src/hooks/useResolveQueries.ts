import { useQuery } from '@tanstack/react-query';
import { membersApi } from '../api/members.api';
import { organizationsApi } from '../api/organizations.api';
import { ticketsApi } from '../api/tickets.api';
import { useAuth } from './useAuth';
import { queryKeys } from './query-keys';
import type { TicketQuery } from '../types/ticket';

export function useTickets(query: TicketQuery = {}) {
  const { user } = useAuth();
  return useQuery({
    queryKey: user ? queryKeys.tickets(user, query) : ['tickets', 'anonymous'],
    queryFn: () => ticketsApi.list(query),
    enabled: Boolean(user),
  });
}

export function useTicket(ticketId: string) {
  const { user } = useAuth();
  return useQuery({
    queryKey: user ? queryKeys.ticket(user, ticketId) : ['ticket', 'anonymous', ticketId],
    queryFn: () => ticketsApi.get(ticketId),
    enabled: Boolean(user && ticketId),
  });
}

export function useMembers(enabled = true) {
  const { user } = useAuth();
  return useQuery({
    queryKey: user ? queryKeys.members(user) : ['members', 'anonymous'],
    queryFn: membersApi.list,
    enabled: Boolean(user && enabled),
  });
}

export function useOrganization() {
  const { user } = useAuth();
  return useQuery({
    queryKey: user ? queryKeys.organization(user) : ['organization', 'anonymous'],
    queryFn: () => {
      if (!user) throw new Error('Authentication is required to load organization details.');
      return organizationsApi.get(user.organizationId);
    },
    enabled: Boolean(user),
  });
}
