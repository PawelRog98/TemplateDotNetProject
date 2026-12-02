import { useState, type FormEvent } from "react";
import { Link, useNavigate } from "react-router-dom";
import { authApi } from "../features/auth/api/authApi";
import { getApiErrorMessage } from "../lib/api";
import { Alert } from "../components/ui/Alert";
import { Button } from "../components/ui/Button";
import { Input } from "../components/ui/Input";

export function RegisterPage() {
    const navigate = useNavigate();

    const [form, setForm] = useState({
        email: "",
        publicNick: "",
        firstName: "",
        lastName: "",
        password: "",
        confirmPassword: "",
    });
    const [error, setError] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);

    function update(field: keyof typeof form, value: string) {
        setForm((current) => ({ ...current, [field]: value }));
    }

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setError(null);

        if (form.password.length < 12) {
            setError("Password must be at least 12 characters long.");
            return;
        }

        if (form.password !== form.confirmPassword) {
            setError("Passwords do not match.");
            return;
        }

        setLoading(true);

        try {
            await authApi.register(form);
            navigate("/activate", {
                replace: true,
                state: { email: form.email, registered: true },
            });
        } catch (registerError) {
            setError(getApiErrorMessage(registerError));
        } finally {
            setLoading(false);
        }
    }

    return (
        <div>
            <h1 className="text-2xl font-bold text-slate-900">Create your account</h1>
            <p className="mt-1 text-sm text-slate-600">
                You will verify your email with a 6-digit code.
            </p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                {error && <Alert variant="error">{error}</Alert>}

                <Input
                    label="Email"
                    name="email"
                    type="email"
                    autoComplete="email"
                    required
                    value={form.email}
                    onChange={(event) => update("email", event.target.value)}
                    placeholder="you@example.com"
                />

                <div className="grid gap-4 sm:grid-cols-2">
                    <Input
                        label="First name"
                        name="firstName"
                        required
                        value={form.firstName}
                        onChange={(event) => update("firstName", event.target.value)}
                        placeholder="Ada"
                    />
                    <Input
                        label="Last name"
                        name="lastName"
                        required
                        value={form.lastName}
                        onChange={(event) => update("lastName", event.target.value)}
                        placeholder="Lovelace"
                    />
                </div>

                <Input
                    label="Public nick"
                    name="publicNick"
                    required
                    minLength={3}
                    maxLength={100}
                    value={form.publicNick}
                    onChange={(event) => update("publicNick", event.target.value)}
                    placeholder="ada"
                />

                <Input
                    label="Password"
                    name="password"
                    type="password"
                    autoComplete="new-password"
                    required
                    minLength={12}
                    hint="At least 12 characters"
                    value={form.password}
                    onChange={(event) => update("password", event.target.value)}
                />

                <Input
                    label="Confirm password"
                    name="confirmPassword"
                    type="password"
                    autoComplete="new-password"
                    required
                    value={form.confirmPassword}
                    onChange={(event) => update("confirmPassword", event.target.value)}
                />

                <Button type="submit" loading={loading} className="w-full">
                    Create account
                </Button>
            </form>

            <p className="mt-6 text-center text-sm text-slate-600">
                Already registered?{" "}
                <Link to="/login" className="font-semibold text-brand-600 hover:text-brand-700">
                    Sign in
                </Link>
            </p>
        </div>
    );
}
