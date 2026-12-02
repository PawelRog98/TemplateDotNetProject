import { Link, Outlet } from "react-router-dom";

export function AuthLayout() {
    return (
        <div className="grid min-h-screen lg:grid-cols-2">
            <div className="hidden flex-col justify-between bg-slate-950 p-12 text-white lg:flex">
                <div className="flex items-center gap-2">
                    <span className="grid h-9 w-9 place-items-center rounded-lg bg-brand-500 text-sm font-bold">
                        T
                    </span>
                    <span className="text-sm font-bold tracking-wide">TemplateDotNetProject</span>
                </div>

                <div className="max-w-md space-y-5">
                    <h1 className="text-4xl font-bold leading-tight">
                        Some layout
                    </h1>
                    <p className="text-slate-300">
                        Lorem ipsum cos tam... adssdfdgdgf
                    </p>
                    <ul className="space-y-2 text-sm text-slate-300">
                        {[
                            "test",
                            "test2",
                        ].map((item) => (
                            <li key={item} className="flex items-center gap-2">
                                <span className="text-brand-400">✓</span>
                                {item}
                            </li>
                        ))}
                    </ul>
                </div>

                <p className="text-xs text-slate-500">Built with .NET 10, PostgreSQL and React.</p>
            </div>

            <div className="flex flex-col justify-center px-4 py-10 sm:px-10">
                <div className="mx-auto w-full max-w-md">
                    <Link to="/" className="mb-8 flex items-center gap-2 lg:hidden">
                        <span className="grid h-9 w-9 place-items-center rounded-lg bg-brand-600 text-sm font-bold text-white">
                            T
                        </span>
                        <span className="text-sm font-bold text-slate-900">
                            TemplateDotNetProject
                        </span>
                    </Link>

                    <Outlet />

                    <p className="mt-8 text-center text-xs text-slate-500">
                        Full-stack authentication template
                    </p>
                </div>
            </div>
        </div>
    );
}
