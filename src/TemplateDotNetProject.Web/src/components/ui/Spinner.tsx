export function Spinner({ className = "h-4 w-4" }: { className?: string }) {
    return (
        <svg
            className={`animate-spin ${className}`}
            viewBox="0 0 24 24"
            fill="none"
            aria-hidden="true"
        >
            <circle
                className="opacity-25"
                cx="12"
                cy="12"
                r="10"
                stroke="currentColor"
                strokeWidth="4"
            />
            <path
                className="opacity-90"
                fill="currentColor"
                d="M4 12a8 8 0 018-8v4a4 4 0 00-4 4H4z"
            />
        </svg>
    );
}

export function PageSpinner() {
    return (
        <div className="flex items-center justify-center py-20 text-brand-600">
            <Spinner className="h-8 w-8" />
            <span className="sr-only">Loading</span>
        </div>
    );
}
