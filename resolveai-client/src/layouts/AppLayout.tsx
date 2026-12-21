import {
  Building2,
  ChevronLeft,
  ChevronRight,
  CircleUserRound,
  LayoutDashboard,
  LogOut,
  Menu,
  Plus,
  Ticket as TicketIcon,
  Users,
  X,
} from 'lucide-react';
import { useMemo, useState } from 'react';
import { Link, NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { ROUTES } from '../config/routes';
import { useAuth } from '../hooks/useAuth';

interface NavigationItem {
  label: string;
  path: string;
  icon: typeof LayoutDashboard;
}

export function AppLayout() {
  const { user, logout } = useAuth();
  const location = useLocation();
  const navigate = useNavigate();
  const [collapsed, setCollapsed] = useState(false);
  const [mobileOpen, setMobileOpen] = useState(false);
  const role = user?.role ?? 'Customer';
  const items: NavigationItem[] = useMemo(() => [
    { label: 'Dashboard', path: ROUTES.DASHBOARD, icon: LayoutDashboard },
    { label: role === 'Customer' ? 'My Tickets' : 'Tickets', path: ROUTES.TICKETS, icon: TicketIcon },
    { label: 'Create Ticket', path: ROUTES.CREATE_TICKET, icon: Plus },
    ...(role === 'Admin' ? [
      { label: 'Members', path: ROUTES.MEMBERS, icon: Users },
      { label: 'Organization', path: ROUTES.ORGANIZATION, icon: Building2 },
    ] : []),
    { label: 'Profile', path: ROUTES.PROFILE, icon: CircleUserRound },
  ], [role]);
  const activeLabel = items.find((item) => location.pathname === item.path)?.label
    ?? (location.pathname.startsWith('/tickets/') ? 'Ticket details' : 'Workspace');
  const displayName = user?.fullName || user?.email || 'Workspace user';
  const initials = displayName.split(/[ .@_-]/).filter(Boolean).slice(0, 2).map((part) => part[0]?.toUpperCase()).join('') || 'U';

  const closeMobile = () => setMobileOpen(false);

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      {mobileOpen && <button aria-label="Close navigation" onClick={closeMobile} className="fixed inset-0 z-30 bg-slate-950/40 lg:hidden" />}
      <aside className={`fixed inset-y-0 left-0 z-40 flex flex-col border-r border-slate-200 bg-white transition-all duration-200 lg:translate-x-0 ${collapsed ? 'w-[76px]' : 'w-64'} ${mobileOpen ? 'translate-x-0' : '-translate-x-full'} lg:transform-none`}>
        <div className={`flex h-16 items-center border-b border-slate-100 px-4 ${collapsed ? 'justify-center' : 'justify-between'}`}>
          <Link to={ROUTES.DASHBOARD} className="flex items-center gap-2.5" onClick={closeMobile}>
            <span className="flex h-9 w-9 shrink-0 items-center justify-center rounded-xl bg-blue-600 text-white"><TicketIcon size={19} /></span>
            {!collapsed && <span className="text-base font-bold tracking-tight text-slate-900">ResolveAI</span>}
          </Link>
          <button className="rounded-md p-1.5 text-slate-400 hover:bg-slate-100 lg:hidden" aria-label="Close navigation" onClick={closeMobile}><X size={18} /></button>
        </div>
        {!collapsed && <div className="px-4 pb-3 pt-5"><p className="truncate text-xs font-semibold uppercase tracking-wider text-slate-400">Workspace</p></div>}
        <nav className="flex-1 space-y-1 px-3" aria-label="Main navigation">
          {items.map(({ label, path, icon: Icon }) => (
            <NavLink
              key={path}
              to={path}
              title={collapsed ? label : undefined}
              onClick={closeMobile}
              className={({ isActive }) => `flex h-10 items-center gap-3 rounded-lg px-3 text-sm font-medium transition-colors ${isActive ? 'bg-blue-50 text-blue-700' : 'text-slate-600 hover:bg-slate-100 hover:text-slate-900'} ${collapsed ? 'justify-center px-0' : ''}`}
            >
              <Icon size={18} className="shrink-0" />
              {!collapsed && <span>{label}</span>}
            </NavLink>
          ))}
        </nav>
        {!collapsed && (
          <div className="mx-3 mb-4 rounded-xl bg-slate-50 p-3">
            <div className="flex items-center gap-2.5">
              <span className="flex h-8 w-8 items-center justify-center rounded-full bg-blue-100 text-xs font-bold text-blue-700">{initials}</span>
              <div className="min-w-0"><p className="truncate text-sm font-semibold text-slate-800">{displayName}</p><p className="text-xs text-slate-500">{role}</p></div>
            </div>
          </div>
        )}
        <button className="hidden h-10 items-center justify-center border-t border-slate-100 text-slate-400 hover:bg-slate-50 hover:text-slate-700 lg:flex" title={collapsed ? 'Expand sidebar' : 'Collapse sidebar'} onClick={() => setCollapsed((value) => !value)}>
          {collapsed ? <ChevronRight size={17} /> : <ChevronLeft size={17} />}
        </button>
      </aside>

      <div className={`min-h-screen transition-[padding] duration-200 ${collapsed ? 'lg:pl-[76px]' : 'lg:pl-64'}`}>
        <header className="sticky top-0 z-20 flex h-16 items-center justify-between border-b border-slate-200 bg-white/95 px-4 backdrop-blur sm:px-7">
          <div className="flex min-w-0 items-center gap-3">
            <button aria-label="Open navigation" className="rounded-lg p-2 text-slate-600 hover:bg-slate-100 lg:hidden" onClick={() => setMobileOpen(true)}><Menu size={19} /></button>
            <div className="flex min-w-0 items-center gap-2 text-sm"><span className="hidden text-slate-400 sm:inline">Workspace</span><span className="hidden text-slate-300 sm:inline">/</span><span className="truncate font-semibold text-slate-800">{activeLabel}</span></div>
          </div>
          <div className="flex items-center gap-2">
            <span className="hidden rounded-full bg-slate-100 px-2.5 py-1 text-xs font-medium text-slate-600 sm:inline-flex">{role}</span>
            <button onClick={() => navigate(ROUTES.PROFILE)} aria-label="Open profile" className="flex h-9 w-9 items-center justify-center rounded-full bg-blue-100 text-xs font-bold text-blue-700 hover:ring-2 hover:ring-blue-200">{initials}</button>
            <button onClick={() => { logout(); navigate(ROUTES.LOGIN, { replace: true }); }} className="inline-flex h-9 items-center gap-2 rounded-lg px-2 text-sm font-medium text-slate-600 hover:bg-slate-100 hover:text-slate-900" aria-label="Sign out"><LogOut size={17} /><span className="hidden sm:inline">Sign out</span></button>
          </div>
        </header>
        <main className="mx-auto w-full max-w-[1440px] px-4 py-6 sm:px-7 sm:py-8"><Outlet /></main>
      </div>
    </div>
  );
}
