import { ShieldAlert } from 'lucide-react';
import { Link } from 'react-router-dom';

import { ROUTES } from '../config/routes';

export function UnauthorizedPage() {
  return (
    <main className="flex min-h-screen items-center
      justify-center bg-slate-50 p-6">

      <div className="max-w-md text-center">

        <ShieldAlert
          className="mx-auto h-16 w-16 text-red-500"
        />

        <h1 className="mt-6 text-5xl font-bold
          text-slate-900">
          403
        </h1>

        <h2 className="mt-3 text-xl font-semibold">
          Access Denied
        </h2>

        <p className="mt-3 text-slate-500">
          You do not have permission to access
          this page.
        </p>

        <Link
          to={ROUTES.DASHBOARD}
          className="mt-6 inline-block rounded-lg
            bg-blue-600 px-5 py-3 text-white
            hover:bg-blue-700"
        >
          Back to Dashboard
        </Link>

      </div>
    </main>
  );
}