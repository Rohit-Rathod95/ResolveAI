import { zodResolver } from '@hookform/resolvers/zod';
import { Check, Copy, Eye, EyeOff, Headset, LoaderCircle } from 'lucide-react';
import { useEffect, useState } from 'react';
import { useForm } from 'react-hook-form';
import { Link, useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { Button } from '../../components/common/Button';
import { FormField } from '../../components/common/FormField';
import { ROUTES } from '../../config/routes';
import { getApiError } from '../../lib/api-error';
import { useAuth } from '../../hooks/useAuth';
import type { AuthResponse } from '../../types/auth';

const schema = z.object({
  organizationName: z.string().trim().min(2, 'Use at least 2 characters.').max(150),
  fullName: z.string().trim().min(2, 'Use at least 2 characters.').max(150),
  email: z.string().trim().email('Enter a valid email address.').max(256),
  password: z.string().min(12, 'Use at least 12 characters.').max(128),
});

type Values = z.infer<typeof schema>;

export function RegisterPage() {
  const { register: registerOrganization, isAuthenticated } = useAuth();
  const navigate = useNavigate();
  const [result, setResult] = useState<AuthResponse | null>(null);
  const [registrationInProgress, setRegistrationInProgress] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [serverError, setServerError] = useState('');
  const [copied, setCopied] = useState(false);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Values>({
    resolver: zodResolver(schema),
    defaultValues: { organizationName: '', fullName: '', email: '', password: '' },
  });

  useEffect(() => {
    if (isAuthenticated && !result && !registrationInProgress) {
      navigate(ROUTES.DASHBOARD, { replace: true });
    }
  }, [isAuthenticated, navigate, registrationInProgress, result]);

  const submit = handleSubmit(async (values) => {
    setServerError('');
    setRegistrationInProgress(true);
    try {
      setResult(await registerOrganization(values));
      setRegistrationInProgress(false);
    } catch (error) {
      setRegistrationInProgress(false);
      setServerError(getApiError(error));
    }
  });

  const copyId = async () => {
    if (!result) return;
    try {
      await navigator.clipboard.writeText(result.organizationId);
      setCopied(true);
      window.setTimeout(() => setCopied(false), 1800);
    } catch {
      setServerError('Clipboard access is unavailable. Select and copy the organization ID manually.');
    }
  };

  return (
    <main className="flex min-h-screen items-center justify-center bg-slate-50 px-5 py-10">
      <section className="w-full max-w-lg rounded-2xl border border-slate-200 bg-white p-6 shadow-sm sm:p-9">
        <Link to={ROUTES.LOGIN} className="mb-8 inline-flex items-center gap-2.5 text-lg font-semibold tracking-tight text-slate-900"><span className="flex h-9 w-9 items-center justify-center rounded-xl bg-blue-600 text-white"><Headset size={20} /></span>ResolveAI</Link>
        {result ? (
          <div>
            <span className="mb-5 flex h-11 w-11 items-center justify-center rounded-full bg-emerald-50 text-emerald-600"><Check size={22} /></span>
            <h1 className="text-2xl font-semibold tracking-tight text-slate-900">Organization created</h1>
            <p className="mt-2 text-sm leading-6 text-slate-500">Save this organization ID. Members need it to sign in to this workspace.</p>
            <div className="mt-6 rounded-xl border border-slate-200 bg-slate-50 p-4">
              <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">Organization ID</p>
              <div className="mt-2 flex items-center gap-2">
                <code className="min-w-0 flex-1 break-all text-sm text-slate-800">{result.organizationId}</code>
                <Button variant="secondary" onClick={() => void copyId()} icon={copied ? <Check size={15} /> : <Copy size={15} />}>{copied ? 'Copied' : 'Copy'}</Button>
              </div>
            </div>
            {serverError && <p role="status" className="mt-3 text-sm text-amber-700">{serverError}</p>}
            <Button className="mt-6 w-full" onClick={() => navigate(ROUTES.DASHBOARD, { replace: true })}>Continue to dashboard</Button>
          </div>
        ) : (
          <>
            <h1 className="text-2xl font-semibold tracking-tight text-slate-900">Create your organization</h1>
            <p className="mt-2 text-sm text-slate-500">Start a ResolveAI workspace and become its administrator.</p>
            <form className="mt-7 space-y-4" onSubmit={(event) => void submit(event)}>
              <FormField label="Organization name" autoComplete="organization" placeholder="Acme Support" {...register('organizationName')} error={errors.organizationName?.message} />
              <FormField label="Your full name" autoComplete="name" placeholder="Jordan Lee" {...register('fullName')} error={errors.fullName?.message} />
              <FormField label="Work email" type="email" autoComplete="email" placeholder="you@company.com" {...register('email')} error={errors.email?.message} />
              <FormField label="Password" type={showPassword ? 'text' : 'password'} autoComplete="new-password" placeholder="At least 12 characters" {...register('password')} error={errors.password?.message} hint="Use 12–128 characters." trailing={<button type="button" onClick={() => setShowPassword((value) => !value)} aria-label={showPassword ? 'Hide password' : 'Show password'} className="absolute inset-y-0 right-0 flex items-center px-3 text-slate-400 hover:text-slate-700">{showPassword ? <EyeOff size={17} /> : <Eye size={17} />}</button>} />
              {serverError && <p role="alert" className="rounded-lg border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">{serverError}</p>}
              <Button type="submit" className="w-full" disabled={isSubmitting} icon={isSubmitting ? <LoaderCircle size={16} className="animate-spin" /> : undefined}>{isSubmitting ? 'Creating organization…' : 'Create organization'}</Button>
            </form>
            <p className="mt-6 text-center text-sm text-slate-500">Already have an account? <Link to={ROUTES.LOGIN} className="font-semibold text-blue-700">Sign in</Link></p>
          </>
        )}
      </section>
    </main>
  );
}
