import { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Plus, RefreshCw, Search } from 'lucide-react';
import { Button } from '../../components/common/Button';
import { Card } from '../../components/common/Card';
import { EmptyState, ErrorState, Skeleton } from '../../components/common/Feedback';
import { SelectField } from '../../components/common/SelectField';
import { useAuth } from '../../hooks/useAuth';
import { useDebouncedValue } from '../../hooks/useDebouncedValue';
import { useMembers, useTickets } from '../../hooks/useResolveQueries';
import { getApiError } from '../../lib/api-error';
import { TicketTable } from './TicketTable';
import type { TicketPriority, TicketStatus } from '../../types/ticket';

const statuses: TicketStatus[] = ['Open', 'InProgress', 'Pending', 'Resolved', 'Closed', 'Reopened'];
const priorities: TicketPriority[] = ['Low', 'Medium', 'High', 'Critical'];

export function TicketsPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const [search, setSearch] = useState('');
  const [status, setStatus] = useState('');
  const [priority, setPriority] = useState('');
  const [assignedAgentId, setAssignedAgentId] = useState('');
  const [sortOrder, setSortOrder] = useState<'asc' | 'desc'>('desc');
  const [page, setPage] = useState(1);
  const debouncedSearch = useDebouncedValue(search.trim());
  const isAdmin = user?.role === 'Admin';
  const members = useMembers(isAdmin);
  const agents = useMemo(() => members.data?.filter((member) => member.role === 'Agent' && member.isActive && member.isUserActive) ?? [], [members.data]);
  const query = useMemo(() => ({
    page,
    pageSize: 10,
    sortOrder,
    ...(debouncedSearch ? { search: debouncedSearch } : {}),
    ...(status ? { status: status as TicketStatus } : {}),
    ...(priority ? { priority: priority as TicketPriority } : {}),
    ...(isAdmin && assignedAgentId ? { assignedAgentId } : {}),
  }), [page, sortOrder, debouncedSearch, status, priority, isAdmin, assignedAgentId]);
  const tickets = useTickets(query);

  const reset = () => { setSearch(''); setStatus(''); setPriority(''); setAssignedAgentId(''); setPage(1); };
  const setFilter = (setter: (value: string) => void) => (value: string) => { setter(value); setPage(1); };

  return (
    <div className="space-y-6">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div><p className="text-sm font-medium text-blue-700">Support workspace</p><h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">{user?.role === 'Customer' ? 'My tickets' : 'Tickets'}</h1><p className="mt-2 text-sm text-slate-500">Search and review tickets available to your account.</p></div>
        <Button onClick={() => navigate('/tickets/new')} icon={<Plus size={17} />}>Create ticket</Button>
      </div>
      <Card className="overflow-hidden">
        <div className="flex flex-col gap-3 border-b border-slate-100 p-4 xl:flex-row">
          <label className="relative min-w-0 flex-1">
            <span className="sr-only">Search tickets</span>
            <Search size={17} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" />
            <input value={search} onChange={(event) => { setSearch(event.target.value); setPage(1); }} placeholder="Search title or description" className="h-11 w-full rounded-lg border border-slate-200 pl-9 pr-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100" />
          </label>
          <div className="grid grid-cols-2 gap-3 sm:grid-cols-4 xl:w-[650px]">
            <SelectField aria-label="Filter by status" label="Status" value={status} onChange={(event) => setFilter(setStatus)(event.target.value)}><option value="">All statuses</option>{statuses.map((item) => <option value={item} key={item}>{item === 'InProgress' ? 'In progress' : item}</option>)}</SelectField>
            <SelectField aria-label="Filter by priority" label="Priority" value={priority} onChange={(event) => setFilter(setPriority)(event.target.value)}><option value="">All priorities</option>{priorities.map((item) => <option value={item} key={item}>{item}</option>)}</SelectField>
            {isAdmin && <SelectField aria-label="Filter by agent" label="Agent" value={assignedAgentId} onChange={(event) => setFilter(setAssignedAgentId)(event.target.value)}><option value="">All agents</option>{agents.map((agent) => <option value={agent.userId} key={agent.membershipId}>{agent.fullName}</option>)}</SelectField>}
            <SelectField aria-label="Sort order" label="Created" value={sortOrder} onChange={(event) => { setSortOrder(event.target.value as 'asc' | 'desc'); setPage(1); }}><option value="desc">Newest first</option><option value="asc">Oldest first</option></SelectField>
          </div>
          <Button variant="ghost" onClick={() => { reset(); void tickets.refetch(); }} icon={<RefreshCw size={16} />} className="self-end">Refresh</Button>
        </div>
        {members.isError && isAdmin && <p role="alert" className="border-b border-amber-100 bg-amber-50 px-5 py-2 text-sm text-amber-800">Agent filter unavailable: {getApiError(members.error)}</p>}
        {tickets.isError ? <div className="p-5"><ErrorState message={getApiError(tickets.error)} onRetry={() => void tickets.refetch()} /></div>
          : tickets.isLoading ? <div className="space-y-3 p-5">{Array.from({ length: 6 }, (_, index) => <Skeleton className="h-14 w-full" key={index} />)}</div>
            : tickets.data?.items.length ? <TicketTable tickets={tickets.data.items} />
              : <div className="p-5"><EmptyState title="No matching tickets" description="Adjust the search or filters, or create a ticket to get started." /></div>}
        <div className="flex flex-col gap-3 border-t border-slate-100 px-5 py-4 text-sm sm:flex-row sm:items-center sm:justify-between">
          <p className="text-slate-500">{tickets.data ? `${tickets.data.totalCount} ticket${tickets.data.totalCount === 1 ? '' : 's'} · Page ${tickets.data.page} of ${Math.max(tickets.data.totalPages, 1)}` : 'Loading tickets…'}</p>
          <div className="flex gap-2">
            <Button variant="secondary" disabled={!tickets.data?.hasPreviousPage || tickets.isFetching} onClick={() => setPage((value) => Math.max(1, value - 1))}>Previous</Button>
            <Button variant="secondary" disabled={!tickets.data?.hasNextPage || tickets.isFetching} onClick={() => setPage((value) => value + 1)}>Next</Button>
          </div>
        </div>
      </Card>
    </div>
  );
}
