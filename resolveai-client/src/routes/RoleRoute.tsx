import { Navigate, Outlet } from 'react-router-dom';

import { useAuth } from '../hooks/useAuth';
import { ROUTES } from '../config/routes';

import type { UserRole } from '../types/auth';

interface RoleRouteProps {
  allowedRoles: readonly UserRole[];
}

export function RoleRoute({
  allowedRoles,
}: RoleRouteProps) {

  const { user } = useAuth();

  if (!user) {
    return (
      <Navigate
        to={ROUTES.LOGIN}
        replace
      />
    );
  }

  if (!allowedRoles.includes(user.role)) {
    return (
      <Navigate
        to={ROUTES.UNAUTHORIZED}
        replace
      />
    );
  }

  return <Outlet />;
}