import { zodResolver } from '@hookform/resolvers/zod';
import { ArrowLeft, LoaderCircle } from 'lucide-react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { Button } from '../../components/common/Button';
import { Card } from '../../components/common/Card';
import { FormField } from '../../components/common/FormField';
import { ROUTES, ticketDetailsPath } from '../../config/routes';
import { useAuth } from '../../hooks/useAuth';
import { ticketsApi } from '../../api/tickets.api';
import { getApiError } from '../../lib/api-error';
import { toast } from 'sonner';

const schema = z.object({
  title: z.string().trim().min(5, 'Use at least 5 characters.').max(250, 'Use no more than 250 characters.'),
  description: z.string().trim().min(10, 'Use at least 10 characters.').max(5000, 'Use no more than 5,000 characters.'),
});
type Values = z.infer<typeof schema>;

export function CreateTicketPage() {
  const { user } = useAuth();
  const queryClient = useQueryClient();
  const navigate = useNavigate();
  const mutation = useMutation({
    mutationFn: ticketsApi.create,
    onSuccess: async (ticket) => {
      await queryClient.invalidateQueries({ queryKey: ['tickets', user?.organizationId] });
      toast.success('Ticket created');
      navigate(ticketDetailsPath(ticket.id));
    },
  });
  const { register, handleSubmit, formState: { errors, isSubmitting } } = useForm<Values>({
    resolver: zodResolver(schema),
    defaultValues: { title: '', description: '' },
  });
  const submit = handleSubmit(async (values) => {
    try { await mutation.mutateAsync(values); }
    catch { /* Mutation error is rendered below. */ }
  });

  return (
    <div className="mx-auto max-w-3xl space-y-6">
      <div><button type="button" onClick={() => navigate(ROUTES.TICKETS)} className="inline-flex items-center gap-1.5 text-sm font-medium text-slate-500 hover:text-slate-800"><ArrowLeft size={16} /> Back to tickets</button><h1 className="mt-4 text-2xl font-semibold tracking-tight text-slate-900">Create a ticket</h1><p className="mt-2 text-sm text-slate-500">Describe the issue so the support team can help.</p></div>
      <Card className="p-5 sm:p-7">
        <form className="space-y-6" onSubmit={(event) => void submit(event)}>
          <FormField label="Subject" placeholder="Briefly summarize the issue" maxLength={250} {...register('title')} error={errors.title?.message} />
          <div className="space-y-1.5">
            <label htmlFor="description" className="block text-sm font-medium text-slate-700">Description</label>
            <textarea id="description" rows={8} maxLength={5000} placeholder="Include relevant details and what you have tried…" {...register('description')} aria-invalid={Boolean(errors.description)} className={`w-full resize-y rounded-lg border bg-white px-3 py-3 text-sm outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100 ${errors.description ? 'border-red-300' : 'border-slate-200'}`} />
            {errors.description && <p className="text-sm text-red-600">{errors.description.message}</p>}
            <p className="text-xs text-slate-500">10–5,000 characters. Do not include passwords or other sensitive information.</p>
          </div>
          {mutation.isError && <p role="alert" className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{getApiError(mutation.error)}</p>}
          <div className="flex justify-end gap-3 border-t border-slate-100 pt-5">
            <Button variant="secondary" onClick={() => navigate(ROUTES.TICKETS)}>Cancel</Button>
            <Button type="submit" disabled={isSubmitting || mutation.isPending} icon={mutation.isPending ? <LoaderCircle size={16} className="animate-spin" /> : undefined}>{mutation.isPending ? 'Creating…' : 'Create ticket'}</Button>
          </div>
        </form>
      </Card>
    </div>
  );
}
