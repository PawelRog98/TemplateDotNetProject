import { useEffect, type ReactNode } from "react";
import { Link } from "react-router-dom";
import { usePermissionsStore } from "../store/permissions";
import { PageSpinner } from "./ui/Spinner";
import { Card } from "./ui/Card";

export function RequirePermission({
    permission,
    children,
}: {
    permission: string;
    children: ReactNode;
}) {
    const permissions = usePermissionsStore((state) => state.permissions);
    const loading = usePermissionsStore((state) => state.loading);
    const loaded = usePermissionsStore((state) => state.loaded);
    const load = usePermissionsStore((state) => state.load);

    useEffect(() => {
        void load();
    }, [load]);

    if (loading || !loaded) {
        return <PageSpinner />;
    }

    if (!permissions.includes(permission)) {
        return (
            <Card className="text-center">
                <p className="text-xs font-semibold uppercase tracking-wide text-rose-600">
                    403 — Forbidden
                </p>
                <h1 className="mt-2 text-2xl font-bold text-slate-900">
                    You do not have access to this page
                </h1>
                <p className="mt-2 text-sm text-slate-600">
                    This area requires the{" "}
                    <code className="rounded bg-slate-100 px-1.5 py-0.5">{permission}</code>{" "}
                    permission. Ask an administrator to grant it to your role.
                </p>
                <Link
                    to="/"
                    className="mt-6 inline-flex rounded-lg bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-brand-700"
                >
                    Back to dashboard
                </Link>
            </Card>
        );
    }

    return <>{children}</>;
}
