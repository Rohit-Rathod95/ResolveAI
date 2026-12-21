import { zodResolver } from '@hookform/resolvers/zod';
import { Eye, EyeOff, Headset, LoaderCircle } from 'lucide-react';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useLocation, useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { FormField } from '../../components/common/FormField';
import { Button } from '../../components/common/Button';
import { useAuth } from '../../hooks/useAuth';
import { ROUTES } from '../../config/routes';
import { getApiError } from '../../lib/api-error';

const schema = z.object({
  email: z.string().trim().email('Enter a valid email address.').max(256),
  password: z.string().min(1, 'Password is required.').max(128),
  organizationId: z.string().uuid('Enter a valid organization ID.'),
});

type Values = z.infer<typeof schema>;

function safeReturnPath(value: unknown): string {
  if (typeof value !== 'string' || !value.startsWith('/') || value.startsWith('//')) {
    return ROUTES.DASHBOARD;
  }
  if (value === ROUTES.LOGIN || value === ROUTES.REGISTER) return ROUTES.DASHBOARD;
  return value;
}

export function LoginPage() {
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [showPassword, setShowPassword] = useState(false);
  const [serverError, setServerError] = useState('');
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Values>({
    resolver: zodResolver(schema),
    defaultValues: { email: '', password: '', organizationId: '' },
  });

  const submit = handleSubmit(async (values) => {
    setServerError('');
    try {
      await login(values);
      const state = location.state as { from?: { pathname?: unknown } } | null;
      navigate(safeReturnPath(state?.from?.pathname), { replace: true });
    } catch (error) {
      setServerError(getApiError(error));
    }
  });

  return (
    <main className="grid min-h-screen bg-slate-50 lg:grid-cols-[1fr_480px]">
      <aside className="hidden flex-col justify-between bg-slate-900 p-12 text-white lg:flex">
        <Brand />
        <div className="max-w-xl pb-16">
          <p className="text-sm font-semibold uppercase tracking-[0.16em] text-blue-300">Customer support, organized</p>
          <h1 className="mt-4 text-4xl font-semibold leading-tight tracking-tight">Resolve every conversation with clarity.</h1>
          <p className="mt-5 max-w-lg text-base leading-7 text-slate-300">A focused workspace for support teams to manage requests, collaborate, and keep customers informed.</p>
        </div>
        <p className="text-xs text-slate-400">ResolveAI · Support operations</p>
      </aside>
      <section className="flex items-center justify-center px-5 py-12 sm:px-10">
        <div className="w-full max-w-sm">
          <div className="mb-9 lg:hidden"><Brand /></div>
          <h2 className="text-2xl font-semibold tracking-tight text-slate-900">Welcome back</h2>
          <p className="mt-2 text-sm text-slate-500">Sign in to your organization workspace.</p>
          <form className="mt-8 space-y-5" onSubmit={(event) => void submit(event)}>
            <FormField label="Work email" type="email" autoComplete="email" placeholder="you@company.com" {...register('email')} error={errors.email?.message} />
            <FormField
              label="Password"
              type={showPassword ? 'text' : 'password'}
              autoComplete="current-password"
              placeholder="Your password"
              {...register('password')}
              error={errors.password?.message}
              trailing={<button type="button" onClick={() => setShowPassword((value) => !value)} aria-label={showPassword ? 'Hide password' : 'Show password'} className="absolute inset-y-0 right-0 flex items-center px-3 text-slate-400 hover:text-slate-700">{showPassword ? <EyeOff size={17} /> : <Eye size={17} />}</button>}
            />
            <FormField label="Organization ID" placeholder="xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx" {...register('organizationId')} error={errors.organizationId?.message} hint="Use the ID provided by your organization administrator." />
            {serverError && <p role="alert" className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{serverError}</p>}
            <Button type="submit" className="w-full" disabled={isSubmitting} icon={isSubmitting ? <LoaderCircle size={16} className="animate-spin" /> : undefined}>
              {isSubmitting ? 'Signing in…' : 'Sign in'}
            </Button>
          </form>
          <p className="mt-6 text-center text-sm text-slate-500">New to ResolveAI? <Link className="font-semibold text-blue-700 hover:text-blue-800" to={ROUTES.REGISTER}>Create an organization</Link></p>
        </div>
      </section>
    </main>
  );
}

function Brand() {
  return <div className="flex items-center gap-2.5"><span className="flex h-9 w-9 items-center justify-center rounded-xl bg-blue-600 text-white"><Headset size={20} /></span><span className="text-lg font-semibold tracking-tight">ResolveAI</span></div>;
}
