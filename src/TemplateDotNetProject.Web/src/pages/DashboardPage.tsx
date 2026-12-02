import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { authApi } from "../features/auth/api/authApi";
import { getApiErrorMessage } from "../lib/api";
import { useAuthStore } from "../store/auth";
import { usePermissionsStore } from "../store/permissions";
import { Alert } from "../components/ui/Alert";
import { Badge, Card } from "../components/ui/Card";
import { PageSpinner } from "../components/ui/Spinner";

export function DashboardPage() {
    const user = useAuthStore((state) => state.user);
    const setUser = useAuthStore((state) => state.setUser);
    const permissions = usePermissionsStore((state) => state.permissions);
    const loadPermissions = usePermissionsStore((state) => state.load);

    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(!user);

    useEffect(() => {
        let cancelled = false;

        async function load() {
            try {
                if (!user) {
                    const profile = await authApi.getMe();
                    if (!cancelled) {
                        setUser(profile);
                    }
                }
            } catch (loadError) {
                if (!cancelled) {
                    setError(getApiErrorMessage(loadError));
                }
            } finally {
                if (!cancelled) {
                    setLoading(false);
                }
            }
        }

        void load();
        void loadPermissions();

        return () => {
            cancelled = true;
        };
    }, [user, setUser, loadPermissions]);

    if (loading) {
        return <PageSpinner />;
    }

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-bold text-slate-900">
                    Welcome back{user?.firstName ? `, ${user.firstName}` : ""}
                </h1>
                <p className="mt-1 text-sm text-slate-600">
                    This dashboard is protected by JWT authentication.
                </p>
            </div>

            {error && <Alert variant="error">{error}</Alert>}

            <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-3">
                <Card>
                    <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                        Signed in as
                    </p>
                    <p className="mt-2 truncate text-lg font-semibold text-slate-900">
                        {user?.email ?? "—"}
                    </p>
                    <p className="mt-1 text-sm text-slate-500">@{user?.publicNick ?? "unknown"}</p>
                </Card>

                <Card>
                    <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                        Role
                    </p>
                    <p className="mt-2 text-lg font-semibold text-slate-900">
                        {user?.roleName ?? "—"}
                    </p>
                    <p className="mt-1 text-sm text-slate-500">
                        Assigned through the User.RoleId relation
                    </p>
                </Card>

                <Card>
                    <p className="text-xs font-semibold uppercase tracking-wide text-slate-500">
                        Email status
                    </p>
                    <p className="mt-2 text-lg font-semibold text-slate-900">
                        {user?.isEmailConfirmed ? "Verified" : "Unverified"}
                    </p>
                    <div className="mt-2">
                        <Badge tone={user?.isEmailConfirmed ? "green" : "amber"}>
                            {user?.isEmailConfirmed ? "Active" : "Pending verification"}
                        </Badge>
                    </div>
                </Card>
            </div>

            <Card>
                <div className="flex flex-wrap items-center justify-between gap-3">
                    <div>
                        <h2 className="text-lg font-semibold text-slate-900">
                            Effective permissions
                        </h2>
                        <p className="mt-1 text-sm text-slate-600">
                            Resolved from your role plus any per-user grants. The backend expands
                            implied permissions automatically.
                        </p>
                    </div>
                    <Badge tone="brand">{permissions.length} granted</Badge>
                </div>

                <div className="mt-4 flex flex-wrap gap-2">
                    {permissions.length === 0 && (
                        <p className="text-sm text-slate-500">
                            This account has no permissions yet.
                        </p>
                    )}
                    {permissions.map((permission) => (
                        <Badge key={permission} tone="slate">
                            {permission}
                        </Badge>
                    ))}
                </div>
            </Card>

            <div className="grid gap-4 sm:grid-cols-2">
                <Card>
                    <h2 className="text-lg font-semibold text-slate-900">Your profile</h2>
                    <p className="mt-1 text-sm text-slate-600">
                        Update your public nick and personal details.
                    </p>
                    <Link
                        to="/profile"
                        className="mt-4 inline-flex rounded-lg bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-brand-700"
                    >
                        Edit profile
                    </Link>
                </Card>

                <Card>
                    <h2 className="text-lg font-semibold text-slate-900">Authorization example</h2>
                    <p className="mt-1 text-sm text-slate-600">
                        The Administration page is guarded by the{" "}
                        <code className="rounded bg-slate-100 px-1.5 py-0.5">users.view</code>{" "}
                        permission.
                    </p>
                    <Link
                        to="/admin"
                        className="mt-4 inline-flex rounded-lg border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                    >
                        Open administration
                    </Link>
                </Card>
            </div>
        </div>
    );
}
