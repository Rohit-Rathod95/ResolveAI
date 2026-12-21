import { AlertCircle, Inbox, RefreshCw } from 'lucide-react';
import { Button } from './Button';

export function EmptyState({ title, description }: { title: string; description: string }) {
  return (
    <div className="flex flex-col items-center justify-center rounded-xl border border-dashed border-slate-300 bg-white px-6 py-14 text-center">
      <span className="mb-4 rounded-full bg-slate-100 p-3 text-slate-500"><Inbox size={22} /></span>
      <h3 className="text-sm font-semibold text-slate-900">{title}</h3>
      <p className="mt-1 max-w-md text-sm text-slate-500">{description}</p>
    </div>
  );
}

export function ErrorState({ message, onRetry }: { message: string; onRetry: () => void }) {
  return (
    <div role="alert" className="flex flex-col items-center justify-center rounded-xl border border-red-100 bg-red-50 px-6 py-10 text-center">
      <AlertCircle size={22} className="mb-3 text-red-600" />
      <p className="max-w-lg text-sm text-red-800">{message}</p>
      <Button variant="secondary" className="mt-4" onClick={onRetry} icon={<RefreshCw size={15} />}>Try again</Button>
    </div>
  );
}

export function Skeleton({ className = '' }: { className?: string }) {
  return <div aria-hidden="true" className={`animate-pulse rounded-lg bg-slate-200 ${className}`} />;
}
