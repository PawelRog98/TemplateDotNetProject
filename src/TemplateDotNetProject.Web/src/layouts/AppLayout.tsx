import { useEffect, type ReactNode } from "react";
import { Link, Outlet, useNavigate } from "react-router-dom";
import { authApi } from "../features/auth/api/authApi";
import { Permissions } from "../lib/permissions";
import { useAuthStore } from "../store/auth";
import { usePermissionsStore } from "../store/permissions";
import { Button } from "../components/ui/Button";
import { Badge } from "../components/ui/Card";

export function AppLayout() {
    const navigate = useNavigate();
    const user = useAuthStore((state) => state.user);
    const clearSession = useAuthStore((state) => state.clearSession);
    const clearPermissions = usePermissionsStore((state) => state.clear);
    const loadPermissions = usePermissionsStore((state) => state.load);
    const canViewUsers = usePermissionsStore((state) =>
        state.permissions.includes(Permissions.Users.View),
    );

    useEffect(() => {
        void loadPermissions();
    }, [loadPermissions]);

    async function handleLogout() {
        try {
            await authApi.logout();
        } catch {
            // Logging out locally must succeed even when the API call fails.
        } finally {
            clearSession();
            clearPermissions();
            navigate("/login", { replace: true });
        }
    }

    return (
        <div className="min-h-screen bg-slate-100">
            <header className="border-b border-slate-200 bg-white">
                <div className="mx-auto flex max-w-5xl flex-col gap-3 px-4 py-3 sm:flex-row sm:items-center sm:justify-between">
                    <div className="flex items-center gap-6">
                        <Link to="/" className="flex items-center gap-2">
                            <span className="grid h-8 w-8 place-items-center rounded-lg bg-brand-600 text-sm font-bold text-white">
                                T
                            </span>
                            <span className="text-sm font-bold text-slate-900">
                                TemplateDotNetProject
                            </span>
                        </Link>

                        <nav className="flex items-center gap-1 text-sm">
                            <NavItem to="/">Dashboard</NavItem>
                            <NavItem to="/profile">Profile</NavItem>
                            {canViewUsers && <NavItem to="/admin">Administration</NavItem>}
                        </nav>
                    </div>

                    <div className="flex items-center gap-3">
                        <div className="hidden text-right sm:block">
                            <p className="text-sm font-medium text-slate-900">
                                {user?.publicNick ?? "Account"}
                            </p>
                            <p className="text-xs text-slate-500">{user?.roleName ?? "Member"}</p>
                        </div>
                        {user?.roleName && <Badge tone="brand">{user.roleName}</Badge>}
                        <Button variant="secondary" onClick={handleLogout}>
                            Sign out
                        </Button>
                    </div>
                </div>
            </header>

            <main className="mx-auto max-w-5xl px-4 py-8">
                <Outlet />
            </main>
        </div>
    );
}

function NavItem({ to, children }: { to: string; children: ReactNode }) {
    return (
        <Link
            to={to}
            className="rounded-lg px-3 py-1.5 text-slate-600 transition-colors hover:bg-slate-100 hover:text-slate-900"
        >
            {children}
        </Link>
    );
}
