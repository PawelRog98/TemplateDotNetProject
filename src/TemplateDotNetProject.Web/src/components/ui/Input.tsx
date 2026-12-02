import type { InputHTMLAttributes, ReactNode } from "react";

interface InputProps extends InputHTMLAttributes<HTMLInputElement> {
    label: string;
    error?: string;
    hint?: ReactNode;
}

export function Input({ label, error, hint, id, className = "", ...rest }: InputProps) {
    const inputId = id ?? rest.name;

    return (
        <div className="space-y-1.5">
            <div className="flex items-baseline justify-between">
                <label htmlFor={inputId} className="text-sm font-medium text-slate-700">
                    {label}
                </label>
                {hint && <span className="text-xs text-slate-500">{hint}</span>}
            </div>
            <input
                id={inputId}
                className={`w-full rounded-lg border bg-white px-3 py-2.5 text-sm text-slate-900 placeholder:text-slate-400 focus:border-brand-500 focus:ring-2 focus:ring-brand-200 ${
                    error ? "border-rose-400" : "border-slate-300"
                } ${className}`}
                {...rest}
            />
            {error && <p className="text-xs font-medium text-rose-600">{error}</p>}
        </div>
    );
}
