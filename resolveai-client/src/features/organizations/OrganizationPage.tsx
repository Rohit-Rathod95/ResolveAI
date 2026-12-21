import { format } from 'date-fns';
import { Building2, Check, Copy, Hash } from 'lucide-react';
import { useState } from 'react';
import { Button } from '../../components/common/Button';
import { Card } from '../../components/common/Card';
import { ErrorState, Skeleton } from '../../components/common/Feedback';
import { useOrganization } from '../../hooks/useResolveQueries';
import { getApiError } from '../../lib/api-error';

export function OrganizationPage() {
  const organization = useOrganization();
  const [copied, setCopied] = useState(false);
  const [copyError, setCopyError] = useState('');
  const copy = async () => {
    if (!organization.data) return;
    try {
      await navigator.clipboard.writeText(organization.data.id);
      setCopied(true);
      setCopyError('');
      window.setTimeout(() => setCopied(false), 1800);
    } catch {
      setCopied(false);
      setCopyError('Clipboard access is unavailable. Select and copy the organization ID manually.');
    }
  };

  if (organization.isError) return <ErrorState message={getApiError(organization.error)} onRetry={() => void organization.refetch()} />;
  if (organization.isLoading || !organization.data) return <div className="space-y-4"><Skeleton className="h-10 w-56" /><Skeleton className="h-48 w-full" /></div>;

  const info = organization.data;
  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <div><p className="text-sm font-medium text-blue-700">Administration</p><h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">Organization</h1><p className="mt-2 text-sm text-slate-500">Workspace details and sign-in information.</p></div>
      <Card className="p-6 sm:p-8">
        <div className="flex items-center gap-3"><span className="rounded-xl bg-blue-50 p-3 text-blue-700"><Building2 size={22} /></span><div><h2 className="text-lg font-semibold text-slate-900">{info.name}</h2><p className="text-sm text-slate-500">Organization workspace</p></div></div>
        <div className="mt-7 space-y-5">
          <div><p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Organization ID</p><div className="mt-2 flex flex-wrap items-center gap-3 rounded-lg border border-slate-200 bg-slate-50 p-3"><Hash size={16} className="text-slate-400" /><code className="min-w-0 flex-1 break-all text-sm text-slate-800">{info.id}</code><Button variant="secondary" onClick={() => void copy()} icon={copied ? <Check size={15} /> : <Copy size={15} />}>{copied ? 'Copied' : 'Copy ID'}</Button></div></div>
          {copyError && <p role="status" className="text-sm text-amber-700">{copyError}</p>}
          <dl className="grid gap-4 border-t border-slate-100 pt-5 sm:grid-cols-2"><div><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">Status</dt><dd className="mt-1 text-sm font-medium text-slate-800">{info.status}</dd></div><div><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">Created</dt><dd className="mt-1 text-sm text-slate-800">{format(new Date(info.createdAt), 'MMMM d, yyyy')}</dd></div>{info.updatedAt && <div><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">Last updated</dt><dd className="mt-1 text-sm text-slate-800">{format(new Date(info.updatedAt), 'MMMM d, yyyy')}</dd></div>}</dl>
        </div>
      </Card>
      <p className="text-xs leading-5 text-slate-500">Organization settings are read-only because the backend does not currently expose organization-editing endpoints.</p>
    </div>
  );
}
