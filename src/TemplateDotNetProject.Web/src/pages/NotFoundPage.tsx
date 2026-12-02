import { Link } from "react-router-dom";

export function NotFoundPage() {
    return (
        <div className="grid min-h-screen place-items-center bg-slate-100 px-4">
            <div className="text-center">
                <p className="text-sm font-semibold uppercase tracking-wide text-brand-600">404</p>
                <h1 className="mt-2 text-3xl font-bold text-slate-900">Page not found</h1>
                <p className="mt-2 text-sm text-slate-600">
                    The page you are looking for does not exist.
                </p>
                <Link
                    to="/"
                    className="mt-6 inline-flex rounded-lg bg-brand-600 px-4 py-2.5 text-sm font-semibold text-white hover:bg-brand-700"
                >
                    Go home
                </Link>
            </div>
        </div>
    );
}
