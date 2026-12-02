import type { ReactNode } from "react";

export function Card({ children, className = "" }: { children: ReactNode; className?: string }) {
    return (
        <div className={`rounded-2xl border border-slate-200 bg-white p-6 shadow-sm ${className}`}>
            {children}
        </div>
    );
}

export function Badge({
    children,
    tone = "brand",
}: {
    children: ReactNode;
    tone?: "brand" | "green" | "slate" | "amber";
}) {
    const tones = {
        brand: "bg-brand-50 text-brand-700 ring-brand-200",
        green: "bg-emerald-50 text-emerald-700 ring-emerald-200",
        slate: "bg-slate-100 text-slate-700 ring-slate-200",
        amber: "bg-amber-50 text-amber-800 ring-amber-200",
    };

    return (
        <span
            className={`inline-flex items-center rounded-full px-2.5 py-0.5 text-xs font-medium ring-1 ring-inset ${tones[tone]}`}
        >
            {children}
        </span>
    );
}
