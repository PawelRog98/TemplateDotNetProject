import type { ReactNode } from "react";

type AlertVariant = "success" | "error" | "info";

const variants: Record<AlertVariant, string> = {
    success: "border-emerald-200 bg-emerald-50 text-emerald-800",
    error: "border-rose-200 bg-rose-50 text-rose-800",
    info: "border-sky-200 bg-sky-50 text-sky-800",
};

export function Alert({
    variant = "info",
    children,
}: {
    variant?: AlertVariant;
    children: ReactNode;
}) {
    return (
        <div role="alert" className={`rounded-lg border px-4 py-3 text-sm ${variants[variant]}`}>
            {children}
        </div>
    );
}
