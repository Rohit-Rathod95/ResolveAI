import { ArrowRight, CheckCircle2, CircleDot, Clock3, Plus, Ticket as TicketIcon } from 'lucide-react';
import { Link, useNavigate } from 'react-router-dom';
import { Card } from '../../components/common/Card';
import { EmptyState, ErrorState, Skeleton } from '../../components/common/Feedback';
import { Button } from '../../components/common/Button';
import { TicketTable } from '../tickets/TicketTable';
import { useTickets } from '../../hooks/useResolveQueries';
import { getApiError } from '../../lib/api-error';

export function DashboardPage() {
  const navigate = useNavigate();
  const all = useTickets({ page: 1, pageSize: 1 });
  const open = useTickets({ status: 'Open', page: 1, pageSize: 1 });
  const inProgress = useTickets({ status: 'InProgress', page: 1, pageSize: 1 });
  const pending = useTickets({ status: 'Pending', page: 1, pageSize: 1 });
  const resolved = useTickets({ status: 'Resolved', page: 1, pageSize: 1 });
  const closed = useTickets({ status: 'Closed', page: 1, pageSize: 1 });
  const reopened = useTickets({ status: 'Reopened', page: 1, pageSize: 1 });
  const recent = useTickets({ page: 1, pageSize: 6, sortOrder: 'desc' });
  const summaryQueries = [all, open, inProgress, pending, resolved, closed, reopened, recent];
  const failed = summaryQueries.find((query) => query.isError);
  const cards = [
    { label: 'Accessible tickets', count: all.data?.totalCount, icon: TicketIcon, color: 'text-blue-600 bg-blue-50' },
    { label: 'Open', count: open.data?.totalCount, icon: CircleDot, color: 'text-sky-700 bg-sky-50' },
    { label: 'In progress', count: inProgress.data?.totalCount, icon: Clock3, color: 'text-indigo-700 bg-indigo-50' },
    { label: 'Pending', count: pending.data?.totalCount, icon: Clock3, color: 'text-amber-700 bg-amber-50' },
    { label: 'Resolved', count: resolved.data?.totalCount, icon: CheckCircle2, color: 'text-emerald-700 bg-emerald-50' },
    { label: 'Closed', count: closed.data?.totalCount, icon: CheckCircle2, color: 'text-slate-600 bg-slate-100' },
    { label: 'Reopened', count: reopened.data?.totalCount, icon: Clock3, color: 'text-violet-700 bg-violet-50' },
  ];

  if (failed) {
    return <ErrorState message={getApiError(failed.error)} onRetry={() => void Promise.all(summaryQueries.map((query) => query.refetch()))} />;
  }

  return (
    <div className="space-y-7">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div><p className="text-sm font-medium text-blue-700">Overview</p><h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">Dashboard</h1><p className="mt-2 text-sm text-slate-500">A current view of the tickets available to your account.</p></div>
        <Button onClick={() => navigate('/tickets/new')} icon={<Plus size={17} />}>Create ticket</Button>
      </div>
      <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
        {cards.map(({ label, count, icon: Icon, color }, index) => (
          <Card key={label} className="p-5">
            <div className="flex items-start justify-between"><div><p className="text-sm font-medium text-slate-500">{label}</p>{all.isLoading || summaryQueries[index].isLoading ? <Skeleton className="mt-3 h-8 w-20" /> : <p className="mt-2 text-3xl font-semibold tracking-tight text-slate-900">{count ?? 0}</p>}</div><span className={`rounded-lg p-2.5 ${color}`}><Icon size={19} /></span></div>
          </Card>
        ))}
      </section>
      <Card>
        <div className="flex items-center justify-between border-b border-slate-100 px-5 py-4">
          <div><h2 className="font-semibold text-slate-900">Recent tickets</h2><p className="mt-1 text-xs text-slate-500">Latest tickets you can access</p></div>
          <Link to="/tickets" className="inline-flex items-center gap-1 text-sm font-semibold text-blue-700 hover:text-blue-800">View all <ArrowRight size={15} /></Link>
        </div>
        {recent.isLoading ? <div className="space-y-3 p-5">{Array.from({ length: 4 }, (_, index) => <Skeleton className="h-12 w-full" key={index} />)}</div>
          : recent.data?.items.length ? <TicketTable tickets={recent.data.items} />
            : <div className="p-5"><EmptyState title="No tickets yet" description="Tickets created in your workspace will appear here." /></div>}
      </Card>
    </div>
  );
}
