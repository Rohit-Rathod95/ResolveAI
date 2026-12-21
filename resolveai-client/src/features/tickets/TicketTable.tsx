import { formatDistanceToNow } from 'date-fns';
import { Link } from 'react-router-dom';
import { ticketDetailsPath } from '../../config/routes';
import { PriorityBadge, StatusBadge } from '../../components/common/StatusBadge';
import type { Ticket } from '../../types/ticket';

export function TicketTable({ tickets }: { tickets: Ticket[] }) {
  return (
    <div className="overflow-x-auto">
      <table className="w-full min-w-[700px] text-left text-sm">
        <thead className="border-b border-slate-100 bg-slate-50/70 text-xs uppercase tracking-wide text-slate-500">
          <tr>
            <th className="px-5 py-3 font-semibold">Ticket</th>
            <th className="px-4 py-3 font-semibold">Status</th>
            <th className="px-4 py-3 font-semibold">Priority</th>
            <th className="px-4 py-3 font-semibold">Updated</th>
            <th className="px-5 py-3 font-semibold">Created</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {tickets.map((ticket) => (
            <tr key={ticket.id} className="transition-colors hover:bg-slate-50/70">
              <td className="px-5 py-4">
                <Link to={ticketDetailsPath(ticket.id)} className="block max-w-[360px] font-semibold text-slate-800 hover:text-blue-700">{ticket.title}</Link>
                <p className="mt-1 truncate text-xs text-slate-500">{ticket.description}</p>
              </td>
              <td className="px-4 py-4"><StatusBadge status={ticket.status} /></td>
              <td className="px-4 py-4"><PriorityBadge priority={ticket.priority} /></td>
              <td className="px-4 py-4 text-slate-500">{ticket.updatedAt ? formatDistanceToNow(new Date(ticket.updatedAt), { addSuffix: true }) : '—'}</td>
              <td className="px-5 py-4 text-slate-500">{formatDistanceToNow(new Date(ticket.createdAt), { addSuffix: true })}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}
