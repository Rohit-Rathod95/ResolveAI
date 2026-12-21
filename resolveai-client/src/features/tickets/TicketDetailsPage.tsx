import { zodResolver } from '@hookform/resolvers/zod';
import { format } from 'date-fns';
import { ArrowLeft, Clock3, LoaderCircle, MessageSquare, Send, UserRound } from 'lucide-react';
import { useInfiniteQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useParams } from 'react-router-dom';
import { z } from 'zod';
import { messagesApi } from '../../api/messages.api';
import { ticketsApi } from '../../api/tickets.api';
import { Button } from '../../components/common/Button';
import { Card } from '../../components/common/Card';
import { EmptyState, ErrorState, Skeleton } from '../../components/common/Feedback';
import { SelectField } from '../../components/common/SelectField';
import { PriorityBadge, StatusBadge } from '../../components/common/StatusBadge';
import { ROUTES } from '../../config/routes';
import { useAuth } from '../../hooks/useAuth';
import { useMembers, useTicket } from '../../hooks/useResolveQueries';
import { queryKeys } from '../../hooks/query-keys';
import { getApiError } from '../../lib/api-error';
import { TicketPriorityValue, TicketStatusValue, type TicketPriority, type TicketStatus } from '../../types/ticket';
import { toast } from 'sonner';

const transitions: Record<TicketStatus, TicketStatus[]> = {
  Open: ['InProgress'],
  InProgress: ['Pending', 'Resolved'],
  Pending: ['InProgress'],
  Resolved: ['Closed', 'Reopened'],
  Closed: [],
  Reopened: ['InProgress'],
};

const messageSchema = z.object({ content: z.string().trim().min(1, 'Enter a message.').max(10000) });
type MessageForm = z.infer<typeof messageSchema>;

export function TicketDetailsPage() {
  const { ticketId = '' } = useParams();
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const ticketQuery = useTicket(ticketId);
  const ticket = ticketQuery.data;
  const canManage = user?.role === 'Admin' || (user?.role === 'Agent' && ticket?.assignedAgentId === user.userId);
  const canAssign = user?.role === 'Admin';
  const membersQuery = useMembers(canAssign);
  const agent = membersQuery.data?.find((member) => member.userId === ticket?.assignedAgentId);
  const customerMember = user?.role === 'Admin'
    ? membersQuery.data?.find((member) => member.userId === ticket?.customerId)
    : undefined;
  const customerName = user && ticket?.customerId === user.userId
    ? (user.fullName || user.email || 'You')
    : customerMember?.fullName ?? `Customer · ${ticket?.customerId.slice(0, 8) ?? ''}`;
  const messagesQuery = useInfiniteQuery({
    queryKey: user ? queryKeys.messages(user, ticketId, 0) : ['ticket-messages', 'anonymous', ticketId],
    queryFn: ({ pageParam }) => messagesApi.list(ticketId, { page: pageParam, pageSize: 20 }),
    initialPageParam: 1,
    getNextPageParam: (lastPage) => lastPage.hasNextPage ? lastPage.page + 1 : undefined,
    enabled: Boolean(user && ticket),
  });
  const messages = (messagesQuery.data?.pages.flatMap((page) => page.items) ?? [])
    .filter((message) => user?.role !== 'Customer' || !message.isInternal)
    .sort((a, b) => new Date(a.createdAt).getTime() - new Date(b.createdAt).getTime());
  const [isInternal, setIsInternal] = useState(false);
  const [selectedAgent, setSelectedAgent] = useState('');
  const { register, handleSubmit, reset, formState: { errors } } = useForm<MessageForm>({
    resolver: zodResolver(messageSchema),
    defaultValues: { content: '' },
  });

  const refreshTicketData = async () => {
    await Promise.all([
      queryClient.invalidateQueries({ queryKey: ['tickets', user?.organizationId] }),
      ticketId && user ? queryClient.invalidateQueries({ queryKey: queryKeys.ticket(user, ticketId) }) : Promise.resolve(),
    ]);
  };
  const statusMutation = useMutation({
    mutationFn: (status: TicketStatus) => ticketsApi.changeStatus(ticketId, { status: TicketStatusValue[status] }),
    onSuccess: async () => { await refreshTicketData(); toast.success('Ticket status updated'); },
  });
  const priorityMutation = useMutation({
    mutationFn: (priority: TicketPriority) => ticketsApi.changePriority(ticketId, { priority: TicketPriorityValue[priority] }),
    onSuccess: async () => { await refreshTicketData(); toast.success('Ticket priority updated'); },
  });
  const assignMutation = useMutation({
    mutationFn: (agentId: string) => ticketsApi.assign(ticketId, { agentId }),
    onSuccess: async () => { await refreshTicketData(); toast.success('Ticket assigned'); },
  });
  const messageMutation = useMutation({
    mutationFn: (values: MessageForm) => messagesApi.create(ticketId, { content: values.content, isInternal }),
    onSuccess: async () => {
      reset();
      await queryClient.invalidateQueries({ queryKey: ['ticket-messages', user?.organizationId, user?.userId, ticketId] });
      toast.success(isInternal ? 'Internal note added' : 'Reply sent');
    },
  });
  const submitMessage = handleSubmit(async (values) => {
    try { await messageMutation.mutateAsync(values); }
    catch { /* The mutation error is rendered beside the composer. */ }
  });

  if (ticketQuery.isError) return <ErrorState message={getApiError(ticketQuery.error)} onRetry={() => void ticketQuery.refetch()} />;
  if (ticketQuery.isLoading || !ticket) return <div className="space-y-5"><Skeleton className="h-10 w-48" /><Skeleton className="h-40 w-full" /><Skeleton className="h-80 w-full" /></div>;

  const assignedAgents = membersQuery.data?.filter((member) => member.role === 'Agent' && member.isActive && member.isUserActive) ?? [];
  const canStartWork = user?.role === 'Admin'
    ? assignedAgents.some((member) => member.userId === ticket.assignedAgentId)
    : ticket.assignedAgentId === user?.userId;
  const allowedTransitions = canManage
    ? transitions[ticket.status].filter((status) => status !== 'InProgress' || canStartWork)
    : [];
  const actionError = statusMutation.error || priorityMutation.error || assignMutation.error;
  const canCreateInternal = user?.role === 'Admin' || (user?.role === 'Agent' && ticket.assignedAgentId === user.userId);
  const canReply = ticket.status !== 'Closed';
  const createdTime = (date: string) => format(new Date(date), 'MMM d, yyyy · h:mm a');

  return (
    <div className="space-y-6">
      <Link to={ROUTES.TICKETS} className="inline-flex items-center gap-1.5 text-sm font-medium text-slate-500 hover:text-slate-800"><ArrowLeft size={16} /> Back to tickets</Link>
      <div className="grid items-start gap-6 xl:grid-cols-[minmax(0,1fr)_320px]">
        <div className="min-w-0 space-y-5">
          <Card className="p-5 sm:p-7">
            <div className="flex flex-wrap items-center gap-2"><StatusBadge status={ticket.status} /><PriorityBadge priority={ticket.priority} /><span className="text-xs text-slate-400">Created {createdTime(ticket.createdAt)}</span></div>
            <h1 className="mt-4 break-words text-2xl font-semibold tracking-tight text-slate-900">{ticket.title}</h1>
            <div className="mt-5 whitespace-pre-wrap break-words text-sm leading-7 text-slate-700">{ticket.description}</div>
            <div className="mt-6 flex flex-wrap gap-x-5 gap-y-2 border-t border-slate-100 pt-4 text-xs text-slate-500">
              <span>Customer: {customerName}</span>
              {ticket.updatedAt && <span>Updated {createdTime(ticket.updatedAt)}</span>}
              {ticket.resolvedAt && <span>Resolved {createdTime(ticket.resolvedAt)}</span>}
              {ticket.closedAt && <span>Closed {createdTime(ticket.closedAt)}</span>}
            </div>
          </Card>

          <Card className="overflow-hidden">
            <div className="flex items-center gap-2 border-b border-slate-100 px-5 py-4"><MessageSquare size={17} className="text-slate-500" /><div><h2 className="font-semibold text-slate-900">Conversation</h2><p className="mt-0.5 text-xs text-slate-500">Replies and support updates for this ticket</p></div></div>
            <div className="space-y-4 p-5">
              {messagesQuery.isError ? <ErrorState message={getApiError(messagesQuery.error)} onRetry={() => void messagesQuery.refetch()} />
                : messagesQuery.isLoading ? <div className="space-y-3"><Skeleton className="h-24 w-full" /><Skeleton className="h-24 w-4/5" /></div>
                  : messages.length === 0 ? <EmptyState title="No messages yet" description="Start the conversation by sending a reply." />
                    : messages.map((message) => (
                      <article key={message.id} className={`rounded-xl border p-4 ${message.isInternal ? 'border-amber-200 bg-amber-50/70' : 'border-slate-200 bg-white'}`}>
                        <div className="flex flex-wrap items-center justify-between gap-2"><div className="flex items-center gap-2"><span className="flex h-7 w-7 items-center justify-center rounded-full bg-slate-100 text-slate-500"><UserRound size={15} /></span><span className="text-sm font-semibold text-slate-800">{message.senderName || 'Workspace member'}</span>{message.isInternal && <span className="rounded-full bg-amber-100 px-2 py-0.5 text-[11px] font-semibold text-amber-800">Internal note</span>}</div><time className="text-xs text-slate-500">{createdTime(message.createdAt)}</time></div>
                        <p className="mt-3 whitespace-pre-wrap break-words text-sm leading-6 text-slate-700">{message.content}</p>
                      </article>
                    ))}
              {messagesQuery.hasNextPage && <div className="text-center"><Button variant="secondary" disabled={messagesQuery.isFetchingNextPage} onClick={() => void messagesQuery.fetchNextPage()}>{messagesQuery.isFetchingNextPage ? 'Loading…' : 'Load more messages'}</Button></div>}
            </div>
            {canReply ? (
              <form className="border-t border-slate-100 bg-slate-50/60 p-5" onSubmit={(event) => void submitMessage(event)}>
                <label htmlFor="reply" className="mb-2 block text-sm font-medium text-slate-700">{isInternal ? 'Internal note' : 'Public reply'}</label>
                <textarea id="reply" rows={4} maxLength={10000} placeholder={isInternal ? 'Write a note visible to support staff only…' : 'Write a reply…'} {...register('content')} aria-invalid={Boolean(errors.content)} className={`w-full resize-y rounded-lg border bg-white px-3 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100 ${errors.content ? 'border-red-300' : 'border-slate-200'}`} />
                {errors.content && <p className="mt-1 text-sm text-red-600">{errors.content.message}</p>}
                {canCreateInternal && <label className="mt-3 inline-flex items-center gap-2 text-sm text-slate-600"><input type="checkbox" checked={isInternal} onChange={(event) => setIsInternal(event.target.checked)} className="h-4 w-4 rounded border-slate-300 text-blue-600 focus:ring-blue-500" />Add as internal note</label>}
                {messageMutation.isError && <p role="alert" className="mt-3 text-sm text-red-700">{getApiError(messageMutation.error)}</p>}
                <div className="mt-3 flex justify-end"><Button type="submit" disabled={messageMutation.isPending} icon={messageMutation.isPending ? <LoaderCircle size={16} className="animate-spin" /> : <Send size={15} />}>{messageMutation.isPending ? 'Sending…' : isInternal ? 'Add note' : 'Send reply'}</Button></div>
              </form>
            ) : <p className="border-t border-slate-100 bg-slate-50 px-5 py-4 text-sm text-slate-500">This ticket is closed. New messages cannot be added.</p>}
          </Card>
        </div>

        <aside className="space-y-4">
          <Card className="p-5">
            <h2 className="font-semibold text-slate-900">Ticket properties</h2>
            <div className="mt-5 space-y-4">
              {canManage && (
                <SelectField label="Status" value="" disabled={statusMutation.isPending} onChange={(event) => { if (event.target.value) void statusMutation.mutateAsync(event.target.value as TicketStatus).catch(() => undefined); }}>
                  <option value="">{ticket.status === 'InProgress' ? 'In progress' : ticket.status}</option>{allowedTransitions.map((status) => <option value={status} key={status}>{status === 'InProgress' ? 'In progress' : status}</option>)}
                </SelectField>
              )}
              {canManage && ticket.status !== 'Closed' && (
                <SelectField label="Priority" value="" disabled={priorityMutation.isPending} onChange={(event) => { if (event.target.value) void priorityMutation.mutateAsync(event.target.value as TicketPriority).catch(() => undefined); }}>
                  <option value="">{ticket.priority}</option>{(['Low', 'Medium', 'High', 'Critical'] as TicketPriority[]).filter((priority) => priority !== ticket.priority).map((priority) => <option key={priority} value={priority}>{priority}</option>)}
                </SelectField>
              )}
              <div><p className="mb-1.5 text-sm font-medium text-slate-700">Assigned agent</p><p className="text-sm text-slate-600">{agent?.fullName ?? (ticket.assignedAgentId ? `Agent · ${ticket.assignedAgentId.slice(0, 8)}` : 'Unassigned')}</p></div>
              {canAssign && ticket.status !== 'Closed' && ticket.status !== 'Resolved' && (
                <div className="space-y-2">
                  <SelectField label="Reassign" value={selectedAgent || ticket.assignedAgentId || ''} disabled={membersQuery.isLoading || membersQuery.isError || assignMutation.isPending} onChange={(event) => setSelectedAgent(event.target.value)}>
                    <option value="">Select an active agent</option>{assignedAgents.map((member) => <option value={member.userId} key={member.membershipId}>{member.fullName}</option>)}
                  </SelectField>
                  <Button variant="secondary" className="w-full" disabled={!selectedAgent || selectedAgent === ticket.assignedAgentId || assignMutation.isPending} onClick={() => void assignMutation.mutateAsync(selectedAgent).catch(() => undefined)}>{assignMutation.isPending ? 'Assigning…' : 'Assign ticket'}</Button>
                  {membersQuery.isError && <p className="text-xs text-amber-700">Could not load eligible agents: {getApiError(membersQuery.error)}</p>}
                </div>
              )}
              {!canManage && user?.role === 'Agent' && <p className="text-xs leading-5 text-slate-500">Ticket changes are available only to the assigned agent.</p>}
            </div>
            {actionError && <p role="alert" className="mt-4 rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{getApiError(actionError)}</p>}
          </Card>
          <Card className="p-5"><div className="flex items-center gap-2 text-sm font-semibold text-slate-800"><Clock3 size={16} className="text-slate-500" />Ticket activity</div><dl className="mt-4 space-y-3 text-sm"><div className="flex justify-between gap-3"><dt className="text-slate-500">Created</dt><dd className="text-right text-slate-700">{createdTime(ticket.createdAt)}</dd></div><div className="flex justify-between gap-3"><dt className="text-slate-500">Last updated</dt><dd className="text-right text-slate-700">{ticket.updatedAt ? createdTime(ticket.updatedAt) : 'Not updated'}</dd></div></dl></Card>
        </aside>
      </div>
    </div>
  );
}
