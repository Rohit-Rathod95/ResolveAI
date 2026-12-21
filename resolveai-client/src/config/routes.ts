export const ROUTES = {
  HOME: '/',
  LOGIN: '/login',
  REGISTER: '/register',

  DASHBOARD: '/dashboard',

  TICKETS: '/tickets',
  CREATE_TICKET: '/tickets/new',
  TICKET_DETAILS: '/tickets/:ticketId',

  MEMBERS: '/members',
  ORGANIZATION: '/organization',
  PROFILE: '/profile',

  UNAUTHORIZED: '/unauthorized',
} as const;

export function ticketDetailsPath(ticketId: string) {
  return `/tickets/${encodeURIComponent(ticketId)}`;
}