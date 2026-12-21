import { LoaderCircle } from 'lucide-react';

export function PageLoader() {
  return (
    <div className="flex min-h-screen flex-col
      items-center justify-center gap-4 bg-slate-50">

      <LoaderCircle
        className="h-10 w-10 animate-spin text-blue-600"
      />

      <p className="text-sm text-slate-500">
        Loading ResolveAI...
      </p>

    </div>
  );
}