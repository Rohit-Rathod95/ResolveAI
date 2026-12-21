import { Navigate, Outlet } from 'react-router-dom';

import { useAuth } from '../hooks/useAuth';
import { ROUTES } from '../config/routes';
import { PageLoader } from '../components/common/PageLoader';

export function PublicRoute() {

  const {
    isAuthenticated,
    isLoading,
  } = useAuth();

  if (isLoading) {
    return <PageLoader />;
  }

  if (isAuthenticated) {
    return (
      <Navigate
        to={ROUTES.DASHBOARD}
        replace
      />
    );
  }

  return <Outlet />;
}