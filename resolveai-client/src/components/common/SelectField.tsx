import { useId } from 'react';
import type { ReactNode, SelectHTMLAttributes } from 'react';

interface SelectFieldProps extends SelectHTMLAttributes<HTMLSelectElement> {
  label: string;
  error?: string;
  children: ReactNode;
}

export function SelectField({ label, error, id, name, children, ...props }: SelectFieldProps) {
  const generatedId = useId();
  const selectId = id ?? name ?? generatedId;
  return (
    <div className="space-y-1.5">
      <label htmlFor={selectId} className="block text-sm font-medium text-slate-700">{label}</label>
      <select
        id={selectId}
        name={name}
        aria-describedby={error ? `${selectId}-error` : undefined}
        aria-invalid={Boolean(error)}
        className={`h-11 w-full rounded-lg border bg-white px-3 text-sm text-slate-800 outline-none focus:border-blue-500 focus:ring-2 focus:ring-blue-100 ${error ? 'border-red-300' : 'border-slate-200'}`}
        {...props}
      >
        {children}
      </select>
      {error && <p id={`${selectId}-error`} className="text-sm text-red-600">{error}</p>}
    </div>
  );
}
