import { useEffect, useState, type FormEvent } from "react";
import { authApi } from "../features/auth/api/authApi";
import { getApiErrorMessage } from "../lib/api";
import { useAuthStore } from "../store/auth";
import { Alert } from "../components/ui/Alert";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { Input } from "../components/ui/Input";

export function ProfilePage() {
    const user = useAuthStore((state) => state.user);
    const setUser = useAuthStore((state) => state.setUser);

    const [form, setForm] = useState({
        publicNick: user?.publicNick ?? "",
        firstName: user?.firstName ?? "",
        lastName: user?.lastName ?? "",
    });
    const [error, setError] = useState<string | null>(null);
    const [success, setSuccess] = useState<string | null>(null);
    const [loading, setLoading] = useState(false);

    useEffect(() => {
        if (!user) {
            void authApi
                .getMe()
                .then((profile) => {
                    setUser(profile);
                    setForm({
                        publicNick: profile.publicNick,
                        firstName: profile.firstName,
                        lastName: profile.lastName,
                    });
                })
                .catch((loadError) => setError(getApiErrorMessage(loadError)));
        }
    }, [user, setUser]);

    async function handleSubmit(event: FormEvent) {
        event.preventDefault();
        setError(null);
        setSuccess(null);
        setLoading(true);

        try {
            await authApi.updateMe(form);
            const profile = await authApi.getMe();
            setUser(profile);
            setSuccess("Your profile has been updated.");
        } catch (updateError) {
            setError(getApiErrorMessage(updateError));
        } finally {
            setLoading(false);
        }
    }

    return (
        <div className="space-y-6">
            <div>
                <h1 className="text-2xl font-bold text-slate-900">Your profile</h1>
                <p className="mt-1 text-sm text-slate-600">
                    These details are visible to other users of the application.
                </p>
            </div>

            <div className="grid gap-6 lg:grid-cols-3">
                <Card className="lg:col-span-2">
                    <form onSubmit={handleSubmit} className="space-y-4">
                        {error && <Alert variant="error">{error}</Alert>}
                        {success && <Alert variant="success">{success}</Alert>}

                        <Input
                            label="Email"
                            name="email"
                            value={user?.email ?? ""}
                            disabled
                            hint="Email changes are not part of the base template"
                        />

                        <Input
                            label="Public nick"
                            name="publicNick"
                            required
                            minLength={3}
                            maxLength={100}
                            value={form.publicNick}
                            onChange={(event) =>
                                setForm({ ...form, publicNick: event.target.value })
                            }
                        />

                        <div className="grid gap-4 sm:grid-cols-2">
                            <Input
                                label="First name"
                                name="firstName"
                                required
                                maxLength={100}
                                value={form.firstName}
                                onChange={(event) =>
                                    setForm({ ...form, firstName: event.target.value })
                                }
                            />
                            <Input
                                label="Last name"
                                name="lastName"
                                required
                                maxLength={100}
                                value={form.lastName}
                                onChange={(event) =>
                                    setForm({ ...form, lastName: event.target.value })
                                }
                            />
                        </div>

                        <div className="flex justify-end">
                            <Button type="submit" loading={loading}>
                                Save changes
                            </Button>
                        </div>
                    </form>
                </Card>

                <Card>
                    <h2 className="text-sm font-semibold uppercase tracking-wide text-slate-500">
                        Account
                    </h2>
                    <dl className="mt-4 space-y-3 text-sm">
                        <div className="flex justify-between gap-3">
                            <dt className="text-slate-500">User ID</dt>
                            <dd className="truncate font-mono text-xs text-slate-700">
                                {user?.userId ?? "—"}
                            </dd>
                        </div>
                        <div className="flex justify-between gap-3">
                            <dt className="text-slate-500">Role</dt>
                            <dd className="font-medium text-slate-900">{user?.roleName ?? "—"}</dd>
                        </div>
                        <div className="flex justify-between gap-3">
                            <dt className="text-slate-500">Created</dt>
                            <dd className="text-slate-700">
                                {user?.createdAtUtc
                                    ? new Date(user.createdAtUtc).toLocaleDateString()
                                    : "—"}
                            </dd>
                        </div>
                    </dl>
                </Card>
            </div>
        </div>
    );
}
