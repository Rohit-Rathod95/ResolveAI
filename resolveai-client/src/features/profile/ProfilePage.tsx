import { Building2, CircleUserRound, ShieldCheck } from 'lucide-react';
import { Card } from '../../components/common/Card';
import { useAuth } from '../../hooks/useAuth';

export function ProfilePage() {
  const { user } = useAuth();
  if (!user) return null;
  const fields = [
    { label: 'Full name', value: user.fullName || 'Not provided by the current profile endpoint' },
    { label: 'Email', value: user.email || 'Not provided by the current profile endpoint' },
    { label: 'User ID', value: user.userId },
    { label: 'Organization ID', value: user.organizationId },
  ];

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <div><p className="text-sm font-medium text-blue-700">Account</p><h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">Profile</h1><p className="mt-2 text-sm text-slate-500">Your account identity and workspace access.</p></div>
      <Card className="overflow-hidden">
        <div className="flex items-center gap-4 border-b border-slate-100 bg-slate-50/80 p-6"><span className="flex h-14 w-14 items-center justify-center rounded-full bg-blue-100 text-blue-700"><CircleUserRound size={28} /></span><div><h2 className="text-lg font-semibold text-slate-900">{user.fullName || 'Account profile'}</h2><p className="text-sm text-slate-500">{user.email || 'Profile details are limited to the authenticated session.'}</p></div></div>
        <dl className="grid gap-x-8 gap-y-5 p-6 sm:grid-cols-2">{fields.map((field) => <div key={field.label}><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">{field.label}</dt><dd className="mt-1 break-all text-sm text-slate-800">{field.value}</dd></div>)}<div><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">Role</dt><dd className="mt-1 inline-flex items-center gap-1.5 text-sm font-medium text-slate-800"><ShieldCheck size={15} className="text-blue-600" />{user.role}</dd></div><div><dt className="text-xs font-semibold uppercase tracking-wide text-slate-500">Workspace</dt><dd className="mt-1 inline-flex items-center gap-1.5 text-sm text-slate-800"><Building2 size={15} className="text-slate-400" />{user.organizationId.slice(0, 8)}</dd></div></dl>
      </Card>
      <p className="text-xs leading-5 text-slate-500">Profile editing and password management are not available in the current API.</p>
    </div>
  );
}
