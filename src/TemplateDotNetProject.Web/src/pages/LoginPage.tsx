import { useState, type FormEvent } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { authApi } from "../features/auth/api/authApi";
import { getApiErrorMessage } from "../lib/api";
import { useAuthStore } from "../store/auth";
import { usePermissionsStore } from "../store/permissions";
import { Alert } from "../components/ui/Alert";
import { Button } from "../components/ui/Button";
import { Input } from "../components/ui/Input";

interface LocationState {
    from?: string;
}

export function LoginPage() {
    const navigate = useNavigate();
    const location = useLocation();
    const setTokens = useAuthStore((state) => state.setTokens);
    const setUser = useAuthStore((state) => state.setUser);
    const loadPermissions = usePermissionsStore((state) => state.load);

    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setError(null);
        setLoading(true);

        try {
            const tokens = await authApi.login({ email, password });
            setTokens(tokens);

            const [profile] = await Promise.all([authApi.getMe(), loadPermissions(true)]);

            setUser(profile);

            const from = (location.state as LocationState | null)?.from;
            navigate(from && from.startsWith("/") ? from : "/", { replace: true });
        } catch (loginError) {
            setError(getApiErrorMessage(loginError));
        } finally {
            setLoading(false);
        }
    }

    return (
        <div>
            <h1 className="text-2xl font-bold text-slate-900">Welcome back</h1>
            <p className="mt-1 text-sm text-slate-600">Sign in to manage your account.</p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                {error && <Alert variant="error">{error}</Alert>}

                <Input
                    label="Email"
                    name="email"
                    type="email"
                    autoComplete="email"
                    required
                    value={email}
                    onChange={(event) => setEmail(event.target.value)}
                    placeholder="you@example.com"
                />

                <Input
                    label="Password"
                    name="password"
                    type="password"
                    autoComplete="current-password"
                    required
                    value={password}
                    onChange={(event) => setPassword(event.target.value)}
                    placeholder="Your password"
                />

                <Button type="submit" loading={loading} className="w-full">
                    Sign in
                </Button>
            </form>

            <p className="mt-6 text-center text-sm text-slate-600">
                No account yet?{" "}
                <Link to="/register" className="font-semibold text-brand-600 hover:text-brand-700">
                    Create one
                </Link>
            </p>
        </div>
    );
}
