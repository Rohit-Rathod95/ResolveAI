import { zodResolver } from '@hookform/resolvers/zod';
import { format } from 'date-fns';
import { LoaderCircle, Plus, Search, UserCheck, UserX } from 'lucide-react';
import { useMemo, useState } from 'react';
import { useForm } from 'react-hook-form';
import { z } from 'zod';
import { membersApi } from '../../api/members.api';
import { Button } from '../../components/common/Button';
import { Card } from '../../components/common/Card';
import { EmptyState, ErrorState, Skeleton } from '../../components/common/Feedback';
import { FormField } from '../../components/common/FormField';
import { SelectField } from '../../components/common/SelectField';
import { useAuth } from '../../hooks/useAuth';
import { useMembers } from '../../hooks/useResolveQueries';
import { getApiError } from '../../lib/api-error';
import { UserRoleValue, type Member } from '../../types/member';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';

const createSchema = z.object({
  fullName: z.string().trim().min(2, 'Use at least 2 characters.').max(150),
  email: z.string().trim().email('Enter a valid email address.').max(256),
  password: z.string().min(12, 'Use at least 12 characters.').max(128),
  role: z.enum(['1', '2', '3']),
});
type MemberFormValues = z.infer<typeof createSchema>;

const roleOptions = [
  { value: UserRoleValue.Customer, label: 'Customer' },
  { value: UserRoleValue.Agent, label: 'Agent' },
  { value: UserRoleValue.Admin, label: 'Admin' },
];

export function MembersPage() {
  const { user } = useAuth();
  const client = useQueryClient();
  const membersQuery = useMembers();
  const [search, setSearch] = useState('');
  const [roleFilter, setRoleFilter] = useState('');
  const [formError, setFormError] = useState('');
  const members = useMemo(() => (membersQuery.data ?? []).filter((member) => {
    const matchesText = `${member.fullName} ${member.email}`.toLowerCase().includes(search.trim().toLowerCase());
    return matchesText && (!roleFilter || member.role === roleFilter);
  }), [membersQuery.data, search, roleFilter]);
  const activeAdmins = (membersQuery.data ?? []).filter((member) => member.role === 'Admin' && member.isActive && member.isUserActive).length;
  const invalidate = async () => client.invalidateQueries({ queryKey: ['members', user?.organizationId] });
  const createMutation = useMutation({
    mutationFn: membersApi.create,
    onSuccess: async () => { await invalidate(); toast.success('Member created'); },
  });
  const roleMutation = useMutation({
    mutationFn: ({ membershipId, role }: { membershipId: string; role: number }) => membersApi.changeRole(membershipId, { role }),
    onSuccess: async () => { await invalidate(); toast.success('Member role updated'); },
  });
  const activateMutation = useMutation({
    mutationFn: membersApi.activate,
    onSuccess: async () => { await invalidate(); toast.success('Member activated'); },
  });
  const deactivateMutation = useMutation({
    mutationFn: membersApi.deactivate,
    onSuccess: async () => { await invalidate(); toast.success('Member deactivated'); },
  });
  const { register, handleSubmit, reset, formState: { errors } } = useForm<MemberFormValues>({
    resolver: zodResolver(createSchema),
    defaultValues: { fullName: '', email: '', password: '', role: '2' },
  });

  const createMember = handleSubmit(async (values) => {
    setFormError('');
    try {
      await createMutation.mutateAsync({ ...values, role: Number(values.role) });
      reset({ fullName: '', email: '', password: '', role: '2' });
    } catch (error) {
      setFormError(getApiError(error));
    }
  });

  const changeRole = (member: Member, role: string) => {
    if (!role || member.userId === user?.userId || member.role === role) return;
    if (member.role === 'Admin' && role !== '3' && activeAdmins <= 1) {
      setFormError('The organization must have at least one active administrator.');
      return;
    }
    if (!window.confirm(`Change ${member.fullName}'s role to ${role === '3' ? 'Admin' : role === '2' ? 'Agent' : 'Customer'}?`)) return;
    setFormError('');
    void roleMutation.mutateAsync({ membershipId: member.membershipId, role: Number(role) }).catch((error: unknown) => setFormError(getApiError(error)));
  };

  const toggleMember = (member: Member) => {
    const isActive = member.isActive && member.isUserActive;
    if (member.userId === user?.userId) return;
    if (isActive && member.role === 'Admin' && activeAdmins <= 1) {
      setFormError('The organization must have at least one active administrator.');
      return;
    }
    const action = isActive ? 'deactivate' : 'activate';
    if (!window.confirm(`${action === 'activate' ? 'Activate' : 'Deactivate'} ${member.fullName}?`)) return;
    setFormError('');
    const mutation = isActive ? deactivateMutation : activateMutation;
    void mutation.mutateAsync(member.membershipId).catch((error: unknown) => setFormError(getApiError(error)));
  };

  const isActing = roleMutation.isPending || activateMutation.isPending || deactivateMutation.isPending;
  const mutationError = createMutation.error;

  return (
    <div className="space-y-7">
      <div><p className="text-sm font-medium text-blue-700">Administration</p><h1 className="mt-1 text-2xl font-semibold tracking-tight text-slate-900">Members</h1><p className="mt-2 text-sm text-slate-500">Manage people and their access to this organization.</p></div>
      <Card className="p-5 sm:p-6">
        <div className="flex items-center gap-2"><Plus size={17} className="text-blue-600" /><h2 className="font-semibold text-slate-900">Add a member</h2></div>
        <form className="mt-5 grid gap-4 sm:grid-cols-2" onSubmit={(event) => void createMember(event)}>
          <FormField label="Full name" autoComplete="name" {...register('fullName')} error={errors.fullName?.message} />
          <FormField label="Email" type="email" autoComplete="email" {...register('email')} error={errors.email?.message} />
          <FormField label="Temporary password" type="password" autoComplete="new-password" {...register('password')} error={errors.password?.message} hint="12–128 characters. Share securely; this password is not shown again." />
          <SelectField label="Role" {...register('role')} error={errors.role?.message}><option value="1">Customer</option><option value="2">Agent</option><option value="3">Admin</option></SelectField>
          {(formError || (mutationError && createMutation.isError)) && <p role="alert" className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700 sm:col-span-2">{formError || getApiError(mutationError)}</p>}
          <div className="sm:col-span-2 sm:text-right"><Button type="submit" disabled={createMutation.isPending} icon={createMutation.isPending ? <LoaderCircle size={16} className="animate-spin" /> : <Plus size={16} />}>{createMutation.isPending ? 'Adding member…' : 'Add member'}</Button></div>
        </form>
      </Card>
      <Card className="overflow-hidden">
        <div className="flex flex-col gap-3 border-b border-slate-100 p-4 sm:flex-row">
          <label className="relative min-w-0 flex-1"><span className="sr-only">Search members</span><Search size={16} className="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400" /><input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Search name or email" className="h-11 w-full rounded-lg border border-slate-200 pl-9 pr-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100" /></label>
          <div className="sm:w-52"><SelectField label="Role" value={roleFilter} onChange={(event) => setRoleFilter(event.target.value)}><option value="">All roles</option><option>Admin</option><option>Agent</option><option>Customer</option></SelectField></div>
        </div>
        {membersQuery.isError ? <div className="p-5"><ErrorState message={getApiError(membersQuery.error)} onRetry={() => void membersQuery.refetch()} /></div>
          : membersQuery.isLoading ? <div className="space-y-3 p-5">{Array.from({ length: 4 }, (_, index) => <Skeleton className="h-14 w-full" key={index} />)}</div>
            : members.length ? <div className="overflow-x-auto"><table className="w-full min-w-[820px] text-left text-sm">
              <thead className="border-b border-slate-100 bg-slate-50 text-xs uppercase tracking-wide text-slate-500"><tr><th className="px-5 py-3">Member</th><th className="px-4 py-3">Role</th><th className="px-4 py-3">Status</th><th className="px-4 py-3">Joined</th><th className="px-5 py-3 text-right">Actions</th></tr></thead>
              <tbody className="divide-y divide-slate-100">{members.map((member) => {
                const self = member.userId === user?.userId;
                const active = member.isActive && member.isUserActive;
                const lastAdmin = member.role === 'Admin' && active && activeAdmins <= 1;
                return <tr key={member.membershipId} className="hover:bg-slate-50/60">
                  <td className="px-5 py-4"><p className="font-semibold text-slate-800">{member.fullName}{self && <span className="ml-2 text-xs font-medium text-slate-400">You</span>}</p><p className="mt-1 text-xs text-slate-500">{member.email}</p></td>
                  <td className="px-4 py-4"><select aria-label={`Role for ${member.fullName}`} value={String(roleOptions.find((option) => option.label === member.role)?.value ?? '')} disabled={self || lastAdmin || isActing} onChange={(event) => changeRole(member, event.target.value)} className="h-9 rounded-lg border border-slate-200 bg-white px-2 text-sm disabled:bg-slate-50 disabled:text-slate-500">{roleOptions.map((option) => <option value={option.value} key={option.value}>{option.label}</option>)}</select></td>
                  <td className="px-4 py-4"><span className={`rounded-full px-2.5 py-1 text-xs font-semibold ${active ? 'bg-emerald-50 text-emerald-700' : 'bg-slate-100 text-slate-600'}`}>{active ? 'Active' : member.isUserActive ? 'Inactive' : 'User disabled'}</span></td>
                  <td className="px-4 py-4 text-slate-500">{format(new Date(member.joinedAt), 'MMM d, yyyy')}</td>
                  <td className="px-5 py-4 text-right"><Button variant="secondary" className="min-h-9 px-3" disabled={self || lastAdmin || isActing || (!active && !member.isUserActive)} onClick={() => toggleMember(member)} icon={active ? <UserX size={15} /> : <UserCheck size={15} />}>{active ? 'Deactivate' : 'Activate'}</Button></td>
                </tr>;
              })}</tbody>
            </table></div>
              : <div className="p-5"><EmptyState title="No members found" description="Try a different search or role filter." /></div>}
      </Card>
      <p className="text-xs leading-5 text-slate-500">Role and membership changes take effect immediately. You cannot modify your own membership; the organization must retain at least one active administrator.</p>
    </div>
  );
}
