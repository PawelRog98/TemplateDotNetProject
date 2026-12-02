import axios, { type AxiosError, type InternalAxiosRequestConfig } from "axios";
import type { ApiEnvelope, ApiErrorBody } from "../types/api";
import type { AuthTokenDto } from "../features/auth/types/auth";
import { useAuthStore } from "../store/auth";

const baseURL = (import.meta.env.VITE_API_URL ?? "/api").replace(/\/$/, "");

export const api = axios.create({ baseURL });

const refreshClient = axios.create({ baseURL });

interface RetriableConfig extends InternalAxiosRequestConfig {
    _retry?: boolean;
}

type QueueEntry = {
    resolve: (token: string) => void;
    reject: (error: unknown) => void;
};

let isRefreshing = false;
let queue: QueueEntry[] = [];

function drainQueue(error: unknown, token: string | null) {
    queue.forEach((entry) => {
        if (error) {
            entry.reject(error);
        } else if (token) {
            entry.resolve(token);
        }
    });
    queue = [];
}

function redirectToLogin() {
    const { pathname } = window.location;
    if (!["/login", "/register", "/activate"].includes(pathname)) {
        window.location.assign("/login");
    }
}

api.interceptors.request.use((config) => {
    const token = useAuthStore.getState().accessToken;
    if (token) {
        config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
});

api.interceptors.response.use(
    (response) => response,
    async (error: AxiosError<ApiErrorBody>) => {
        const original = error.config as RetriableConfig | undefined;
        const status = error.response?.status;

        if (
            status !== 401 ||
            !original ||
            original._retry ||
            original.url?.includes("/users/refresh") ||
            original.url?.includes("/users/login")
        ) {
            return Promise.reject(error);
        }

        const refreshToken = useAuthStore.getState().refreshToken;
        if (!refreshToken) {
            useAuthStore.getState().clearSession();
            redirectToLogin();
            return Promise.reject(error);
        }

        original._retry = true;

        if (isRefreshing) {
            return new Promise<string>((resolve, reject) => {
                queue.push({ resolve, reject });
            }).then((token) => {
                original.headers.Authorization = `Bearer ${token}`;
                return api(original);
            });
        }

        isRefreshing = true;

        try {
            const { data } = await refreshClient.post<ApiEnvelope<AuthTokenDto>>("/users/refresh", {
                refreshToken,
            });

            const tokens = data.data;
            useAuthStore.getState().setTokens(tokens);
            drainQueue(null, tokens.accessToken);

            original.headers.Authorization = `Bearer ${tokens.accessToken}`;
            return api(original);
        } catch (refreshError) {
            drainQueue(refreshError, null);
            useAuthStore.getState().clearSession();
            redirectToLogin();
            return Promise.reject(refreshError);
        } finally {
            isRefreshing = false;
        }
    },
);

export function getApiErrorMessage(error: unknown): string {
    if (axios.isAxiosError<ApiErrorBody>(error)) {
        const body = error.response?.data;
        if (body?.errors?.length) {
            return body.errors.join(" ");
        }
        if (body?.message) {
            return body.message;
        }
        if (error.response?.status === 0 || !error.response) {
            return "The API is unreachable. Check that the backend is running.";
        }
    }

    if (error instanceof Error) {
        return error.message;
    }

    return "Something went wrong. Please try again.";
}
