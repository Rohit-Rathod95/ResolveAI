import type { InputHTMLAttributes, ReactNode } from 'react';

interface FormFieldProps extends InputHTMLAttributes<HTMLInputElement> {
  label: string;
  error?: string;
  hint?: string;
  trailing?: ReactNode;
}

export function FormField({
  label,
  error,
  hint,
  trailing,
  className = '',
  id,
  ...props
}: FormFieldProps) {
  const inputId = id ?? props.name;
  return (
    <div className="space-y-1.5">
      <label htmlFor={inputId} className="block text-sm font-medium text-slate-700">
        {label}
      </label>
      <div className="relative">
        <input
          id={inputId}
          aria-invalid={Boolean(error)}
          aria-describedby={error ? `${inputId}-error` : hint ? `${inputId}-hint` : undefined}
          className={`h-11 w-full rounded-lg border bg-white px-3 text-sm text-slate-900 outline-none transition placeholder:text-slate-400 focus:border-blue-500 focus:ring-2 focus:ring-blue-100 disabled:bg-slate-50 ${error ? 'border-red-300' : 'border-slate-200'} ${trailing ? 'pr-11' : ''} ${className}`}
          {...props}
        />
        {trailing}
      </div>
      {error && <p id={`${inputId}-error`} className="text-sm text-red-600">{error}</p>}
      {!error && hint && <p id={`${inputId}-hint`} className="text-xs text-slate-500">{hint}</p>}
    </div>
  );
}
