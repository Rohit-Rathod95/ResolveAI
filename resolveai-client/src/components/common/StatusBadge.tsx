import type { TicketPriority, TicketStatus } from '../../types/ticket';

const statusStyles: Record<TicketStatus, string> = {
  Open: 'bg-blue-50 text-blue-700 ring-blue-600/15',
  InProgress: 'bg-indigo-50 text-indigo-700 ring-indigo-600/15',
  Pending: 'bg-amber-50 text-amber-800 ring-amber-600/15',
  Resolved: 'bg-emerald-50 text-emerald-700 ring-emerald-600/15',
  Closed: 'bg-slate-100 text-slate-600 ring-slate-500/15',
  Reopened: 'bg-violet-50 text-violet-700 ring-violet-600/15',
};

const priorityStyles: Record<TicketPriority, string> = {
  Low: 'bg-slate-100 text-slate-600',
  Medium: 'bg-blue-50 text-blue-700',
  High: 'bg-orange-50 text-orange-700',
  Critical: 'bg-red-50 text-red-700',
};

export function StatusBadge({ status }: { status: TicketStatus }) {
  return <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ring-1 ring-inset ${statusStyles[status]}`}>{status === 'InProgress' ? 'In progress' : status}</span>;
}

export function PriorityBadge({ priority }: { priority: TicketPriority }) {
  return <span className={`inline-flex rounded-full px-2.5 py-1 text-xs font-semibold ${priorityStyles[priority]}`}>{priority}</span>;
}
