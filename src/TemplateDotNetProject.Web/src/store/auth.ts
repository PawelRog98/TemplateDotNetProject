import { create } from "zustand";
import { persist } from "zustand/middleware";
import type { AuthTokenDto, UserProfile } from "../features/auth/types/auth";

interface AuthState {
    accessToken: string | null;
    refreshToken: string | null;
    user: UserProfile | null;
    setTokens: (tokens: Pick<AuthTokenDto, "accessToken" | "refreshToken">) => void;
    setUser: (user: UserProfile | null) => void;
    clearSession: () => void;
}

export const useAuthStore = create<AuthState>()(
    persist(
        (set) => ({
            accessToken: null,
            refreshToken: null,
            user: null,
            setTokens: ({ accessToken, refreshToken }) => set({ accessToken, refreshToken }),
            setUser: (user) => set({ user }),
            clearSession: () => set({ accessToken: null, refreshToken: null, user: null }),
        }),
        {
            name: "template-auth",
            partialize: (state) => ({
                accessToken: state.accessToken,
                refreshToken: state.refreshToken,
                user: state.user,
            }),
        },
    ),
);
