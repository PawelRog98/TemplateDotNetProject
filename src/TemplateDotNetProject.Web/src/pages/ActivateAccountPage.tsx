import { useEffect, useState, type FormEvent } from "react";
import { Link, useLocation } from "react-router-dom";
import { authApi } from "../features/auth/api/authApi";
import { getApiErrorMessage } from "../lib/api";
import { Alert } from "../components/ui/Alert";
import { Button } from "../components/ui/Button";
import { Input } from "../components/ui/Input";

interface LocationState {
    email?: string;
    registered?: boolean;
}

export function ActivateAccountPage() {
    const location = useLocation();
    const state = (location.state as LocationState | null) ?? {};

    const [email, setEmail] = useState(state.email ?? "");
    const [code, setCode] = useState("");
    const [error, setError] = useState<string | null>(null);
    const [info, setInfo] = useState<string | null>(
        state.registered ? "Account created. Enter the 6-digit code sent to your email." : null,
    );
    const [activated, setActivated] = useState(false);
    const [loading, setLoading] = useState(false);
    const [resending, setResending] = useState(false);

    useEffect(() => {
        document.title = "Verify email · TemplateDotNetProject";
    }, []);

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setError(null);
        setInfo(null);
        setLoading(true);

        try {
            await authApi.activateAccount(email, code);
            setActivated(true);
            setInfo("Your email is verified. You can sign in now.");
        } catch (activationError) {
            setError(getApiErrorMessage(activationError));
        } finally {
            setLoading(false);
        }
    }

    async function handleResend() {
        setError(null);
        setInfo(null);

        if (!email) {
            setError("Enter your email address first.");
            return;
        }

        setResending(true);

        try {
            const response = await authApi.createVerificationToken(email);
            setInfo(
                response.message ||
                    "If the account exists and is not verified, a new code was sent.",
            );
        } catch (resendError) {
            setError(getApiErrorMessage(resendError));
        } finally {
            setResending(false);
        }
    }

    return (
        <div>
            <h1 className="text-2xl font-bold text-slate-900">Verify your email</h1>
            <p className="mt-1 text-sm text-slate-600">
                Enter the 6-digit code sent to your email. Codes expire after 10 minutes.
            </p>

            <form onSubmit={handleSubmit} className="mt-6 space-y-4">
                {error && <Alert variant="error">{error}</Alert>}
                {info && <Alert variant={activated ? "success" : "info"}>{info}</Alert>}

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
                    label="Verification code"
                    name="code"
                    inputMode="numeric"
                    autoComplete="one-time-code"
                    required
                    pattern="[0-9]{6}"
                    maxLength={6}
                    value={code}
                    onChange={(event) => setCode(event.target.value.replace(/\D/g, "").slice(0, 6))}
                    placeholder="123456"
                    className="text-center text-lg tracking-[0.5em]"
                />

                <Button type="submit" loading={loading} className="w-full">
                    Verify email
                </Button>
            </form>

            <div className="mt-4 flex flex-col items-center gap-3 text-sm">
                <button
                    type="button"
                    onClick={handleResend}
                    disabled={resending}
                    className="font-semibold text-brand-600 hover:text-brand-700 disabled:text-slate-400"
                >
                    {resending ? "Sending…" : "Resend verification code"}
                </button>

                <Link to="/login" className="text-slate-600 hover:text-slate-900">
                    Back to sign in
                </Link>
            </div>
        </div>
    );
}
