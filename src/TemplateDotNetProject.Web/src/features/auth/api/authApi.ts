import type { ApiEnvelope } from "../../../types/api";
import { api } from "../../../lib/api";
import type {
    AuthTokenDto,
    LoginPayload,
    RegisterPayload,
    RegisterResult,
    UpdateProfilePayload,
    UserPermissions,
    UserProfile,
} from "../types/auth";

export const authApi = {
    async register(payload: RegisterPayload) {
        const { data } = await api.post<ApiEnvelope<RegisterResult>>("/users/register", payload);
        return data.data;
    },

    async login(payload: LoginPayload) {
        const { data } = await api.post<ApiEnvelope<AuthTokenDto>>("/users/login", payload);
        return data.data;
    },

    async logout() {
        await api.post("/users/logout");
    },

    async activateAccount(email: string, code: string) {
        const { data } = await api.post<ApiEnvelope<string>>("/users/activate-account", {
            email,
            code,
        });
        return data;
    },

    async createVerificationToken(email: string) {
        const { data } = await api.post<ApiEnvelope<string>>("/users/create-verification-token", {
            email,
        });
        return data;
    },

    async getMe() {
        const { data } = await api.get<ApiEnvelope<UserProfile>>("/users/me");
        return data.data;
    },

    async updateMe(payload: UpdateProfilePayload) {
        const { data } = await api.put<ApiEnvelope<string>>("/users/me", payload);
        return data;
    },

    async getPermissions() {
        const { data } = await api.get<ApiEnvelope<UserPermissions>>("/users/permissions");
        return data.data.permissions;
    },
};
