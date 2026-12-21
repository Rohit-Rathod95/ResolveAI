import { lazy, Suspense } from 'react';
import { Navigate, Route, Routes } from 'react-router-dom';
import { AppLayout } from '../layouts/AppLayout';
import { ROUTES } from '../config/routes';
import { NotFoundPage } from '../pages/NotFoundPage';
import { UnauthorizedPage } from '../pages/UnauthorizedPage';
import { ProtectedRoute } from './ProtectedRoute';
import { PublicRoute } from './PublicRoute';
import { RoleRoute } from './RoleRoute';
import { PageLoader } from '../components/common/PageLoader';

const LoginPage = lazy(() => import('../features/auth/LoginPage').then((module) => ({ default: module.LoginPage })));
const RegisterPage = lazy(() => import('../features/auth/RegisterPage').then((module) => ({ default: module.RegisterPage })));
const DashboardPage = lazy(() => import('../features/dashboard/DashboardPage').then((module) => ({ default: module.DashboardPage })));
const MembersPage = lazy(() => import('../features/members/MembersPage').then((module) => ({ default: module.MembersPage })));
const OrganizationPage = lazy(() => import('../features/organizations/OrganizationPage').then((module) => ({ default: module.OrganizationPage })));
const CreateTicketPage = lazy(() => import('../features/tickets/CreateTicketPage').then((module) => ({ default: module.CreateTicketPage })));
const TicketDetailsPage = lazy(() => import('../features/tickets/TicketDetailsPage').then((module) => ({ default: module.TicketDetailsPage })));
const TicketsPage = lazy(() => import('../features/tickets/TicketsPage').then((module) => ({ default: module.TicketsPage })));
const ProfilePage = lazy(() => import('../features/profile/ProfilePage').then((module) => ({ default: module.ProfilePage })));

export function AppRoutes() {
  return (
    <Suspense fallback={<PageLoader />}>
      <Routes>
        <Route element={<PublicRoute />}>
          <Route path={ROUTES.LOGIN} element={<LoginPage />} />
        </Route>
        <Route path={ROUTES.REGISTER} element={<RegisterPage />} />
        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route path={ROUTES.HOME} element={<Navigate to={ROUTES.DASHBOARD} replace />} />
            <Route path={ROUTES.DASHBOARD} element={<DashboardPage />} />
            <Route path={ROUTES.TICKETS} element={<TicketsPage />} />
            <Route path={ROUTES.CREATE_TICKET} element={<CreateTicketPage />} />
            <Route path={ROUTES.TICKET_DETAILS} element={<TicketDetailsPage />} />
            <Route path={ROUTES.PROFILE} element={<ProfilePage />} />
            <Route element={<RoleRoute allowedRoles={['Admin']} />}>
              <Route path={ROUTES.MEMBERS} element={<MembersPage />} />
              <Route path={ROUTES.ORGANIZATION} element={<OrganizationPage />} />
            </Route>
            <Route path={ROUTES.UNAUTHORIZED} element={<UnauthorizedPage />} />
          </Route>
        </Route>
        <Route path="*" element={<NotFoundPage />} />
      </Routes>
    </Suspense>
  );
}
