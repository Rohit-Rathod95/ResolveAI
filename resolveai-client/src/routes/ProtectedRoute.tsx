import {
  Navigate,
  Outlet,
  useNavigate,
  useLocation,
} from 'react-router-dom';

import { useAuth } from '../hooks/useAuth';
import { ROUTES } from '../config/routes';
import { PageLoader } from '../components/common/PageLoader';

export function ProtectedRoute() {

  const {
    isAuthenticated,
    isLoading,
    restoreError,
    retryRestore,
    logout,
  } = useAuth();

  const location = useLocation();
  const navigate = useNavigate();

  if (isLoading) {
    return <PageLoader />;
  }

  if (restoreError) {
    return (
      <main className="flex min-h-screen items-center justify-center bg-slate-50 p-6">
        <div className="max-w-md rounded-xl border border-amber-200 bg-white p-6 text-center shadow-sm">
          <h1 className="text-lg font-semibold text-slate-900">Could not verify your session</h1>
          <p role="alert" className="mt-2 text-sm text-slate-600">{restoreError}</p>
          <div className="mt-5 flex justify-center gap-3">
            <button type="button" onClick={retryRestore} className="rounded-lg bg-blue-600 px-4 py-2 text-sm font-semibold text-white hover:bg-blue-700">Retry</button>
            <button type="button" onClick={() => { logout(); navigate(ROUTES.LOGIN, { replace: true }); }} className="rounded-lg border border-slate-200 px-4 py-2 text-sm font-semibold text-slate-700 hover:bg-slate-50">Sign out</button>
          </div>
        </div>
      </main>
    );
  }

  if (!isAuthenticated) {
    return (
      <Navigate
        to={ROUTES.LOGIN}
        state={{ from: location }}
        replace
      />
    );
  }

  return <Outlet />;
}