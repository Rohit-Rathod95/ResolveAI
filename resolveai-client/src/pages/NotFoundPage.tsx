import { Link } from 'react-router-dom';
import { ROUTES } from '../config/routes';

export function NotFoundPage() {
  return (
    <main className="flex min-h-screen flex-col
      items-center justify-center bg-slate-50">

      <h1 className="text-6xl font-bold text-slate-900">
        404
      </h1>

      <p className="mt-4 text-slate-500">
        The requested page does not exist.
      </p>

      <Link
        to={ROUTES.HOME}
        className="mt-6 rounded-lg bg-blue-600
          px-5 py-3 text-white"
      >
        Return Home
      </Link>

    </main>
  );
}