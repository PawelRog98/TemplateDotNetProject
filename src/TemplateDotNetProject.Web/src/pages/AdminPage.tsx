import { useEffect } from "react";
import { Link } from "react-router-dom";
import { Permissions } from "../lib/permissions";
import { usePermissionsStore } from "../store/permissions";
import { Badge, Card } from "../components/ui/Card";
import { PageSpinner } from "../components/ui/Spinner";

const catalogue = [
    {
        code: Permissions.Users.View,
        name: "View users",
        description:
            "Read access to the user directory and administrative views. Implied by users.manage.",
    },
    {
        code: Permissions.Users.Manage,
        name: "Manage users",
        description: "Create, update and deactivate users, and assign roles or extra permissions.",
    },
];

export function AdminPage() {
    const permissions = usePermissionsStore((state) => state.permissions);
    const loaded = usePermissionsStore((state) => state.loaded);
    const load = usePermissionsStore((state) => state.load);

    useEffect(() => {
        void load();
    }, [load]);

    if (!loaded) {
        return <PageSpinner />;
    }

    return (
        <div className="space-y-6">
            <div>
                <p className="text-xs font-semibold uppercase tracking-wide text-brand-600">
                    Administration
                </p>
                <h1 className="mt-1 text-2xl font-bold text-slate-900">Permission catalogue</h1>
                <p className="mt-1 text-sm text-slate-600">
                    This page demonstrates a permission-guarded route. Apply the same permission as
                    an endpoint policy to enforce it server-side.
                </p>
            </div>

            <Card>
                <h2 className="text-lg font-semibold text-slate-900">Your effective permissions</h2>
                <div className="mt-3 flex flex-wrap gap-2">
                    {permissions.map((permission) => (
                        <Badge key={permission} tone="green">
                            {permission}
                        </Badge>
                    ))}
                </div>
            </Card>

            <div className="grid gap-4 sm:grid-cols-2">
                {catalogue.map((permission) => {
                    const granted = permissions.includes(permission.code);

                    return (
                        <Card key={permission.code}>
                            <div className="flex items-start justify-between gap-3">
                                <div>
                                    <h3 className="text-lg font-semibold text-slate-900">
                                        {permission.name}
                                    </h3>
                                    <code className="mt-1 inline-block rounded bg-slate-100 px-1.5 py-0.5 text-xs text-slate-700">
                                        {permission.code}
                                    </code>
                                </div>
                                <Badge tone={granted ? "green" : "slate"}>
                                    {granted ? "Granted" : "Not granted"}
                                </Badge>
                            </div>
                            <p className="mt-3 text-sm text-slate-600">{permission.description}</p>
                        </Card>
                    );
                })}
            </div>

            <Card>
                <h2 className="text-lg font-semibold text-slate-900">How authorization works</h2>
                <ol className="mt-3 list-decimal space-y-2 pl-5 text-sm text-slate-600">
                    <li>
                        The JWT carries the user id and role. It never carries permissions, so they
                        can change without waiting for token expiry.
                    </li>
                    <li>
                        Endpoints declare a policy such as{" "}
                        <code className="rounded bg-slate-100 px-1.5 py-0.5">users.view</code>.
                    </li>
                    <li>
                        The permission handler resolves the user&apos;s role permissions and extra
                        grants, expands implied permissions, and caches the result.
                    </li>
                    <li>
                        The Administrator role is automatically granted every active permission when
                        the registry is synchronized.
                    </li>
                </ol>
                <Link
                    to="/"
                    className="mt-5 inline-flex rounded-lg border border-slate-300 bg-white px-4 py-2.5 text-sm font-semibold text-slate-700 hover:bg-slate-50"
                >
                    Back to dashboard
                </Link>
            </Card>
        </div>
    );
}
